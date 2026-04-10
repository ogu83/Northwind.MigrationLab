using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Northwind.Infrastructure.Persistence;

/// <summary>
/// Used by <c>dotnet ef</c> at design time (migrations, scaffolding).
/// Keeps migration commands self-contained — no need to start the API.
/// </summary>
internal sealed class NorthwindDbContextFactory : IDesignTimeDbContextFactory<NorthwindDbContext>
{
    public NorthwindDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<NorthwindDbContext>()
            .UseSqlServer(
                "Server=.;Database=NorthwindMigrationLab;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new NorthwindDbContext(options);
    }
}
