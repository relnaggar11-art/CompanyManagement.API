using CompanyManagement.Api.Models;
using CompanyManagement.Api.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CompanyManagement.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;

        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");
        var context = provider.GetRequiredService<AppDbContext>();
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var seedUsers = provider.GetRequiredService<IOptions<SeedUsersSettings>>().Value;

        await context.Database.MigrateAsync();

        foreach (var roleName in new[] { Roles.Admin, Roles.Employee })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        await SeedUserAsync(
            userManager,
            logger,
            seedUsers.AdminEmail,
            seedUsers.AdminPassword,
            "System Administrator",
            Roles.Admin);

        await SeedUserAsync(
            userManager,
            logger,
            seedUsers.EmployeeEmail,
            seedUsers.EmployeePassword,
            "Default Employee",
            Roles.Employee);

        if (!await context.Departments.AnyAsync())
        {
            context.Departments.AddRange(
                new Department
                {
                    Name = "Engineering",
                    Description = "Software engineering and product development",
                    Location = "Building A"
                },
                new Department
                {
                    Name = "Human Resources",
                    Description = "People operations and talent acquisition",
                    Location = "Building B"
                });

            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedUserAsync(
        UserManager<ApplicationUser> userManager,
        ILogger logger,
        string email,
        string password,
        string fullName,
        string role)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "Seed credentials for role '{Role}' are empty. Skipping user seeding. Configure them under 'SeedUsers' via dotnet user-secrets.",
                role);
            return;
        }

        var existingUser = await userManager.FindByEmailAsync(email.Trim());
        if (existingUser is not null)
        {
            if (!await userManager.IsInRoleAsync(existingUser, role))
            {
                await userManager.AddToRoleAsync(existingUser, role);
            }
            return;
        }

        var user = new ApplicationUser
        {
            FullName = fullName,
            Email = email.Trim(),
            UserName = email.Trim(),
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            logger.LogWarning("Failed to seed '{Role}' user: {Errors}", role, errors);
            return;
        }

        await userManager.AddToRoleAsync(user, role);
    }
}
