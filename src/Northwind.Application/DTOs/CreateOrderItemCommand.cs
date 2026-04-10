namespace Northwind.Application.DTOs;

public sealed record CreateOrderItemCommand(
    string ProductName,
    int Quantity,
    decimal UnitPrice);
