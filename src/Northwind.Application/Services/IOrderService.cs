using Northwind.Application.DTOs;

namespace Northwind.Application.Services;

public interface IOrderService
{
    Task<IReadOnlyList<OrderDto>> ListAsync(CancellationToken ct = default);
    Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreateOrderCommand command, CancellationToken ct = default);
}
