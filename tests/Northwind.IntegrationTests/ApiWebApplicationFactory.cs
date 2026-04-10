using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Northwind.Infrastructure.Persistence;

namespace Northwind.IntegrationTests;

/// <summary>
/// Boots the real API against a per-run test database.
/// Each factory instance gets a unique database name so test classes
/// run in full isolation — no shared state between classes.
/// The database is created on first access (Program.cs EnsureCreated)
/// and dropped in DisposeAsync so nothing accumulates on the server.
/// </summary>
public sealed class ApiWebApplicationFactory
    : WebApplicationFactory<Program>, IAsyncLifetime
{
    // Unique per factory instance → unique per test class.
    private readonly string _dbName =
        $"NorthwindMigrationLab_Test_{Guid.NewGuid():N}";

    // DB creation is handled by Program.cs (EnsureCreated in "Test" env).
    // Accessing Services here starts the host, which runs Program.cs.
    Task IAsyncLifetime.InitializeAsync()
    {
        _ = Services; // trigger host build → EnsureCreated runs in Program.cs
        return Task.CompletedTask;
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        // Drop the per-run DB so we don't accumulate test databases.
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NorthwindDbContext>();
        await db.Database.EnsureDeletedAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");

        builder.ConfigureServices(services =>
        {
            // Swap out the prod DbContext registration for one that points
            // to this factory's unique test database.
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<NorthwindDbContext>));
            if (descriptor is not null)
                services.Remove(descriptor);

            services.AddDbContext<NorthwindDbContext>(options =>
                options.UseSqlServer(
                    $"Server=.;Database={_dbName};Trusted_Connection=True;TrustServerCertificate=True"));
        });
    }
}
