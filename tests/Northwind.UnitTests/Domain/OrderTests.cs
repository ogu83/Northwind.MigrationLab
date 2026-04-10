using Northwind.Domain.Entities;
using Northwind.Domain.Enums;

namespace Northwind.UnitTests.Domain;

public class OrderTests
{
    [Fact]
    public void Create_SetsStatusToDraft()
    {
        var order = Order.Create("CUST-1", []);

        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void Create_SetsCustomerId()
    {
        var order = Order.Create("CUST-42", []);

        Assert.Equal("CUST-42", order.CustomerId);
    }

    [Fact]
    public void Create_SetsCreatedAtToRecentUtc()
    {
        var before = DateTimeOffset.UtcNow;
        var order = Order.Create("CUST-1", []);
        var after = DateTimeOffset.UtcNow;

        Assert.InRange(order.CreatedAt, before, after);
    }

    [Fact]
    public void Create_AssignsNewId()
    {
        var a = Order.Create("CUST-1", []);
        var b = Order.Create("CUST-1", []);

        Assert.NotEqual(a.Id, b.Id);
    }

    [Fact]
    public void Create_PreservesItems()
    {
        var items = new[]
        {
            OrderItem.Create(Guid.NewGuid(), "Widget", 2, 9.99m),
            OrderItem.Create(Guid.NewGuid(), "Gadget", 1, 24.99m),
        };

        var order = Order.Create("CUST-1", items);

        Assert.Equal(2, order.Items.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ThrowsWhenCustomerIdIsNullOrWhitespace(string customerId)
    {
        Assert.Throws<ArgumentException>(() => Order.Create(customerId, []));
    }
}
