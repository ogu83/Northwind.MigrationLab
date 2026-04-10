using Northwind.Application.DTOs;

namespace Northwind.Application.Abstractions;

/// <summary>
/// Raw read path for hot reporting queries.
/// Bypasses EF Core's change tracker — faster for projections that
/// don't need graph tracking. Demo checkpoint 4.
/// </summary>
public interface IOrderReadQueries
{
    /// <summary>Returns a lightweight order summary list via raw SQL.</summary>
    Task<IReadOnlyList<OrderSummaryDto>> ListSummaryAsync(CancellationToken ct = default);
}
