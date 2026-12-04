using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Api.Domain;

namespace RestaurantOrderSystem.Api.Data;

public static class DbSeeder
{
    // Creates the first admin account, but only if there are no users yet
    public static async Task SeedAdminAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        if (await db.Users.AnyAsync()) return;

        var password = config["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(password)) return;   // no password configured, so no admin is created

        var admin = new User { UserName = "admin", Role = UserRole.Admin };
        admin.PasswordHash = hasher.HashPassword(admin, password);   // stores only the hash
        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}