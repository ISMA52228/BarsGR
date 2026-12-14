using BarsGR.Api.Data;
using BarsGR.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarsGR.Api.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.CreditManager)]
[Route("api/v1/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db) => _db = db;

    [HttpGet("analysts")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> GetAnalysts(CancellationToken cancellationToken)
    {
        var analysts = await _db.Users.AsNoTracking()
            .Where(user => user.Role == AppRoles.CreditAnalyst)
            .OrderBy(user => user.Name)
            .Select(user => new { user.Id, user.Name, user.Login, user.Role })
            .ToListAsync(cancellationToken);

        return Ok(analysts);
    }
}

