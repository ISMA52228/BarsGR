using BarsGR.Api.Models;

namespace BarsGR.Api.Services;

public interface IAppInfoService
{
    AppInfoResponse GetInfo(IHostEnvironment environment);
}
