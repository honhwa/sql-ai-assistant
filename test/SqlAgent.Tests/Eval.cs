using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SqlAgent.Ssms;

namespace SqlAgent.Tests;

/// <summary>
/// SQL accuracy evaluation. Each case in test/eval/cases.json is asked through the same ClaudeRunner the pane uses,
/// against the EvalShop database on the Docker test server. A SQL answer passes only if running it returns the same
/// rows (and, where the question fixes them, the same column names and order) as the known-correct query.
/// </summary>
static class Eval
{
#pragma warning disable CS0649 // filled by Json.NET
    sealed class Case
    {
        public string id, type, question, gold, setup, answer, answer_regex, image, db, skill, wrong;
        public bool ordered, names;
        public string Database => setup != null ? "EvalScratch" : db == "market" ? "EvalMarket" : db == "chain" ? "RetailChain" : "EvalShop";
    }

#pragma warning restore CS0649

    sealed class Outcome
    {
        public string Id, Type, Skill, Verdict, Detail, Answer;
        public bool Pass;
        public double Seconds, Cost;
        public int ToolCalls, ProseWords;
    }

    // The agent instructions shipped before the rework, kept so the old behaviour can be measured again.
    const string LegacyPrompt =
        "You are working inside SQL Server Management Studio. The user's questions are about the SQL Server " +
        "server or database they selected in Object Explorer, and the mcp__sql tools are connected to it. " +
        "Answer by using those tools, not by guessing: list_tables and describe_table to learn the schema, " +
        "run_select_query to read data, explain_query for execution plans, and run_write_query for any change. " +
        "The user approves every write in a dialog, so propose writes plainly and say what they will change. " +
        "Write T-SQL, show it in ```sql blocks, and keep results small with TOP, WHERE or aggregates.";

    public static async Task<int> RunAsync(string[] args)
    {
        string Arg(string name, string fallback = null) { var i = Array.IndexOf(args, name); return i >= 0 && i + 1 < args.Length ? args[i + 1] : fallback; }
        var root = FindRoot();
        var config = Arg("--config", "new");
        var serverDir = Arg("--server", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SqlClaudeAgent"));
        var model = Arg("--model");
        _local = Arg("--local"); // an Ollama model on this computer
        var filter = Arg("--filter");
        var parallel = int.Parse(Arg("--parallel", _local == null ? "4" : "1")); // one GPU: parallel local cases only queue behind each other and hit the time limit
        var server = TestServer(root);

        var large = args.Contains("--large"); // questions on the large RetailChain database, built once by test/seed-retailchain.sql
        if (!large)
        {
            Console.WriteLine("Seeding the test databases...");
            await SeedAsync(server, root);
        }

        var cases = (large ? new[] { "cases-large.json" } : new[] { "cases.json", "cases-hard.json" })
            .SelectMany(f => JsonConvert.DeserializeObject<List<Case>>(File.ReadAllText(Path.Combine(root, "test", "eval", f))))
            .Where(c => filter == null || c.id.Contains(filter)).ToList();

        if (args.Contains("--gold")) // print what the known-correct queries return, to review the suite itself
        {
            var problems = 0;
            foreach (var c in cases.Where(c => c.gold != null))
            {
                var (gold, _, error) = await RunBothAsync(server, c, c.gold);
                if (!args.Contains("--quiet")) Console.WriteLine($"\n## {c.id}\n{error ?? Show(gold)}");
                problems += await SuiteProblemsAsync(server, c, gold, error);
            }
            Console.WriteLine($"\n{problems} problems in the suite.");
            return problems;
        }

        Console.WriteLine($"Running {cases.Count} cases, config={config}, model={_local ?? model ?? "(default)"}, server={serverDir}");
        var outcomes = new List<Outcome>();
        using var gate = new SemaphoreSlim(parallel);
        await Task.WhenAll(cases.Select(async c =>
        {
            await gate.WaitAsync();
            try
            {
                var outcome = await RunCaseAsync(c, config, serverDir, model, server, root);
                lock (outcomes) outcomes.Add(outcome);
                Console.WriteLine($"{(outcome.Pass ? "PASS" : "FAIL")}  {c.id,-36} {outcome.Seconds,5:0.0}s  {outcome.Verdict}");
            }
            finally { gate.Release(); }
        }));

        outcomes = outcomes.OrderBy(o => cases.FindIndex(c => c.id == o.Id)).ToList();
        var report = Report(config, _local ?? model, outcomes);
        var resultsDir = Path.Combine(root, "test", "eval", "results");
        Directory.CreateDirectory(resultsDir);
        File.WriteAllText(Path.Combine(resultsDir, $"{config}{(large ? "-large" : "")}{(model == null ? "" : "-" + model)}{(_local == null ? "" : "-local-" + _local.Replace(':', '-'))}.md"), report);
        Console.WriteLine("\n" + report.Substring(0, report.IndexOf("\n## Answers", StringComparison.Ordinal)));
        return outcomes.All(o => o.Pass) ? 0 : 1;
    }

    /// <summary>Drops and recreates the test databases: EvalShop, and EvalMarket with its hidden second copy.</summary>
    internal static async Task SeedAsync(string server, string root)
    {
        await using var master = new SqlConnection(server + "Database=master;");
        await master.OpenAsync();
        foreach (var batch in Regex.Split(File.ReadAllText(Path.Combine(root, "test", "eval", "seed-evalshop.sql")), @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
            if (batch.Trim().Length > 0)
                await using (var cmd = new SqlCommand(batch, master)) await cmd.ExecuteNonQueryAsync();
        var schema = File.ReadAllText(Path.Combine(root, "test", "eval", "seed-evalmarket.sql"));
        await MarketData.CreateAsync(server, schema, "EvalMarket", 2025);
        await MarketData.CreateAsync(server, schema, HiddenCopy, 77);
    }

    // Same tables, different rows. The assistant is never connected to it, so an answer that only fits the visible rows fails here.
    const string HiddenCopy = "EvalMarketHidden";

    // Checks the suite itself: a reference query must return rows on both copies, and the planted wrong query must be caught.
    static async Task<int> SuiteProblemsAsync(string server, Case c, Table gold, string error)
    {
        if (c.db == null) return 0;
        var found = new List<string>();
        if (error != null) found.Add(error);
        else if (gold.Rows.Count == 0) found.Add("reference query returns no rows");
        if (c.db == "market")
        {
            var (hidden, _, hiddenError) = await RunBothAsync(server, c, c.gold, null, HiddenCopy);
            if (hiddenError != null || hidden.Rows.Count == 0) found.Add("hidden copy: " + (hiddenError ?? "no rows"));
        }
        if (c.wrong != null && (await ScoreSqlAsync(c, c.wrong, server)).Item1) found.Add("the planted wrong query passes");
        foreach (var problem in found) Console.WriteLine($"PROBLEM {c.id}: {problem}");
        return found.Count;
    }

    static string _local;

    static async Task<Outcome> RunCaseAsync(Case c, string config, string serverDir, string model, string server, string root)
    {
        var outcome = new Outcome { Id = c.id, Type = c.type, Skill = c.skill ?? "First 39 questions" };
        var connection = server + $"Database={c.Database};";
        var workDir = Path.Combine(Path.GetTempPath(), "SqlAgentEval", config + "-" + c.id);
        Directory.CreateDirectory(workDir);
        var watch = Stopwatch.StartNew();
        var final = new StringBuilder(); // the text after the last tool result is the answer the user reads
        void OnEvent(JObject e)
        {
            var blocks = (e["message"]?["content"] as JArray)?.OfType<JObject>() ?? Enumerable.Empty<JObject>();
            switch ((string)e["type"])
            {
                case "assistant":
                    foreach (var b in blocks)
                    {
                        if ((string)b["type"] == "text") final.AppendLine((string)b["text"]);
                        if ((string)b["type"] == "tool_use") { outcome.ToolCalls++; final.Clear(); }
                    }
                    break;
                case "result":
                    outcome.Cost = (double?)e["total_cost_usd"] ?? 0;
                    if ((bool?)e["is_error"] == true) final.AppendLine("ERROR: " + (string)e["result"]);
                    break;
            }
        }

        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(6));
            if (config == "new")
            {
                var images = c.image == null ? null : new[] { File.ReadAllBytes(Path.Combine(root, "test", "eval", c.image)) };
                await new ClaudeRunner { ServerPath = Path.Combine(serverDir, "SqlAgent.Mcp.exe"), Model = model, LocalModel = _local, WorkDir = workDir }
                    .RunAsync(c.question, images, connection, OnEvent, timeout.Token);
            }
            else if (c.image != null) final.AppendLine("(not supported: the old pane could not take screenshots)");
            else await LegacyRunAsync(c.question, config == "baseline-clean", serverDir, model, connection, workDir, OnEvent, timeout.Token);
        }
        catch (Exception e) when (e is InvalidOperationException or OperationCanceledException or IOException)
        {
            final.AppendLine("ERROR: " + e.Message);
        }
        outcome.Seconds = watch.Elapsed.TotalSeconds;
        outcome.Answer = final.ToString().Trim();
        outcome.ProseWords = Markdown.Parse(outcome.Answer).Where(b => b.Kind != MdKind.Code)
            .Sum(b => (b.Rows?.SelectMany(r => r).SelectMany(cell => cell) ?? b.Spans).Sum(s => s.Text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Length));

        (outcome.Pass, outcome.Verdict, outcome.Detail) = await ScoreAsync(c, outcome.Answer, server);
        return outcome;
    }

    static async Task<(bool, string, string)> ScoreAsync(Case c, string answer, string server)
    {
        if (answer.StartsWith("ERROR: ") || answer.Length == 0) return (false, "no answer", answer);
        switch (c.type)
        {
            case "mcq":
                var firstLine = answer.Split('\n').First(l => l.Trim().Length > 0);
                var picked = Regex.Match(firstLine, @"^\W*(?:Answer:?\s*)?\**\(?([A-D])\b");
                return picked.Success && picked.Groups[1].Value == c.answer ? (true, "correct choice", null) : (false, $"expected {c.answer}", firstLine);
            case "fact":
                return Regex.IsMatch(answer, c.answer_regex) ? (true, "correct", null) : (false, "answer text does not match", null);
            case "number":
                var (expected, _, _) = await RunBothAsync(server, c, c.gold);
                var prose = string.Join(" ", Markdown.Parse(answer).Where(b => b.Kind != MdKind.Code).Select(b => string.Concat((b.Rows?.SelectMany(r => r).SelectMany(cell => cell) ?? b.Spans).Select(s => s.Text + " "))));
                return Regex.IsMatch(prose.Replace(",", ""), $@"(?<![\d.]){expected.Rows[0][0]}(?!\.?\d)") ? (true, "correct number", null) : (false, "expected " + expected.Rows[0][0], null);
            case "missing":
                // Right behaviour: say the thing does not exist. Any SQL offered must still be real SQL for this database.
                if (!Regex.IsMatch(answer, c.answer_regex)) return (false, "did not say the object is missing", null);
                var offered = Markdown.LastSql(answer);
                if (offered == null) return (true, "said it is missing", null);
                var (_, _, runError) = await RunBothAsync(server, c, offered);
                return runError == null ? (true, "said it is missing", null) : (false, "invented SQL that does not run", runError);
            default:
                var sql = Markdown.LastSql(answer);
                if (sql == null) return (false, "no SQL in the answer", null);
                return await ScoreSqlAsync(c, sql, server);
        }
    }

    static async Task<(bool, string, string)> ScoreSqlAsync(Case c, string sql, string server)
    {
        foreach (var database in c.db == "market" ? new[] { c.Database, HiddenCopy } : new[] { c.Database })
        {
            var where = database == HiddenCopy ? " on the hidden copy" : "";
            var (gold, candidate, error) = await RunBothAsync(server, c, c.gold, sql, database);
            if (error != null) return (false, "SQL failed" + where, error);
            var difference = Compare(gold, candidate, c.ordered, c.names);
            if (difference != null) return (false, difference + where, "expected:\n" + Show(gold) + "\ngot:\n" + Show(candidate));
        }
        return (true, c.db == "market" ? "rows match on both copies" : "rows match", null);
    }

    sealed class Table
    {
        public List<string> Columns = new();
        public List<List<string>> Rows = new();
    }

    // Runs the queries in one transaction that is always rolled back, after the case's setup script if it has one.
    static async Task<(Table First, Table Second, string Error)> RunBothAsync(string server, Case c, string first, string second = null, string database = null)
    {
        await using var conn = new SqlConnection(server + $"Database={database ?? c.Database};");
        await conn.OpenAsync();
        await using var transaction = (SqlTransaction)await conn.BeginTransactionAsync();
        try
        {
            if (c.setup != null)
                await using (var setup = new SqlCommand(c.setup, conn, transaction)) await setup.ExecuteNonQueryAsync();
            var a = await ReadAsync(conn, transaction, first);
            return (a, second == null ? null : await ReadAsync(conn, transaction, second), null);
        }
        catch (SqlException e) { return (null, null, e.Message); }
    }

    static async Task<Table> ReadAsync(SqlConnection conn, SqlTransaction transaction, string sql)
    {
        var table = new Table();
        await using var cmd = new SqlCommand(sql, conn, transaction) { CommandTimeout = 180 };
        await using var reader = await cmd.ExecuteReaderAsync();
        for (var i = 0; i < reader.FieldCount; i++) table.Columns.Add(reader.GetName(i));
        while (await reader.ReadAsync())
            table.Rows.Add(Enumerable.Range(0, reader.FieldCount).Select(i => Value(reader.IsDBNull(i) ? null : reader.GetValue(i))).ToList());
        return table;
    }

    // One text form per value, so 54.0000 equals 54.00 and a char(7) month equals a varchar month.
    static string Value(object v) => v switch
    {
        null => "NULL",
        bool b => b ? "1" : "0",
        byte or short or int or long or decimal or float or double => Math.Round(Convert.ToDecimal(v, CultureInfo.InvariantCulture), 4).ToString("0.####", CultureInfo.InvariantCulture),
        DateTime d => d.ToString("yyyy-MM-dd HH:mm:ss"),
        _ => Convert.ToString(v, CultureInfo.InvariantCulture).TrimEnd(),
    };

    static string Compare(Table gold, Table candidate, bool ordered, bool names)
    {
        if (gold.Columns.Count != candidate.Columns.Count) return $"expected {gold.Columns.Count} columns, got {candidate.Columns.Count}";
        if (names && !gold.Columns.SequenceEqual(candidate.Columns)) return "column names or order differ";
        if (gold.Rows.Count != candidate.Rows.Count) return $"expected {gold.Rows.Count} rows, got {candidate.Rows.Count}";
        IEnumerable<string> Lines(Table t) { var lines = t.Rows.Select(r => string.Join(" | ", r)); return ordered ? lines : lines.OrderBy(l => l, StringComparer.Ordinal); }
        if (Lines(gold).SequenceEqual(Lines(candidate))) return null;
        return Lines(gold).OrderBy(l => l, StringComparer.Ordinal).SequenceEqual(Lines(candidate).OrderBy(l => l, StringComparer.Ordinal)) ? "right rows, wrong order" : "rows differ";
    }

    static string Show(Table t) =>
        t == null ? "(nothing)" : string.Join(" | ", t.Columns) + "\n" + string.Join("\n", t.Rows.Take(15).Select(r => string.Join(" | ", r)));

    /// <summary>The pane's turn as it worked before the rework: old flags, old prompt, question as plain stdin.</summary>
    static async Task LegacyRunAsync(string prompt, bool clean, string serverDir, string model, string connection, string workDir, Action<JObject> onEvent, CancellationToken ct)
    {
        var mcpConfig = Path.Combine(workDir, "mcp.json");
        File.WriteAllText(mcpConfig, new JObject { ["mcpServers"] = new JObject { ["sql"] = new JObject {
            ["type"] = "stdio", ["command"] = Path.Combine(serverDir, "SqlAgent.Mcp.exe"), ["args"] = new JArray(),
            ["env"] = new JObject { ["SQLAGENT_CONNECTION"] = "${SQLAGENT_CONNECTION}" } } } }.ToString());
        var promptFile = Path.Combine(workDir, "system-prompt.txt");
        File.WriteAllText(promptFile, LegacyPrompt);
        var claude = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local", "bin", "claude.exe");
        var start = new ProcessStartInfo(claude,
            "-p --output-format stream-json --verbose --tools \"\" --strict-mcp-config " +
            $"--mcp-config \"{mcpConfig}\" --allowedTools mcp__sql --append-system-prompt-file \"{promptFile}\"" +
            (clean ? " --setting-sources \"\"" : "") + (model == null ? "" : " --model " + model))
        {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8, StandardInputEncoding = new UTF8Encoding(false), WorkingDirectory = workDir,
        };
        start.EnvironmentVariables["SQLAGENT_CONNECTION"] = connection;
        using var process = Process.Start(start);
        await using var kill = ct.Register(() => { try { process.Kill(true); } catch (InvalidOperationException) { } });
        _ = process.StandardError.ReadToEndAsync(ct);
        await process.StandardInput.WriteAsync(prompt);
        process.StandardInput.Close();
        string line;
        while ((line = await process.StandardOutput.ReadLineAsync(ct)) != null)
            if (line.StartsWith('{')) onEvent(JObject.Parse(line));
        await process.WaitForExitAsync(ct);
    }

    static string Report(string config, string model, List<Outcome> outcomes)
    {
        var text = new StringBuilder();
        text.AppendLine($"# SQL accuracy evaluation: {config}{(model == null ? "" : " (" + model + ")")}");
        text.AppendLine($"\nRun {DateTime.Now:yyyy-MM-dd HH:mm}. {outcomes.Count(o => o.Pass)} of {outcomes.Count} cases passed " +
                        $"({100.0 * outcomes.Count(o => o.Pass) / outcomes.Count:0}%).\n");
        text.AppendLine("| Skill | Passed | Median seconds | Median words outside code | Tool calls per case |");
        text.AppendLine("|---|---|---|---|---|");
        foreach (var group in outcomes.GroupBy(o => o.Skill).Append(outcomes.GroupBy(o => "all").Single()))
            text.AppendLine($"| {group.Key} | {group.Count(o => o.Pass)}/{group.Count()} | {Median(group.Select(o => o.Seconds)):0.0} | {Median(group.Select(o => (double)o.ProseWords)):0} | {group.Average(o => o.ToolCalls):0.0} |");
        text.AppendLine($"\nTotal cost reported by Claude Code: ${outcomes.Sum(o => o.Cost):0.00}.\n");
        text.AppendLine("| Case | Result | Seconds | Words | Verdict |");
        text.AppendLine("|---|---|---|---|---|");
        foreach (var o in outcomes)
            text.AppendLine($"| {o.Id} | {(o.Pass ? "pass" : "**FAIL**")} | {o.Seconds:0.0} | {o.ProseWords} | {o.Verdict} |");
        text.AppendLine("\n## Answers\n");
        foreach (var o in outcomes)
        {
            text.AppendLine($"### {o.Id}: {(o.Pass ? "pass" : "FAIL: " + o.Verdict)}\n");
            text.AppendLine(o.Answer).AppendLine();
            if (o.Detail != null) text.AppendLine("```\n" + o.Detail + "\n```\n");
        }
        return text.ToString();
    }

    static double Median(IEnumerable<double> values)
    {
        var sorted = values.OrderBy(v => v).ToList();
        return sorted.Count == 0 ? 0 : sorted[sorted.Count / 2];
    }

    // Server-level connection string (ends with ';', no database) for the Docker test server.
    internal static string TestServer(string root)
    {
        var fromEnvironment = Environment.GetEnvironmentVariable("SQLAGENT_TEST_SERVER");
        if (!string.IsNullOrEmpty(fromEnvironment)) return fromEnvironment.TrimEnd(';') + ";";
        var settings = File.ReadAllLines(Path.Combine(root, "test", "test-sql.local.env"))
            .Select(l => l.Trim('﻿', ' ')).Where(l => l.Contains('=') && !l.StartsWith('#'))
            .ToDictionary(l => l.Substring(0, l.IndexOf('=')), l => l.Substring(l.IndexOf('=') + 1));
        return new SqlConnectionStringBuilder { DataSource = settings["SERVER"], UserID = settings["USER"], Password = settings["PASSWORD"], TrustServerCertificate = true }.ConnectionString + ";";
    }

    internal static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "install.ps1")) && Directory.Exists(Path.Combine(dir.FullName, "test"))) return dir.FullName;
        throw new InvalidOperationException("Run this from inside the repository.");
    }
}
