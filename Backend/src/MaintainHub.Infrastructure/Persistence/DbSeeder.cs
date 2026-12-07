using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MaintainHub.Infrastructure.Persistence;

public static class DbSeeder
{
    private static readonly string[] RoleNames = { "Admin", "Supervisor", "Technician", "Requester" };

    public static async Task SeedAsync(AppDbContext context, IPasswordHasher passwordHasher)
    {
        await context.Database.MigrateAsync();

        if (!await context.Roles.AnyAsync())
        {
            context.Roles.AddRange(RoleNames.Select(name => new Role { Name = name }));
            await context.SaveChangesAsync();
        }

        if (!await context.Users.AnyAsync())
        {
            var admin = await context.Roles.FirstAsync(r => r.Name == "Admin");
            var supervisor = await context.Roles.FirstAsync(r => r.Name == "Supervisor");
            var technician = await context.Roles.FirstAsync(r => r.Name == "Technician");

            context.Users.AddRange(
                new User
                {
                    FullName = "System Admin",
                    Email = "admin@maintainhub.demo",
                    PasswordHash = passwordHasher.Hash("Passw0rd!"),
                    RoleId = admin.Id
                },
                new User
                {
                    FullName = "Facilities Supervisor",
                    Email = "supervisor@maintainhub.demo",
                    PasswordHash = passwordHasher.Hash("Passw0rd!"),
                    RoleId = supervisor.Id
                },
                new User
                {
                    FullName = "Maintenance Technician",
                    Email = "technician@maintainhub.demo",
                    PasswordHash = passwordHasher.Hash("Passw0rd!"),
                    RoleId = technician.Id
                });

            await context.SaveChangesAsync();
        }

        if (!await context.Sites.AnyAsync())
        {
            var site = new Site { Name = "Main Campus", Address = "Ha'il, Saudi Arabia" };
            context.Sites.Add(site);
            await context.SaveChangesAsync();

            var locations = new[]
            {
                new Location { Name = "Building A - Ground Floor", Floor = "G", SiteId = site.Id },
                new Location { Name = "Building A - First Floor", Floor = "1", SiteId = site.Id },
                new Location { Name = "Building B - Ground Floor", Floor = "G", SiteId = site.Id }
            };
            context.Locations.AddRange(locations);
            await context.SaveChangesAsync();

            var categories = new[]
            {
                new AssetCategory { Name = "HVAC" },
                new AssetCategory { Name = "Electrical" },
                new AssetCategory { Name = "Plumbing" },
                new AssetCategory { Name = "Fire Safety" }
            };
            context.AssetCategories.AddRange(categories);
            await context.SaveChangesAsync();

            context.Assets.AddRange(
                new Asset
                {
                    Name = "Rooftop AC Unit 1", Code = "HVAC-001", Manufacturer = "Carrier",
                    LocationId = locations[0].Id, AssetCategoryId = categories[0].Id, Status = AssetStatus.Operational
                },
                new Asset
                {
                    Name = "Main Distribution Panel", Code = "ELEC-001", Manufacturer = "Schneider",
                    LocationId = locations[1].Id, AssetCategoryId = categories[1].Id, Status = AssetStatus.Operational
                },
                new Asset
                {
                    Name = "Fire Extinguisher Cabinet", Code = "FIRE-001",
                    LocationId = locations[2].Id, AssetCategoryId = categories[3].Id, Status = AssetStatus.Operational
                });

            await context.SaveChangesAsync();
        }
    }
}
