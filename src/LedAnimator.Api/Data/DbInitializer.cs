using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LedAnimator.Api.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(
        LedAnimatorDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILogger logger)
    {
        // Apply pending migrations
        await context.Database.MigrateAsync();

        // Create roles
        string[] roles = ["Admin", "User", "ApiUser"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Created role: {Role}", role);
            }
        }

        // Create admin user if none exists
        if (!await userManager.Users.AnyAsync())
        {
            var adminPassword = GenerateSecurePassword();
            var adminUser = new ApplicationUser
            {
                UserName = "admin",
                Email = "admin@localhost",
                DisplayName = "Administrator",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                logger.LogWarning("========================================");
                logger.LogWarning("ADMIN USER CREATED");
                logger.LogWarning("Username: admin");
                logger.LogWarning("Password: {Password}", adminPassword);
                logger.LogWarning("Please change this password immediately!");
                logger.LogWarning("========================================");
            }
            else
            {
                logger.LogError("Failed to create admin user: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        // Seed default effects if none exist
        if (!await context.Effects.AnyAsync())
        {
            await SeedDefaultEffectsAsync(context);
            logger.LogInformation("Seeded default effects");
        }
    }

    private static string GenerateSecurePassword()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%&*";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 16)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    private static async Task SeedDefaultEffectsAsync(LedAnimatorDbContext context)
    {
        var effects = new[]
        {
            new Shared.Models.Effect { Name = "Off", EffectType = Shared.Enums.EffectType.Off, Description = "Turn off all LEDs" },
            new Shared.Models.Effect { Name = "Full White", EffectType = Shared.Enums.EffectType.FullOn, PrimaryColor = "#FFFFFF", Description = "Solid white" },
            new Shared.Models.Effect { Name = "Full Red", EffectType = Shared.Enums.EffectType.FullOn, PrimaryColor = "#FF0000", Description = "Solid red" },
            new Shared.Models.Effect { Name = "Full Green", EffectType = Shared.Enums.EffectType.FullOn, PrimaryColor = "#00FF00", Description = "Solid green" },
            new Shared.Models.Effect { Name = "Full Blue", EffectType = Shared.Enums.EffectType.FullOn, PrimaryColor = "#0000FF", Description = "Solid blue" },
            new Shared.Models.Effect { Name = "Color Wipe", EffectType = Shared.Enums.EffectType.Wipe, PrimaryColor = "#FFFFFF", Description = "Wipe from start to end" },
            new Shared.Models.Effect { Name = "Rainbow", EffectType = Shared.Enums.EffectType.Rainbow, Description = "Rainbow cycle" },
            new Shared.Models.Effect { Name = "Breathe", EffectType = Shared.Enums.EffectType.Breathe, PrimaryColor = "#FFFFFF", Description = "Breathing/pulsing effect" },
            new Shared.Models.Effect { Name = "Chase", EffectType = Shared.Enums.EffectType.Chase, PrimaryColor = "#FFFFFF", Description = "Running chase lights" },
            new Shared.Models.Effect { Name = "Fire", EffectType = Shared.Enums.EffectType.Fire, Description = "Fire simulation" },
        };

        context.Effects.AddRange(effects);
        await context.SaveChangesAsync();
    }
}
