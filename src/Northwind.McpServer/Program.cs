using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

// Configure logging to stderr (required for stdio transport in MCP)
builder.Logging.ClearProviders();
builder.Logging.AddConsole(o =>
{
    o.LogToStandardErrorThreshold = LogLevel.Trace;
});

// TODO: Register MCP server and tools
// - Create OrderTools class
// - Register with DI container
// - Configure stdio transport

var host = builder.Build();

// Placeholder: just exit for now (will implement MCP server next)
Console.Error.WriteLine("MCP Server starting...");
await host.RunAsync();
