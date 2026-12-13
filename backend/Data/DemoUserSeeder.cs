using BarsGR.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BarsGR.Api.Data;

public static class DemoUserSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var dispatcherPassword = configuration["DemoAccounts:DispatcherPassword"];
        var engineerPassword = configuration["DemoAccounts:EngineerPassword"];
        if (string.IsNullOrWhiteSpace(dispatcherPassword) || string.IsNullOrWhiteSpace(engineerPassword))
            return;

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        var dispatcher = await db.Users.SingleOrDefaultAsync(x => x.Login == "dispatcher");
        if (dispatcher is not null)
        {
            dispatcher.Role = AppRoles.CreditManager;
            dispatcher.PasswordHash = hasher.HashPassword(dispatcher, dispatcherPassword);
        }

        var engineer = await db.Users.SingleOrDefaultAsync(x => x.Login == "engineer");
        if (engineer is not null)
        {
            engineer.Role = AppRoles.CreditAnalyst;
            engineer.PasswordHash = hasher.HashPassword(engineer, engineerPassword);
        }

        await db.SaveChangesAsync();
    }
}
