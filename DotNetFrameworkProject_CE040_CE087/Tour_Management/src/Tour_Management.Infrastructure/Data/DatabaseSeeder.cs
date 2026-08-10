using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tour_Management.Domain.Entities;

namespace Tour_Management.Infrastructure.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration, IHostEnvironment environment, CancellationToken cancellationToken)
    {
        var context = services.GetRequiredService<TourManagementDbContext>();
        if (!environment.IsDevelopment() && context.Database.IsRelational())
        {
            await context.Database.MigrateAsync(cancellationToken);
        }
        else
        {
            await context.Database.EnsureCreatedAsync(cancellationToken);
        }

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        if (!await roleManager.RoleExistsAsync("Administrator"))
        {
            await roleManager.CreateAsync(new IdentityRole("Administrator"));
        }

        var adminEmail = configuration["AdminUser:Email"] ?? "admin@gmail.com";
        var adminPassword = configuration["AdminUser:Password"] ?? "ChangeThisAdminPassword123!";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Administrator");
            }
        }

        if (!await context.Tours.AnyAsync(cancellationToken))
        {
            context.Tours.AddRange(
                new Tour { Name = "Goa Beach Escape", Place = "Goa", Days = 5, Price = 25000m, Locations = "Panaji, Calangute, Baga", Description = "A coastal tour with beaches, local cuisine, and guided sightseeing.", ImageFileName = "goa.jpg", CreatedBy = "seed" },
                new Tour { Name = "Kerala Backwaters", Place = "Kerala", Days = 6, Price = 32000m, Locations = "Kochi, Alleppey, Munnar", Description = "A relaxing tour through backwaters, hill stations, and cultural landmarks.", ImageFileName = "kerala.jpeg", CreatedBy = "seed" },
                new Tour { Name = "Kashmir Valley", Place = "Kashmir", Days = 7, Price = 45000m, Locations = "Srinagar, Gulmarg, Pahalgam", Description = "A scenic mountain tour with valleys, gardens, and local experiences.", ImageFileName = "kashmir.jpg", CreatedBy = "seed" }
            );
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
