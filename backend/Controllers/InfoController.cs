using BarsGR.Api.Models;
using BarsGR.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BarsGR.Api.Controllers;

[ApiController]
[Route("info")]
public class InfoController : ControllerBase
{
    private readonly IAppInfoService _appInfoService;
    private readonly IHostEnvironment _environment;

    public InfoController(
        IAppInfoService appInfoService,
        IHostEnvironment environment)
    {
        _appInfoService = appInfoService;
        _environment = environment;
    }

    [HttpGet]
    [ProducesResponseType(typeof(AppInfoResponse), StatusCodes.Status200OK)]
    public ActionResult<AppInfoResponse> GetInfo()
    {
        return Ok(_appInfoService.GetInfo(_environment));
    }
}
