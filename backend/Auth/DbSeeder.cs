using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Auth;

public static class DbSeeder
{
    public static async Task SeedPasswordHashesAsync(
        IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var hasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<AppUser>>();

        var accounts = new[]
        {
            ("marketer", "Market123!"),
            ("lead", "Lead123!"),
            ("analyst", "Analyst123!"),
            ("analyst2", "Analyst2_123!")
        };

        foreach (var account in accounts)
        {
            var user = await db.Users
                .SingleOrDefaultAsync(x => x.Login == account.Item1);

            if (user != null && string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                user.PasswordHash = hasher.HashPassword(
                    user,
                    account.Item2
                );
            }
        }

        await db.SaveChangesAsync();
    }
}
