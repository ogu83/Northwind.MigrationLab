using Northwind.Domain.Entities;
using Northwind.Infrastructure.Workers;

namespace Northwind.UnitTests.Infrastructure;

public class ImportChannelTests
{
    [Fact]
    public async Task EnqueueAsync_WritesJobToChannel()
    {
        var channel = new ImportChannel();
        var job = ImportJob.Create("LegacyOrders");

        await channel.EnqueueAsync(job);

        // Channel should have one item available to read immediately.
        Assert.True(channel.Reader.TryRead(out var read));
        Assert.Equal(job.Id, read!.Id);
    }

    [Fact]
    public async Task EnqueueAsync_MultipleJobs_PreservesOrder()
    {
        var channel = new ImportChannel();
        var job1 = ImportJob.Create("Table1");
        var job2 = ImportJob.Create("Table2");

        await channel.EnqueueAsync(job1);
        await channel.EnqueueAsync(job2);

        channel.Reader.TryRead(out var first);
        channel.Reader.TryRead(out var second);

        Assert.Equal(job1.Id, first!.Id);
        Assert.Equal(job2.Id, second!.Id);
    }

    [Fact]
    public async Task EnqueueAsync_ChannelIsEmpty_BeforeAnyEnqueue()
    {
        var channel = new ImportChannel();

        Assert.False(channel.Reader.TryRead(out _));
    }
}
