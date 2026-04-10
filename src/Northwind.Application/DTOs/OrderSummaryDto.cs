namespace Northwind.Application.DTOs;

/// <summary>Lightweight read model used by the raw SQL read path.</summary>
public sealed record OrderSummaryDto(
    Guid Id,
    string CustomerId,
    string Status,
    DateTimeOffset CreatedAt,
    int ItemCount);
