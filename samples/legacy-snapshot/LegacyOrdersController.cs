using System.Data;
using Microsoft.AspNetCore.Mvc;

namespace LegacySnapshot;

// ❌ BEFORE: MVC controller with direct IConfiguration injection.
// Every pain point for migration is represented here:
//   • IConfiguration injected directly — no typed options, no startup validation
//   • Direct call to StaticDbHelper — no interface, not testable
//   • Blocking import on the request thread — caller waits until done
//   • Raw DataTable returned as JSON — no contract, no versioning
//   • Inconsistent error handling — some paths return 500, some swallow exceptions
[ApiController]
[Route("api/[controller]")]
public class LegacyOrdersController : ControllerBase
{
    private readonly IConfiguration _configuration; // ❌ raw IConfiguration
    private readonly LegacyImportService _importService;

    public LegacyOrdersController(
        IConfiguration configuration,       // ❌ not typed options
        LegacyImportService importService)
    {
        _configuration = configuration;
        _importService = importService;
    }

    // GET /api/legacyorders
    // ❌ Returns DataTable serialised as JSON — column names leak DB schema,
    // shape changes with every query tweak, no paging contract.
    [HttpGet]
    public IActionResult GetOrders()
    {
        // ❌ Magic string key. Falls back to hardcoded default nobody knows about.
        var maxRows = _configuration["Orders:MaxRows"] ?? "100";

        var sql = $"SELECT TOP {maxRows} OrderId, CustomerId, CreatedAt FROM Orders";

        try
        {
            var table = StaticDbHelper.ExecuteQuery(sql); // ❌ static coupling
            return Ok(table);
        }
        catch (Exception ex)
        {
            // ❌ Leaks internal exception message to the caller
            return StatusCode(500, $"Database error: {ex.Message}");
        }
    }

    // GET /api/legacyorders/{id}
    [HttpGet("{id}")]
    public IActionResult GetOrder(int id)
    {
        var sql = $"SELECT * FROM Orders WHERE OrderId = {id}"; // ❌ SQL injection risk

        var table = StaticDbHelper.ExecuteQuery(sql);

        if (table.Rows.Count == 0)
            return NotFound(); // only correct thing here

        // ❌ Returns DataRow as a dictionary — no contract, breaks on column renames
        var row = table.Rows[0];
        var result = table.Columns
            .Cast<DataColumn>()
            .ToDictionary(col => col.ColumnName, col => row[col]);

        return Ok(result);
    }

    // POST /api/legacyorders/import
    // ❌ Blocking import — HTTP client waits until every row is processed.
    // No 202 Accepted, no job ID, no way to check progress.
    [HttpPost("import")]
    public IActionResult Import()
    {
        // ❌ Magic string key again
        var sourceTable = _configuration["Import:SourceTable"] ?? "LegacyOrders";

        try
        {
            // ❌ Entire import runs synchronously on the request thread
            var count = _importService.ImportOrders(sourceTable);
            return Ok(new { message = $"Imported {count} orders." });
        }
        catch (Exception ex)
        {
            // ❌ No ProblemDetails, no RFC 7807 shape — every team invents their own
            return BadRequest(new { error = ex.Message, stack = ex.StackTrace });
        }
    }
}
