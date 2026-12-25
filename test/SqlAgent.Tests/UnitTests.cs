using SqlAgent.Ssms;

namespace SqlAgent.Tests;

/// <summary>Checks for the pane's pure code: Markdown parsing, SQL tokens, and the claude command line.</summary>
static class UnitTests
{
    static int _failed;

    public static int Run()
    {
        // --- Markdown blocks
        var blocks = Markdown.Parse("# Title\n\nSome **bold** and `code`.\n\n```sql\nSELECT 1;\n```\n\n- one\n- two\n  more\n1. first\n\n| a | b |\n|---|---:|\n| 1 | `x|y` |\n\n> note\n\n---");
        Check(blocks.Select(b => b.Kind).SequenceEqual(new[] { MdKind.Heading, MdKind.Paragraph, MdKind.Code, MdKind.ListItem, MdKind.ListItem, MdKind.ListItem, MdKind.Table, MdKind.Quote, MdKind.Rule }), "block kinds");
        Check(blocks[2].Language == "sql" && blocks[2].Code == "SELECT 1;", "code fence keeps its text and language");
        Check(blocks[4].Spans.Count == 3 && blocks[4].Spans[2].Text == "more", "indented line continues the list item");
        Check(blocks[5].Marker == "1." && blocks[3].Marker == "•", "list markers");
        Check(blocks[6].Rows.Count == 2 && blocks[6].Rows[1][1][0].Text == "x|y" && blocks[6].Rows[1][1][0].Code, "a pipe inside inline code does not split the cell");
        Check(Markdown.Parse("```\nno close").Single().Code == "no close", "an unclosed fence still becomes code");
        Check(Markdown.Parse("line one\nline two").Single().Spans[0].Text == "line one\nline two", "line breaks inside a paragraph are kept");
        Check(Markdown.Parse("a | b\nnot a table").Single().Kind == MdKind.Paragraph, "a pipe alone does not make a table");

        // --- Inline formatting
        var spans = Markdown.Inline("Use **COUNT(*)** not *this*, see `a_b` and order_id; SELECT * FROM t");
        Check(spans.Any(s => s.Bold && s.Text == "COUNT(*)"), "bold keeps a star inside it");
        Check(spans.Any(s => s.Italic && s.Text == "this"), "italic");
        Check(spans.Any(s => s.Code && s.Text == "a_b"), "inline code");
        Check(spans.Last().Text.Contains("order_id; SELECT * FROM t") && !spans.Last().Italic, "a lone star or an underscore in a word stays literal");
        Check(Markdown.Inline("[docs](https://example.com/x) end")[0].Link == "https://example.com/x", "link");
        Check(Markdown.Inline("2 * 3 * 4").Count == 1, "spaced stars are not emphasis");

        // --- The answer's SQL
        Check(Markdown.LastSql("first\n```sql\nSELECT 1\n```\nthen\n```sql\nSELECT 2\n```") == "SELECT 2", "the last sql block is the answer");
        Check(Markdown.LastSql("```\nSELECT 3\n```") == "SELECT 3", "an unlabelled block counts");
        Check(Markdown.LastSql("no code here") == null, "no block, no SQL");

        // --- SQL tokens
        var sql = "SELECT c.Name, COUNT(*) AS n -- note\nFROM dbo.[Order Details] c WHERE c.City = N'O''Brien' AND x > 1.5 /* multi\nline */ AND @p = 1";
        var tokens = SqlText.Tokens(sql).Select(t => (Text: sql.Substring(t.Start, t.Length), t.Kind)).ToList();
        Check(tokens.Contains(("SELECT", SqlTokenKind.Keyword)) && tokens.Contains(("FROM", SqlTokenKind.Keyword)), "keywords");
        Check(tokens.Contains(("COUNT", SqlTokenKind.Function)), "function call");
        Check(tokens.Contains(("N'O''Brien'", SqlTokenKind.String)), "string with an escaped quote");
        Check(tokens.Contains(("-- note", SqlTokenKind.Comment)) && tokens.Any(t => t.Kind == SqlTokenKind.Comment && t.Text.StartsWith("/*")), "comments");
        Check(tokens.Contains(("1.5", SqlTokenKind.Number)) && tokens.Contains(("@p", SqlTokenKind.Variable)), "number and variable");
        Check(tokens.Contains(("[Order Details]", SqlTokenKind.Other)), "bracketed name is one token");
        Check(!tokens.Contains(("Name", SqlTokenKind.Keyword)), "a column called Name is not a keyword");
        var ddl = "CREATE TABLE #Emp (id int, name varchar(50)); INSERT INTO Dept (id) VALUES (1); SELECT MAX(id) FROM #Emp";
        var ddlTokens = SqlText.Tokens(ddl).Select(t => (Text: ddl.Substring(t.Start, t.Length), t.Kind)).ToList();
        Check(ddlTokens.Contains(("#Emp", SqlTokenKind.Other)) && ddlTokens.Contains(("Dept", SqlTokenKind.Other)), "a table name before a column list is not a function");
        Check(ddlTokens.Contains(("varchar", SqlTokenKind.Keyword)) && ddlTokens.Contains(("MAX", SqlTokenKind.Function)), "types are keywords, MAX is a function");

        // --- Same-query test behind the "Verified" label
        Check(SqlText.Normalize("select a,\n   b  from t;") == SqlText.Normalize("SELECT a, b\nFROM t -- final"), "layout, case, comments and ; do not matter");
        Check(SqlText.Normalize("SELECT 'a b'") != SqlText.Normalize("SELECT 'ab'"), "string contents matter");
        Check(SqlText.Normalize("SELECT 'A'") != SqlText.Normalize("SELECT 'a'"), "string case matters");
        Check(SqlText.Normalize("SELECT a FROM t WHERE b = 1") != SqlText.Normalize("SELECT a FROM t WHERE b = 2"), "a changed literal is a different query");
        Check(SqlText.Normalize("SELECT x FROM #Emp e", true) == SqlText.Normalize("SELECT x FROM Emp e"), "#temp names match the real names");

        // --- @ references
        int at; string typed;
        Check(Mentions.Find("show @ord", 9, out at, out typed) && at == 5 && typed == "ord", "an @word is found at the caret");
        Check(Mentions.Find("@", 1, out at, out typed) && at == 0 && typed == "", "a lone @ opens the list");
        Check(Mentions.Find("a (@dbo.Ord", 11, out at, out typed) && typed == "dbo.Ord", "a schema-qualified query and an @ after a bracket");
        Check(!Mentions.Find("mail me@host", 12, out at, out typed), "an @ inside a word is not a mention");
        Check(!Mentions.Find("@ord and", 8, out at, out typed), "a space ends the mention");
        Check(Mentions.Find("@dbo.Orders and @c", 18, out at, out typed) && at == 16 && typed == "c", "only the @ before the caret counts");
        var objects = new[]
        {
            DbObject.FromLetter("F", "dbo", "fnOrderTotal"), DbObject.FromLetter("P", "dbo", "usp_OrderReport"), DbObject.FromLetter("V", "dbo", "vwOrders"),
            DbObject.FromLetter("T", "dbo", "Orders"), DbObject.FromLetter("T", "dbo", "OrderItems"), DbObject.FromLetter("T", "sales", "Customers"), DbObject.FromLetter("T", "dbo", "Order Details"),
        };
        int total;
        Check(Mentions.Filter(objects, "", 40, out total).Select(o => o.Kind).SequenceEqual(new[] { "Table", "Table", "Table", "Table", "View", "Procedure", "Function" }), "nothing typed: tables, views, procedures, functions");
        Check(Mentions.Filter(objects, "order", 40, out total).Select(o => o.Name).SequenceEqual(new[] { "Order Details", "OrderItems", "Orders", "vwOrders", "usp_OrderReport", "fnOrderTotal" }), "names that start with the text come first, then those that contain it, each in kind order");
        Check(Mentions.Filter(objects, "ORDERS", 40, out total).Select(o => o.Name).SequenceEqual(new[] { "Orders", "vwOrders" }), "case-insensitive, name match before contains match");
        Check(Mentions.Filter(objects, "[dbo].[Orders]", 40, out total).Single().Name == "Orders", "brackets in the typed text are ignored");
        Check(Mentions.Filter(objects, "proc", 40, out total).Single().Name == "usp_OrderReport", "typing a kind lists that kind");
        Check(Mentions.Filter(objects, "", 2, out total).Count == 2 && total == 7, "the list is capped and the total reported");
        Check(Mentions.Filter(objects, "sales.cust", 40, out total).Single().Name == "Customers", "schema.name prefix");
        Check(objects.Single(o => o.Name == "Order Details").Mention == "@[dbo].[Order Details]" && objects[3].Mention == "@dbo.Orders", "names with spaces are bracketed");
        var referenced = Mentions.ReferencedIn("join @dbo.Orders to @sales.Customers; also @dbo.OrderItems. and @[dbo].[Order Details]!", objects).Select(o => o.Name).ToList();
        Check(referenced.SequenceEqual(new[] { "Orders", "OrderItems", "Customers", "Order Details" }), "all four references are found");
        Check(Mentions.ReferencedIn("count @dbo.OrderItems", objects).Single().Name == "OrderItems", "@dbo.OrderItems is not also @dbo.Orders");
        Check(Mentions.ReferencedIn("sum @dbo.Orders.Total", objects).Count == 0, "a column reference is not an object reference");
        Check(Mentions.ReferencedIn("no mentions here", objects).Count == 0, "no @, no references");

        // --- Command line and message
        var commandLine = ClaudeRunner.Arguments(@"C:\t\mcp.json", @"C:\t\p.txt", "sonnet", "abc");
        Check(commandLine.Contains("--tools \"\"") && commandLine.Contains("--setting-sources \"\"") && commandLine.Contains("--strict-mcp-config"), "tools and user settings are switched off");
        Check(commandLine.Contains("--model sonnet") && commandLine.EndsWith("--resume abc"), "model and resume");
        Check(!ClaudeRunner.Arguments("m", "p", null, null).Contains("--model"), "no model flag by default");
        var message = Newtonsoft.Json.Linq.JObject.Parse(ClaudeRunner.UserMessage("hi \"there\"\n", new[] { new byte[] { 1, 2, 3 } }));
        Check((string)message["message"]["content"][0]["source"]["data"] == "AQID" && (string)message["message"]["content"][1]["text"] == "hi \"there\"\n", "user message carries image then text");
        Check(ClaudeRunner.SystemPrompt.Contains("<database_schema>"), "the prompt is embedded");

        // --- Local AI
        Check(LocalAi.VariantName("hf.co/Org/Model-GGUF:Q4_K_M") == "sql-assistant-hf.co-org-model-gguf-q4-k-m", "a variant name is safe on a command line");
        Check(LocalAi.VariantName("a b\" --evil") == "sql-assistant-a-b-evil", "quotes and spaces never reach the command line");
        var tags = Newtonsoft.Json.Linq.JObject.Parse("{\"models\":[{\"name\":\"qwen3:8b\"},{\"name\":\"sql-assistant-qwen3-8b:latest\"},{\"name\":\"big:cloud\"},{\"name\":\"big:120b-cloud\"},{\"name\":\"far\",\"remote_host\":\"https://ollama.com\"}]}");
        Check(LocalAi.Names(tags).SequenceEqual(new[] { "qwen3:8b" }), "our own variants and cloud models are not offered as local");
        Check(LocalAi.Progress(Newtonsoft.Json.Linq.JObject.Parse("{\"status\":\"pulling\",\"total\":5000000000,\"completed\":1250000000}")) == "Downloading: 25% of 5.0 GB", "download progress");
        var environment = new System.Collections.Specialized.StringDictionary { ["ANTHROPIC_API_KEY"] = "secret", ["CLAUDE_CODE_USE_BEDROCK"] = "1", ["CLAUDE_CODE_OAUTH_TOKEN"] = "secret", ["PATH"] = "x" };
        ClaudeRunner.UseLocalModel(environment, "m");
        Check(!environment.ContainsValue("secret") && !environment.ContainsKey("CLAUDE_CODE_USE_BEDROCK") && environment["ANTHROPIC_BASE_URL"] == LocalAi.Url && environment["PATH"] == "x", "local mode drops the account's keys and other providers");

        Check(ClaudeRunner.FullToolNames("use check_query, not mcp__sql__test_query") == "use mcp__sql__check_query, not mcp__sql__test_query", "local mode names tools in full, once");

        string Fenced(string text)
        {
            var e = new Newtonsoft.Json.Linq.JObject { ["message"] = new Newtonsoft.Json.Linq.JObject { ["content"] = new Newtonsoft.Json.Linq.JArray(new Newtonsoft.Json.Linq.JObject { ["type"] = "text", ["text"] = text }) } };
            ClaudeRunner.FenceBareSql(e);
            return (string)e["message"]["content"][0]["text"];
        }
        Check(Fenced("SELECT a\nFROM t;") == "```sql\nSELECT a\nFROM t;\n```", "a reply that is only SQL gets a code block");
        Check(Fenced("```sql\nSELECT a FROM t;\n```").StartsWith("```sql\nSELECT") && Fenced("Select the rows from the list.") == "Select the rows from the list.", "fenced SQL and prose stay as they are");

        // --- No tools, no answer: the two guards against invented results
        bool Connected(string servers) => ClaudeRunner.ToolsConnected(Newtonsoft.Json.Linq.JObject.Parse("{\"mcp_servers\":" + servers + "}"));
        Check(Connected("[{\"name\":\"sql\",\"status\":\"connected\"}]"), "a connected sql server lets the turn run");
        Check(!Connected("[{\"name\":\"sql\",\"status\":\"failed\"}]") && !Connected("[]") && !Connected("null"), "a failed or missing sql server stops the turn");
        bool Fabricated(string text) => ClaudeRunner.LooksFabricated(new Newtonsoft.Json.Linq.JObject { ["message"] = new Newtonsoft.Json.Linq.JObject { ["content"] = new Newtonsoft.Json.Linq.JArray(new Newtonsoft.Json.Linq.JObject { ["type"] = "text", ["text"] = text }) } });
        Check(Fabricated("<function_results>made up</function_results>") && !Fabricated("SELECT 1"), "typed-out tool results are recognised");

        // --- Scoring the public BIRD questions
        List<List<string>> Rows(params string[] rows) => rows.Select(r => r.Split('|').ToList()).ToList();
        Check(Eval.BirdCompare(Rows("a|1", "b|2"), Rows("b|2", "a|1", "a|1")) == null, "row order and repeated rows don't count");
        Check(Eval.BirdCompare(Rows("0.333333333333333"), Rows("0.333333")) == null && Eval.BirdCompare(Rows("0.3333"), Rows("0.3334")) != null, "only rounding in the sixth digit is forgiven");
        Check(Eval.BirdCompare(Rows("a|1"), Rows("1|a")) != null && Eval.BirdCompare(Rows("a"), Rows("a|1")) != null, "swapped or extra columns fail");
        Check(Eval.BirdCompare(Rows("a", "b"), Rows("a")) != null && Eval.BirdCompare(Rows("a"), Rows("a", "b")) != null && Eval.BirdCompare(Rows("a"), Rows("A")) != null && Eval.BirdCompare(Rows("a"), new()) != null, "missing, extra and different rows fail");
        Check(Eval.BirdValue(new DateTime(1998, 7, 5)) == Eval.BirdValue("1998-07-05") && Eval.BirdValue("2010-07-19 19:39:08.0") == Eval.BirdValue(new DateTime(2010, 7, 19, 19, 39, 8)) && Eval.BirdValue(5L) == Eval.BirdValue(5.0m), "the same date or number reads the same from both databases");

        Console.WriteLine(_failed == 0 ? "unit tests passed" : $"{_failed} unit test(s) FAILED");
        return _failed == 0 ? 0 : 1;
    }

    static void Check(bool ok, string what)
    {
        if (ok) return;
        _failed++;
        Console.WriteLine("FAILED: " + what);
    }
}
