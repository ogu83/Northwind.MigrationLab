using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Northwind.Infrastructure;
using Northwind.Infrastructure.Options;

var builder = Host.CreateApplicationBuilder(args);

// Configure logging to stderr (required for stdio transport in MCP)
builder.Logging.ClearProviders();
builder.Logging.AddConsole(o =>
{
    o.LogToStandardErrorThreshold = LogLevel.Trace;
});

// Register typed options
builder.Services.AddOptions<DatabaseOptions>()
    .BindConfiguration(DatabaseOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<ImportOptions>()
    .BindConfiguration(ImportOptions.SectionName)
    .ValidateOnStart();

// Register infrastructure services (IOrderService, IOrderReadQueries, IImportQueue, etc.)
builder.Services.AddInfrastructure();

// Register MCP server with stdio transport and tool discovery
// Tools are discovered via [McpServerToolType] and [McpServerTool] attributes
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

var host = builder.Build();

Console.Error.WriteLine("MCP Server starting with stdio transport...");
await host.RunAsync();
