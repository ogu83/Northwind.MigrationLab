using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Northwind.Domain.Entities;
using Northwind.Infrastructure.Persistence;

namespace Northwind.Infrastructure.Workers;

// ✅ AFTER — Demo checkpoint 3:
// BackgroundService reads from the channel. The HTTP request that
// enqueued the job has already returned 202 — this runs off the
// request thread entirely.
public sealed class ImportWorker(
    ImportChannel channel,
    IServiceScopeFactory scopeFactory,
    ILogger<ImportWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Import worker started.");

        await foreach (var job in channel.Reader.ReadAllAsync(stoppingToken))
        {
            await ProcessJobAsync(job, stoppingToken);
        }

        logger.LogInformation("Import worker stopped.");
    }

    private async Task ProcessJobAsync(ImportJob job, CancellationToken ct)
    {
        // Each job gets its own scope — DbContext is not thread-safe and
        // must not be shared between background work and request handlers.
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NorthwindDbContext>();

        try
        {
            job.Start(); // Pending → Processing
            db.ImportJobs.Add(job);
            await db.SaveChangesAsync(ct);

            logger.LogInformation(
                "Import job {JobId} started. Source: {SourceTable}",
                job.Id, job.SourceTable);

            // In a real migration this calls the legacy adapter.
            // For the demo, we simulate work with a short delay so the
            // async behaviour is visible in the terminal logs.
            await Task.Delay(500, ct);

            job.Complete(); // Processing → Done
            db.ImportJobs.Update(job);
            await db.SaveChangesAsync(ct);

            logger.LogInformation("Import job {JobId} completed.", job.Id);
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Import job {JobId} cancelled.", job.Id);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Import job {JobId} failed.", job.Id);

            try
            {
                job.Fail(); // Processing → Failed
                db.ImportJobs.Update(job);
                await db.SaveChangesAsync(CancellationToken.None); // don't cancel the failure record
            }
            catch (Exception inner)
            {
                logger.LogError(inner, "Failed to persist failure status for job {JobId}.", job.Id);
            }
        }
    }
}
