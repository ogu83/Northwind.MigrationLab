using Northwind.Domain.Entities;

namespace Northwind.Application.Abstractions;

public interface IOrderRepository
{
    Task<IReadOnlyList<Order>> ListAsync(CancellationToken ct = default);
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Order order, CancellationToken ct = default);
}
