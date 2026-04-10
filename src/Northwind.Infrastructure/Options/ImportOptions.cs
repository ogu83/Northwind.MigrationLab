namespace Northwind.Infrastructure.Options;

// ✅ AFTER: typed options — no magic strings anywhere in the import pipeline.
public sealed class ImportOptions
{
    public const string SectionName = "Import";

    public int BatchSize { get; init; } = 100;
    public string SourceTable { get; init; } = "LegacyOrders";
}
