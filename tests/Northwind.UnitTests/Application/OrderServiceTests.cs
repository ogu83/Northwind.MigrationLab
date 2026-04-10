using Northwind.Application.DTOs;
using Northwind.Application.Services;
using Northwind.Domain.Enums;
using Northwind.UnitTests.Application.Fakes;

namespace Northwind.UnitTests.Application;

public class OrderServiceTests
{
    private readonly FakeOrderRepository _repository = new();
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        _sut = new OrderService(_repository);
    }

    [Fact]
    public async Task CreateAsync_ReturnNewOrderId()
    {
        var command = new CreateOrderCommand("CUST-1", []);

        var id = await _sut.CreateAsync(command);

        Assert.NotEqual(Guid.Empty, id);
    }

    [Fact]
    public async Task CreateAsync_PersistsOrderWithDraftStatus()
    {
        var command = new CreateOrderCommand("CUST-1", []);

        var id = await _sut.CreateAsync(command);

        var dto = await _sut.GetByIdAsync(id);
        Assert.NotNull(dto);
        Assert.Equal(nameof(OrderStatus.Draft), dto.Status);
    }

    [Fact]
    public async Task CreateAsync_PersistsCorrectCustomerId()
    {
        var command = new CreateOrderCommand("CUST-99", []);

        var id = await _sut.CreateAsync(command);

        var dto = await _sut.GetByIdAsync(id);
        Assert.Equal("CUST-99", dto!.CustomerId);
    }

    [Fact]
    public async Task CreateAsync_PersistsItems()
    {
        var command = new CreateOrderCommand("CUST-1",
        [
            new CreateOrderItemCommand("Widget", 2, 9.99m),
            new CreateOrderItemCommand("Gadget", 1, 24.99m),
        ]);

        var id = await _sut.CreateAsync(command);

        var dto = await _sut.GetByIdAsync(id);
        Assert.Equal(2, dto!.Items.Count);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenOrderDoesNotExist()
    {
        var dto = await _sut.GetByIdAsync(Guid.NewGuid());

        Assert.Null(dto);
    }

    [Fact]
    public async Task ListAsync_ReturnsAllOrders()
    {
        await _sut.CreateAsync(new CreateOrderCommand("CUST-1", []));
        await _sut.CreateAsync(new CreateOrderCommand("CUST-2", []));

        var list = await _sut.ListAsync();

        Assert.Equal(2, list.Count);
    }

    [Fact]
    public async Task ListAsync_ReturnsEmptyList_WhenNoOrders()
    {
        var list = await _sut.ListAsync();

        Assert.Empty(list);
    }
}
