using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Entities;
using MaintainHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MaintainHub.WebAPI.IntegrationTests;

public class MaintainHubApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.Single(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            services.Remove(descriptor);

            _connection.Open();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));

            using var scope = services.BuildServiceProvider().CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            context.Database.EnsureCreated();
            SeedTestData(context, passwordHasher);
        });
    }

    private static void SeedTestData(AppDbContext context, IPasswordHasher passwordHasher)
    {
        var adminRole = new Role { Name = "Admin" };
        context.Roles.Add(adminRole);
        context.SaveChanges();

        context.Users.Add(new User
        {
            FullName = "Test Admin",
            Email = "admin@maintainhub.demo",
            PasswordHash = passwordHasher.Hash("Passw0rd!"),
            RoleId = adminRole.Id
        });
        context.SaveChanges();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _connection.Dispose();
    }
}
