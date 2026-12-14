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
        EnsureDemoUser(dispatcher, AppRoles.CreditManager, dispatcherPassword, hasher);

        var engineer = await db.Users.SingleOrDefaultAsync(x => x.Login == "engineer");
        EnsureDemoUser(engineer, AppRoles.CreditAnalyst, engineerPassword, hasher);

        await db.SaveChangesAsync();
    }

    private static void EnsureDemoUser(
        User? user, string role, string password, IPasswordHasher<User> hasher)
    {
        if (user is null) return;

        if (user.Role != role)
            user.Role = role;

        var verification = string.IsNullOrWhiteSpace(user.PasswordHash)
            ? PasswordVerificationResult.Failed
            : hasher.VerifyHashedPassword(user, user.PasswordHash, password);

        if (verification == PasswordVerificationResult.Failed)
            user.PasswordHash = hasher.HashPassword(user, password);
        else if (verification == PasswordVerificationResult.SuccessRehashNeeded)
            user.PasswordHash = hasher.HashPassword(user, password);
    }
}

