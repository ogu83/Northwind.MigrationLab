using LegacySnapshot;

// ❌ BEFORE: legacy startup wiring.
// Services registered with no thought for testability or validation.
// No health checks, no OpenAPI, no ProblemDetails.

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// ❌ LegacyImportService registered directly — no interface, no way to swap
builder.Services.AddScoped<LegacyImportService>();

var app = builder.Build();

app.MapControllers();

app.Run();
