namespace Northwind.Application.DTOs;

public sealed record OrderDto(
    Guid Id,
    string CustomerId,
    string Status,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrderItemDto> Items);
