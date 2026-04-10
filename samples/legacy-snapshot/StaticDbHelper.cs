using System.Data;
using Microsoft.Data.SqlClient;
// Alias to disambiguate from Microsoft.Extensions.Configuration.ConfigurationManager
using SysConfig = System.Configuration.ConfigurationManager;

namespace LegacySnapshot;

// ❌ BEFORE: static helper that knows how to open a connection.
// Any class can call this directly — no interface, no injection, no tests.
// The connection string lives in app.config / web.config and is read
// at call-time via ConfigurationManager. Swap environments = hope for the best.
public static class StaticDbHelper
{
    // Read the connection string from <connectionStrings> in app.config.
    // Returns a new, open SqlConnection on every call. Caller is responsible
    // for closing it — if they remember.
    public static SqlConnection OpenConnection()
    {
        var connectionString = SysConfig.ConnectionStrings["NorthwindLegacy"]?.ConnectionString
            ?? throw new InvalidOperationException(
                "Connection string 'NorthwindLegacy' not found in app.config. " +
                "Did you forget to deploy the config file?");

        var connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }

    // ❌ Convenience overload used in a hurry during an incident.
    // Hardcoded server name was "temporary" — that was two years ago.
    public static SqlConnection OpenLocalConnection()
    {
        var connection = new SqlConnection(
            "Server=.;Database=Northwind;Trusted_Connection=True;");
        connection.Open();
        return connection;
    }

    // ❌ Called from the controller to run any ad-hoc query.
    // Returns a DataTable so the caller can poke at columns by magic string.
    public static DataTable ExecuteQuery(string sql)
    {
        using var conn = OpenConnection();
        using var cmd = new SqlCommand(sql, conn);
        using var adapter = new SqlDataAdapter(cmd);

        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }
}
