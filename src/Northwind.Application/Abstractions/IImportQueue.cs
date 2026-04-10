using Northwind.Domain.Entities;

namespace Northwind.Application.Abstractions;

public interface IImportQueue
{
    Task EnqueueAsync(ImportJob job, CancellationToken ct = default);
}
