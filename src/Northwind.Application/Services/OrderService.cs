using Northwind.Application.Abstractions;
using Northwind.Application.DTOs;
using Northwind.Domain.Entities;

namespace Northwind.Application.Services;

public sealed class OrderService(IOrderRepository repository) : IOrderService
{
    public async Task<IReadOnlyList<OrderDto>> ListAsync(CancellationToken ct = default)
    {
        var orders = await repository.ListAsync(ct);
        return [.. orders.Select(ToDto)];
    }

    public async Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var order = await repository.GetByIdAsync(id, ct);
        return order is null ? null : ToDto(order);
    }

    public async Task<Guid> CreateAsync(CreateOrderCommand command, CancellationToken ct = default)
    {
        // Generate the orderId once so items reference the same FK as the order.
        var orderId = Guid.NewGuid();

        var items = command.Items
            .Select(i => OrderItem.Create(orderId, i.ProductName, i.Quantity, i.UnitPrice))
            .ToList();

        var order = Order.Create(command.CustomerId, items, orderId);

        await repository.AddAsync(order, ct);

        return order.Id;
    }

    private static OrderDto ToDto(Order order) => new(
        order.Id,
        order.CustomerId,
        order.Status.ToString(),
        order.CreatedAt,
        [.. order.Items.Select(i => new OrderItemDto(i.Id, i.ProductName, i.Quantity, i.UnitPrice))]);
}
