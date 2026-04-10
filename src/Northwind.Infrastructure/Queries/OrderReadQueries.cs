using System.Data;
using Microsoft.EntityFrameworkCore;
using Northwind.Application.Abstractions;
using Northwind.Application.DTOs;
using Northwind.Infrastructure.Persistence;

namespace Northwind.Infrastructure.Queries;

// ✅ AFTER (Demo checkpoint 4 — raw SQL read path):
// EF Core is a tool, not a religion. Use it for the normal write path.
// For hot reporting queries, go directly to the connection — less
// overhead, explicit projection, no graph loading.
internal sealed class OrderReadQueries(NorthwindDbContext db) : IOrderReadQueries
{
    public async Task<IReadOnlyList<OrderSummaryDto>> ListSummaryAsync(CancellationToken ct = default)
    {
        var conn = db.Database.GetDbConnection();

        if (conn.State != ConnectionState.Open)
            await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT
                o.Id,
                o.CustomerId,
                o.Status,
                o.CreatedAt,
                COUNT(i.Id) AS ItemCount
            FROM Orders o
            LEFT JOIN OrderItems i ON i.OrderId = o.Id
            GROUP BY o.Id, o.CustomerId, o.Status, o.CreatedAt
            ORDER BY o.CreatedAt DESC
            """;

        await using var reader = await cmd.ExecuteReaderAsync(ct);

        var results = new List<OrderSummaryDto>();

        while (await reader.ReadAsync(ct))
        {
            results.Add(new OrderSummaryDto(
                reader.GetGuid(0),
                reader.GetString(1),
                reader.GetString(2),
                new DateTimeOffset(reader.GetDateTime(3), TimeSpan.Zero),
                reader.GetInt32(4)));
        }

        return results;
    }
}
