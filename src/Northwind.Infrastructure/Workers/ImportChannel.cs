using System.Threading.Channels;
using Northwind.Application.Abstractions;
using Northwind.Domain.Entities;

namespace Northwind.Infrastructure.Workers;

// ✅ AFTER — Demo checkpoint 3:
// Wraps System.Threading.Channels — no external broker, no NuGet package,
// ships with .NET. Requests enqueue and return immediately; the worker
// reads from the other end asynchronously.
public sealed class ImportChannel : IImportQueue
{
    private readonly Channel<ImportJob> _channel =
        Channel.CreateUnbounded<ImportJob>(new UnboundedChannelOptions
        {
            SingleReader = true,
        });

    /// <summary>Exposed so <see cref="ImportWorker"/> can read jobs.</summary>
    public ChannelReader<ImportJob> Reader => _channel.Reader;

    public async Task EnqueueAsync(ImportJob job, CancellationToken ct = default)
        => await _channel.Writer.WriteAsync(job, ct);
}
