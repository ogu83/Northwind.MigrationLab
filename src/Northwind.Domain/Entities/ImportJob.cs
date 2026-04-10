using Northwind.Domain.Enums;

namespace Northwind.Domain.Entities;

public sealed class ImportJob
{
    public Guid Id { get; private set; }
    public DateTimeOffset RequestedAt { get; private set; }
    public ImportJobStatus Status { get; private set; }
    public string SourceTable { get; private set; } = string.Empty;

    private ImportJob() { }

    public static ImportJob Create(string sourceTable)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceTable);

        return new ImportJob
        {
            Id = Guid.NewGuid(),
            RequestedAt = DateTimeOffset.UtcNow,
            Status = ImportJobStatus.Pending,
            SourceTable = sourceTable,
        };
    }

    public void Start()
    {
        if (Status != ImportJobStatus.Pending)
            throw new InvalidOperationException(
                $"Cannot start an import job in '{Status}' status. Expected '{ImportJobStatus.Pending}'.");

        Status = ImportJobStatus.Processing;
    }

    public void Complete()
    {
        if (Status != ImportJobStatus.Processing)
            throw new InvalidOperationException(
                $"Cannot complete an import job in '{Status}' status. Expected '{ImportJobStatus.Processing}'.");

        Status = ImportJobStatus.Done;
    }

    public void Fail()
    {
        if (Status != ImportJobStatus.Processing)
            throw new InvalidOperationException(
                $"Cannot fail an import job in '{Status}' status. Expected '{ImportJobStatus.Processing}'.");

        Status = ImportJobStatus.Failed;
    }
}
