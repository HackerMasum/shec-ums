using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShEC.UMS.Application.Authentication;
using ShEC.UMS.Infrastructure.Identity;
using ShEC.UMS.Infrastructure.Persistence;

namespace ShEC.UMS.Api.Authentication;

internal static class IdentityBootstrapper
{
    public static async Task RunAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ShECUmsDbContext>();

        var roles = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        var users = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        if ((await db.Database.GetPendingMigrationsAsync()).Any())
        {
            throw new InvalidOperationException(
                "Apply pending database migrations first.");
        }

        var email = Environment
            .GetEnvironmentVariable("SHEC_BOOTSTRAP_EMAIL")?.Trim();

        var displayName = Environment
            .GetEnvironmentVariable("SHEC_BOOTSTRAP_NAME")?.Trim();

        var password = Environment
            .GetEnvironmentVariable("SHEC_BOOTSTRAP_PASSWORD");

        Environment.SetEnvironmentVariable(
            "SHEC_BOOTSTRAP_PASSWORD", null);

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(displayName) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Administrator credentials are required.");
        }

        if (email.Length > 256 || displayName.Length > 200)
        {
            throw new InvalidOperationException(
                "Administrator details exceed the permitted length.");
        }

        await using var transaction =
            await db.Database.BeginTransactionAsync();

        await db.Database.ExecuteSqlRawAsync(
            "SELECT pg_advisory_xact_lock(731026291)");

        foreach (var roleName in SystemRoles.All)
        {
            if (!await roles.RoleExistsAsync(roleName))
            {
                EnsureSucceeded(await roles.CreateAsync(
                    new IdentityRole<Guid>(roleName)));
            }
        }

        var existingUser = await users.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            if (!existingUser.IsActive ||
                !await users.IsInRoleAsync(
                    existingUser, SystemRoles.SuperAdmin))
            {
                throw new InvalidOperationException(
                    "The existing account is not an active SuperAdmin.");
            }

            await transaction.CommitAsync();

            Console.WriteLine(
                "Roles verified. Existing administrator unchanged.");

            return;
        }

        var administrators = await users.GetUsersInRoleAsync(
            SystemRoles.SuperAdmin);

        if (administrators.Count > 0)
        {
            throw new InvalidOperationException(
                "A SuperAdmin already exists. Use account management.");
        }

        var administrator = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = displayName,
            IsActive = true,
            LockoutEnabled = true
        };

        EnsureSucceeded(await users.CreateAsync(
            administrator, password));

        EnsureSucceeded(await users.AddToRoleAsync(
            administrator, SystemRoles.SuperAdmin));

        await transaction.CommitAsync();

        Console.WriteLine("System roles initialized.");
        Console.WriteLine("SuperAdmin account created.");
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join(
            "; ",
            result.Errors.Select(error => error.Description));

        throw new InvalidOperationException(errors);
    }
}
