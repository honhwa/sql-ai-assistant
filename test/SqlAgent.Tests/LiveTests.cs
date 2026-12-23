using System.Text.Json;
using Microsoft.Data.SqlClient;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace SqlAgent.Tests;

/// <summary>
/// Drives the built MCP server over stdio, as Claude does, against EvalShop on the test server. No model and no Claude usage.
/// run_write_query is only listed, never called: it opens the approval dialog and waits for a person.
/// </summary>
static class LiveTests
{
    static int _failed;

    public static async Task<int> RunAsync(string[] args)
    {
        var at = Array.IndexOf(args, "--server");
        var serverDir = at >= 0 && at + 1 < args.Length ? args[at + 1]
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SqlClaudeAgent");
        var root = Eval.FindRoot();
        var testServer = Eval.TestServer(root);
        await Eval.SeedAsync(testServer, root);
        var connection = testServer + "Database=EvalShop;";

        await using var client = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
        {
            Name = "sql",
            Command = Path.GetFullPath(Path.Combine(serverDir, "SqlAgent.Mcp.exe")),
            EnvironmentVariables = new Dictionary<string, string> { ["SQLAGENT_CONNECTION"] = connection },
        }));

        async Task<(bool Error, string Text)> Call(string tool, params (string Name, object Value)[] arguments)
        {
            var result = await client.CallToolAsync(tool, arguments.ToDictionary(a => a.Name, a => a.Value));
            return (result.IsError == true, string.Concat(result.Content.OfType<TextContentBlock>().Select(b => b.Text)));
        }

        var tools = (await client.ListToolsAsync()).Select(t => t.Name).Order().ToArray();
        Check(tools.SequenceEqual(new[] { "check_query", "explain_query", "get_schema", "run_select_query", "run_write_query", "test_query" }), "the server offers its six tools");

        var before = await PricesAsync(connection);

        var schema = await Call("get_schema");
        Check(!schema.Error && schema.Text.Contains("OrderItems") && schema.Text.Contains("-> dbo.Customers.CustomerId"), "get_schema shows tables and foreign keys");

        var select = await Call("run_select_query", ("sql", "SELECT COUNT(*) AS n FROM dbo.Products"));
        Check(!select.Error && JsonDocument.Parse(select.Text).RootElement.GetProperty("rows")[0][0].GetInt32() == before.Count, "run_select_query returns real rows");
        var limited = await Call("run_select_query", ("sql", "SELECT ProductId FROM dbo.Products"), ("row_limit", 2));
        Check(!limited.Error && JsonDocument.Parse(limited.Text).RootElement.GetProperty("truncated").GetBoolean(), "the row limit is applied and reported");
        Check((await Call("run_select_query", ("sql", "UPDATE dbo.Products SET UnitPrice = 0"))).Error, "run_select_query refuses an UPDATE");
        Check((await Call("run_select_query", ("sql", "SELECT Nope FROM dbo.Products"))) is { Error: true } bad && bad.Text.Contains("Nope"), "a wrong column comes back as a readable error");

        var check = await Call("check_query", ("sql", "UPDATE dbo.Products SET UnitPrice = 0"));
        Check(!check.Error && check.Text.Contains("without WHERE"), "check_query compiles a write and warns about the missing WHERE");

        var plan = await Call("explain_query", ("sql", "UPDATE dbo.Products SET UnitPrice = 0"));
        Check(!plan.Error && plan.Text.Contains("ShowPlanXML"), "explain_query returns a plan");

        var test = await Call("test_query", ("setup_sql", "CREATE TABLE #p (i int); INSERT #p VALUES (1), (2)"), ("sql", "SELECT SUM(i) AS total FROM #p"));
        Check(!test.Error && JsonDocument.Parse(test.Text).RootElement.GetProperty("rows")[0][0].GetInt32() == 3, "test_query runs on sample data");
        Check((await Call("test_query", ("setup_sql", "UPDATE [#p] SET UnitPrice = 0 FROM dbo.Products AS [#p]"), ("sql", "SELECT 1 AS x"))).Error, "test_query refuses a real table aliased as #p");

        Check((await PricesAsync(connection)).SequenceEqual(before), "no price changed during any of this");

        Console.WriteLine(_failed == 0 ? "live tests passed" : $"{_failed} live test(s) FAILED");
        return _failed == 0 ? 0 : 1;
    }

    static async Task<List<decimal>> PricesAsync(string connection)
    {
        await using var conn = new SqlConnection(connection);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand("SELECT UnitPrice FROM dbo.Products ORDER BY ProductId", conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        var prices = new List<decimal>();
        while (await reader.ReadAsync()) prices.Add(reader.GetDecimal(0));
        return prices;
    }

    static void Check(bool ok, string what)
    {
        if (!ok) _failed++;
        Console.WriteLine((ok ? "PASS  " : "FAIL  ") + what);
    }
}
