using Northwind.Domain.Entities;
using Northwind.Domain.Enums;

namespace Northwind.UnitTests.Domain;

public class ImportJobTests
{
    [Fact]
    public void Create_SetsStatusToPending()
    {
        var job = ImportJob.Create("LegacyOrders");

        Assert.Equal(ImportJobStatus.Pending, job.Status);
    }

    [Fact]
    public void Create_SetsSourceTable()
    {
        var job = ImportJob.Create("LegacyOrders");

        Assert.Equal("LegacyOrders", job.SourceTable);
    }

    [Fact]
    public void Create_SetsRequestedAtToRecentUtc()
    {
        var before = DateTimeOffset.UtcNow;
        var job = ImportJob.Create("LegacyOrders");
        var after = DateTimeOffset.UtcNow;

        Assert.InRange(job.RequestedAt, before, after);
    }

    [Fact]
    public void Start_TransitionsFromPendingToProcessing()
    {
        var job = ImportJob.Create("LegacyOrders");

        job.Start();

        Assert.Equal(ImportJobStatus.Processing, job.Status);
    }

    [Fact]
    public void Start_ThrowsWhenAlreadyProcessing()
    {
        var job = ImportJob.Create("LegacyOrders");
        job.Start();

        Assert.Throws<InvalidOperationException>(() => job.Start());
    }

    [Fact]
    public void Complete_TransitionsFromProcessingToDone()
    {
        var job = ImportJob.Create("LegacyOrders");
        job.Start();

        job.Complete();

        Assert.Equal(ImportJobStatus.Done, job.Status);
    }

    [Fact]
    public void Complete_ThrowsWhenNotProcessing()
    {
        var job = ImportJob.Create("LegacyOrders");

        Assert.Throws<InvalidOperationException>(() => job.Complete());
    }

    [Fact]
    public void Fail_TransitionsFromProcessingToFailed()
    {
        var job = ImportJob.Create("LegacyOrders");
        job.Start();

        job.Fail();

        Assert.Equal(ImportJobStatus.Failed, job.Status);
    }

    [Fact]
    public void Fail_ThrowsWhenNotProcessing()
    {
        var job = ImportJob.Create("LegacyOrders");

        Assert.Throws<InvalidOperationException>(() => job.Fail());
    }
}
