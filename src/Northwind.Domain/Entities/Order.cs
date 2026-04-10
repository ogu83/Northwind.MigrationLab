using Northwind.Domain.Enums;

namespace Northwind.Domain.Entities;

public sealed class Order
{
    // Backing field — EF Core uses this as the collection navigation target.
    // The public surface stays IReadOnlyList<T> so callers can't mutate it.
    private List<OrderItem> _items = [];

    public Guid Id { get; private set; }
    public string CustomerId { get; private set; } = string.Empty;
    public OrderStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public IReadOnlyList<OrderItem> Items => _items;

    private Order() { }

    public static Order Create(string customerId, IEnumerable<OrderItem> items, Guid? id = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerId);

        var order = new Order
        {
            Id = id ?? Guid.NewGuid(),
            CustomerId = customerId,
            Status = OrderStatus.Draft,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        // Static factory is inside Order so it can access the private backing field.
        order._items = [.. items];

        return order;
    }
}
