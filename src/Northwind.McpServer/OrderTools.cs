using System.ComponentModel;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;
using Northwind.Application.Abstractions;
using Northwind.Application.DTOs;
using Northwind.Application.Services;
using Northwind.Domain.Entities;
using Northwind.Infrastructure.Options;

namespace Northwind.McpServer;

/// <summary>
/// MCP tools for interacting with the Northwind order management system.
/// Exposes three tools: list summaries, get single order, queue import job.
/// </summary>
[McpServerToolType]
public sealed class OrderTools(
    IOrderService orders,
    IOrderReadQueries summaries,
    IImportQueue queue,
    IOptions<ImportOptions> importOptions)
{
    /// <summary>
    /// List lightweight order summaries (read-optimized query).
    /// </summary>
    [McpServerTool]
    [Description("List lightweight order summaries with customer ID and status.")]
    public Task<IReadOnlyList<OrderSummaryDto>> ListOrderSummaries(
        CancellationToken ct = default)
        => summaries.ListSummaryAsync(ct);

    /// <summary>
    /// Get a single order by its GUID with full details.
    /// </summary>
    [McpServerTool]
    [Description("Get a single order by its GUID ID with customer ID, status, and items.")]
    public Task<OrderDto?> GetOrder(
        Guid id,
        CancellationToken ct = default)
        => orders.GetByIdAsync(id, ct);

    /// <summary>
    /// Queue a legacy order import job for background processing.
    /// Returns the job ID so the caller can track progress.
    /// </summary>
    [McpServerTool]
    [Description("Queue the legacy order import job for background processing. Returns the job ID.")]
    public async Task<object> QueueOrderImport(
        CancellationToken ct = default)
    {
        var job = ImportJob.Create(importOptions.Value.SourceTable);
        await queue.EnqueueAsync(job, ct);
        return new { jobId = job.Id };
    }
}
