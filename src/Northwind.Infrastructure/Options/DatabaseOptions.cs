using System.ComponentModel.DataAnnotations;

namespace Northwind.Infrastructure.Options;

// ✅ AFTER: typed options bound at startup.
// If ConnectionString is missing the app fails fast at startup — not
// three screens deep during a customer action.
public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    [Required]
    public string ConnectionString { get; init; } = string.Empty;
}
