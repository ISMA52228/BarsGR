using System.Security.Claims;
using BarsGR.Api.Data;
using BarsGR.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarsGR.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/credit-risk-requests")]
public class CreditRiskRequestsController : ControllerBase
{
    private static readonly string[] AllowedStatuses = ["New", "InProgress", "Closed", "Cancelled"];
    private readonly AppDbContext _db;

    public CreditRiskRequestsController(AppDbContext db) => _db = db;

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    [Authorize(Roles = AppRoles.CreditManager + "," + AppRoles.CreditAnalyst + "," + AppRoles.DepartmentHead)]
    [ProducesResponseType(typeof(IEnumerable<CreditRiskRequest>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CreditRiskRequest>>> GetAll(CancellationToken cancellationToken)
    {
        var query = _db.CreditRiskRequests.AsNoTracking().AsQueryable();
        if (User.IsInRole(AppRoles.CreditAnalyst))
            query = query.Where(x => x.AssigneeId == CurrentUserId);

        var requests = await query.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        return Ok(requests);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = AppRoles.CreditManager + "," + AppRoles.CreditAnalyst + "," + AppRoles.DepartmentHead)]
    [ProducesResponseType(typeof(CreditRiskRequest), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CreditRiskRequest>> GetById(int id, CancellationToken cancellationToken)
    {
        var request = await _db.CreditRiskRequests.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (request is null) return NotFound();
        if (User.IsInRole(AppRoles.CreditAnalyst) && request.AssigneeId != CurrentUserId)
            return Forbid();
        return Ok(request);
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.CreditManager)]
    [ProducesResponseType(typeof(CreditRiskRequest), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreditRiskRequest>> Create(
        CreateCreditRiskRequestDto dto, CancellationToken cancellationToken)
    {
        var productExists = await _db.CreditProducts.AnyAsync(x => x.Id == dto.CreditProductId, cancellationToken);
        if (!productExists) return BadRequest(new { message = "Кредитный продукт не найден." });

        var request = new CreditRiskRequest
        {
            Number = $"CR-{DateTime.UtcNow:yyyy}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            CreditProductId = dto.CreditProductId,
            Status = "New",
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = CurrentUserId
        };

        _db.CreditRiskRequests.Add(request);
        await _db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = AppRoles.CreditManager)]
    [ProducesResponseType(typeof(CreditRiskRequest), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CreditRiskRequest>> Assign(
        int id, AssignCreditRiskRequestDto dto, CancellationToken cancellationToken)
    {
        var request = await _db.CreditRiskRequests.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (request is null) return NotFound(new { message = "Заявка не найдена." });

        var assignee = await _db.Users.FirstOrDefaultAsync(x => x.Id == dto.AssigneeId, cancellationToken);
        if (assignee is null || assignee.Role != AppRoles.CreditAnalyst)
            return BadRequest(new { message = "Назначить можно только существующего кредитного аналитика." });

        request.AssigneeId = dto.AssigneeId;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new
        {
            request.Id,
            request.Number,
            request.Title,
            request.Description,
            request.CreditProductId,
            request.Status,
            request.CreatedAt,
            request.CreatedByUserId,
            request.AssigneeId
        });
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = AppRoles.CreditAnalyst)]
    [ProducesResponseType(typeof(CreditRiskRequest), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CreditRiskRequest>> ChangeStatus(
        int id, ChangeCreditRiskRequestStatusDto dto, CancellationToken cancellationToken)
    {
        if (!AllowedStatuses.Contains(dto.Status))
            return BadRequest(new { message = "Передан недопустимый статус заявки." });

        var request = await _db.CreditRiskRequests.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (request is null) return NotFound(new { message = "Заявка не найдена." });
        if (request.AssigneeId != CurrentUserId) return Forbid();

        var allowedTransition = request.Status switch
        {
            "New" => dto.Status is "InProgress" or "Cancelled",
            "InProgress" => dto.Status is "Closed" or "Cancelled",
            _ => false
        };
        if (!allowedTransition)
            return Conflict(new { message = $"Переход из статуса {request.Status} в {dto.Status} невозможен." });

        request.Status = dto.Status;
        await _db.SaveChangesAsync(cancellationToken);
        return Ok(request);
    }
}
