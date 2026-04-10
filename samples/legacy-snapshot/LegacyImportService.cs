using System.Data;
using Microsoft.Data.SqlClient;

namespace LegacySnapshot;

// ❌ BEFORE: synchronous import service that runs everything on the request thread.
// The caller (controller) blocks until every row is processed.
// No cancellation, no progress reporting, no resilience.
// On a large import this holds a request open for minutes and
// exhausts the thread pool under load.
public class LegacyImportService
{
    private readonly IConfiguration _configuration;

    // ❌ IConfiguration injected directly — not a typed options class.
    // Any key rename in appsettings.json silently returns null at runtime.
    public LegacyImportService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // ❌ Called synchronously from the controller action.
    // Returns the number of rows imported. Throws on any error.
    public int ImportOrders(string sourceTable)
    {
        // ❌ Magic string key. Typos compile fine.
        var batchSize = int.Parse(
            _configuration["Import:BatchSize"] ?? "50");

        // ❌ Reads directly from the legacy source table.
        // No adapter, no abstraction — just raw SQL inline in the service.
        var sql = $"SELECT TOP {batchSize} * FROM {sourceTable} WHERE Imported = 0";

        var importedCount = 0;

        // ❌ Uses the static helper — coupling import logic to infrastructure
        // makes this class impossible to unit test without a real database.
        using var connection = StaticDbHelper.OpenConnection();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        var destConnectionString = _configuration["ConnectionStrings:NorthwindLegacy"]
            ?? throw new InvalidOperationException("Destination connection string missing.");

        while (reader.Read())
        {
            // ❌ Opens a new connection for every row. Under load this is
            // catastrophic — but it "works" in the demo environment.
            using var destConn = new SqlConnection(destConnectionString);
            destConn.Open();

            var insert = new SqlCommand(
                "INSERT INTO Orders (CustomerId, CreatedAt) VALUES (@cid, @ts)",
                destConn);
            insert.Parameters.AddWithValue("@cid", reader["CustomerId"]);
            insert.Parameters.AddWithValue("@ts", DateTime.Now); // ❌ DateTime.Now, not UTC

            insert.ExecuteNonQuery();
            importedCount++;
        }

        return importedCount;
    }
}
