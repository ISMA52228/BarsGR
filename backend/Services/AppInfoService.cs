using BarsGR.Api.Models;

namespace BarsGR.Api.Services;

public class AppInfoService : IAppInfoService
{
    public AppInfoResponse GetInfo(IHostEnvironment environment)
    {
        return new AppInfoResponse
        {
            Application = "BarsGR API",
            Environment = environment.EnvironmentName,
            Version = "ЛР7"
        };
    }
}
