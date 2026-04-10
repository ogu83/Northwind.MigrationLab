using Microsoft.EntityFrameworkCore;
using Northwind.Application.Abstractions;
using Northwind.Domain.Entities;

namespace Northwind.Infrastructure.Persistence;

// ✅ AFTER (Demo checkpoint 4 — EF Core write path):
// Dependencies are injected, behavior is testable against a real DB,
// no static helpers, no DataTable.
internal sealed class OrderRepository(NorthwindDbContext db) : IOrderRepository
{
    public async Task<IReadOnlyList<Order>> ListAsync(CancellationToken ct = default)
        => await db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task AddAsync(Order order, CancellationToken ct = default)
    {
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
    }
}
