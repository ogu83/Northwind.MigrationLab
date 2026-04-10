using Microsoft.Extensions.Options;
using Northwind.Application.Abstractions;
using Northwind.Domain.Entities;
using Northwind.Infrastructure.Options;

namespace Northwind.Api.Routes;

internal static class ImportEndpoints
{
    internal static IEndpointRouteBuilder MapImportEndpoints(this IEndpointRouteBuilder app)
    {
        // ✅ POST /api/import/orders — returns 202 Accepted immediately.
        // The actual import runs on a background worker (Demo checkpoint 3).
        app.MapPost("/api/import/orders", async (
            IImportQueue queue,
            IOptions<ImportOptions> opts,
            CancellationToken ct) =>
        {
            var job = ImportJob.Create(opts.Value.SourceTable);
            await queue.EnqueueAsync(job, ct);
            return Results.Accepted(value: new { jobId = job.Id });
        })
        .WithTags("Import")
        .WithName("EnqueueImport")
        .Produces(StatusCodes.Status202Accepted);

        return app;
    }
}
