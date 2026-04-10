using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Northwind.Api.Routes;
using Northwind.Infrastructure;
using Northwind.Infrastructure.Options;

var builder = WebApplication.CreateBuilder(args);

// ✅ AFTER — Demo checkpoint 1: typed options bound and validated at startup.
// If "Database:ConnectionString" is missing the app refuses to start.
// Compare with LegacyOrdersController reading IConfiguration directly.
builder.Services.AddOptions<DatabaseOptions>()
    .BindConfiguration(DatabaseOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<ImportOptions>()
    .BindConfiguration(ImportOptions.SectionName)
    .ValidateOnStart();

// Infrastructure — EF Core, repositories, services, import channel + worker
builder.Services.AddInfrastructure();

// ✅ AFTER — Demo checkpoint 2: predictable error shapes everywhere.
builder.Services.AddProblemDetails();

// ✅ .NET 10 unified validation — automatic 400 + ProblemDetails for invalid request bodies.
builder.Services.AddValidation();

// ✅ Built-in OpenAPI generation — no extra package needed in .NET 10.
builder.Services.AddOpenApi();

// ✅ Health checks — SQL Server connectivity verified on every probe.
builder.Services.AddHealthChecks()
    .AddSqlServer(
        sp => sp.GetRequiredService<IOptions<DatabaseOptions>>().Value.ConnectionString,
        name: "sqlserver",
        failureStatus: HealthStatus.Unhealthy,
        tags: ["db", "sql"]);

var app = builder.Build();

// In test environment, ensure the schema is created against the
// factory-injected test database before any request is served.
if (app.Environment.IsEnvironment("Test"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider
        .GetRequiredService<Northwind.Infrastructure.Persistence.NorthwindDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

// ✅ /openapi/v1.yaml — generated OpenAPI 3.x document.
app.MapOpenApi("/openapi/v1.yaml");

// ✅ /healthz — JSON response showing each check by name and status.
app.MapHealthChecks("/healthz", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description,
            }),
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(result));
    },
});

app.MapOrderEndpoints();
app.MapImportEndpoints();

app.Run();

// Expose Program to WebApplicationFactory in integration tests.
public partial class Program { }
