using Northwind.Application.Abstractions;
using Northwind.Domain.Entities;

namespace Northwind.Infrastructure.Workers;

/// <summary>
/// Placeholder until Task 6 wires the real Channel-based import queue.
/// Accepts enqueue calls without processing them.
/// </summary>
internal sealed class NullImportQueue : IImportQueue
{
    public Task EnqueueAsync(ImportJob job, CancellationToken ct = default)
        => Task.CompletedTask;
}
