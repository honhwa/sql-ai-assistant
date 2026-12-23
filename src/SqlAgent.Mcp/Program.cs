using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SqlAgent.Mcp;

if (args.Contains("--self-test")) return SqlGate.SelfTest();
if (args.Contains("--objects")) return await SqlTools.PrintObjectsAsync();
if (args.Contains("--schema"))
{
    var at = Array.IndexOf(args, "--schema");
    return await SqlTools.PrintSchemaAsync(at + 1 < args.Length ? args[at + 1] : null); // optional: comma-separated names to describe
}

var builder = Host.CreateApplicationBuilder(args);
// stdout is the MCP channel, so every log line must go to stderr
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.Services.AddMcpServer(options => options.ServerInstructions =
        // what the SSMS pane's prompt says at length, for people who use these tools from a terminal
        "Tools for one SQL Server database. Call get_schema before writing SQL and use only the tables and columns it lists. " +
        "Verify a query with run_select_query (or test_query for tables that exist only in the question, check_query for writes) " +
        "and act on any warnings returned before you present it. Writes go through run_write_query, which asks the user to approve.")
    .WithStdioServerTransport().WithTools<SqlTools>();
await builder.Build().RunAsync();
return 0;
