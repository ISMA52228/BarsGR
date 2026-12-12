using BarsGR.Api.Data;
using BarsGR.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarsGR.Api.Controllers;

[ApiController]
[Route("api/v1/credit-risk-requests")]
public class CreditRiskRequestsController : ControllerBase
{
    private static readonly string[] AllowedStatuses = ["New", "InProgress", "Closed", "Cancelled"];
    private readonly AppDbContext _db;

    public CreditRiskRequestsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CreditRiskRequest>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CreditRiskRequest>>> GetAll(CancellationToken cancellationToken)
    {
        var requests = await _db.CreditRiskRequests
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(requests);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CreditRiskRequest), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CreditRiskRequest>> GetById(int id, CancellationToken cancellationToken)
    {
        var request = await _db.CreditRiskRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return request is null ? NotFound() : Ok(request);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreditRiskRequest), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreditRiskRequest>> Create(
        CreateCreditRiskRequestDto dto,
        CancellationToken cancellationToken)
    {
        var productExists = await _db.CreditProducts
            .AnyAsync(x => x.Id == dto.CreditProductId, cancellationToken);

        if (!productExists)
            return BadRequest(new { message = "Кредитный продукт не найден." });

        const int currentUserId = 1;
        var userExists = await _db.Users.AnyAsync(x => x.Id == currentUserId, cancellationToken);
        if (!userExists)
            return Problem("В базе отсутствует пользователь, указанный как создатель заявки.");

        var request = new CreditRiskRequest
        {
            Number = $"CR-{DateTime.UtcNow:yyyy}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            CreditProductId = dto.CreditProductId,
            Status = "New",
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = currentUserId
        };

        _db.CreditRiskRequests.Add(request);
        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
    }

    [HttpPatch("{id:int}/assignee")]
    [ProducesResponseType(typeof(CreditRiskRequest), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CreditRiskRequest>> Assign(
        int id,
        AssignCreditRiskRequestDto dto,
        CancellationToken cancellationToken)
    {
        var request = await _db.CreditRiskRequests
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (request is null)
            return NotFound(new { message = "Заявка не найдена." });

        var userExists = await _db.Users.AnyAsync(x => x.Id == dto.AssigneeId, cancellationToken);
        if (!userExists)
            return NotFound(new { message = "Пользователь не найден." });

        request.AssigneeId = dto.AssigneeId;
        await _db.SaveChangesAsync(cancellationToken);

        return Ok(request);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(CreditRiskRequest), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CreditRiskRequest>> ChangeStatus(
        int id,
        ChangeCreditRiskRequestStatusDto dto,
        CancellationToken cancellationToken)
    {
        if (!AllowedStatuses.Contains(dto.Status))
            return BadRequest(new { message = "Передан недопустимый статус заявки." });

        var request = await _db.CreditRiskRequests
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (request is null)
            return NotFound(new { message = "Заявка не найдена." });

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
