using Northwind.Application.Abstractions;
using Northwind.Domain.Entities;

namespace Northwind.UnitTests.Application.Fakes;

/// <summary>
/// In-memory stub used only in unit tests — no EF, no SQL.
/// </summary>
internal sealed class FakeOrderRepository : IOrderRepository
{
    private readonly List<Order> _store = [];

    public Task<IReadOnlyList<Order>> ListAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<Order>>(_store.AsReadOnly());

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(_store.FirstOrDefault(o => o.Id == id));

    public Task AddAsync(Order order, CancellationToken ct = default)
    {
        _store.Add(order);
        return Task.CompletedTask;
    }
}
