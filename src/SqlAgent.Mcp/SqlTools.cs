using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Data.SqlClient;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace SqlAgent.Mcp;

[McpServerToolType]
public sealed class SqlTools
{
    const int MaxPlanChars = 60_000;
    const string DatabaseHelp = "Database to switch to; omit for the connection's default database.";
    static readonly JsonSerializerOptions Json = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    [McpServerTool(Name = "get_schema", ReadOnly = true)]
    [Description("The database's real schema as text: every table and view with its columns, types, nullability, PK, and foreign keys "
        + "(shown as -> schema.table.column), plus the SQL Server version and collation. Without `tables` it covers the whole database "
        + "(a very large database returns names only; then ask for the tables you need). Naming a stored procedure or function in `tables` returns its definition. "
        + "A table or column that is not in this output does not exist.")]
    public static Task<string> GetSchema(
        [Description("Comma-separated table or view names to describe, e.g. \"dbo.Orders, dbo.Customers\"; omit for all.")] string? tables = null,
        [Description(DatabaseHelp)] string? database = null,
        CancellationToken ct = default) =>
        Guard(async () =>
        {
            await using var conn = await Open(database, ct);
            return await Schema.SnapshotAsync(conn, tables, ct);
        });

    [McpServerTool(Name = "run_select_query", ReadOnly = true)]
    [Description("Run ONE read-only SELECT and get the rows back as JSON {columns, rows, truncated, warnings}. "
        + "Anything else (including SELECT INTO) is rejected; use run_write_query for changes. "
        + "`warnings` lists likely logic mistakes found in the SQL; fix them or be sure they are intended. "
        + "Keep results small with TOP, WHERE or aggregates; if truncated is true, narrow the query instead of raising row_limit.")]
    public static Task<string> RunSelectQuery(
        string sql,
        [Description(DatabaseHelp)] string? database = null,
        [Description("Maximum rows to return (default 200, max 1000).")] int row_limit = 200,
        CancellationToken ct = default) =>
        Guard(async () =>
        {
            if (SqlGate.ReadOnlyProblem(sql) is { } problem) throw new ArgumentException(problem);
            await using var conn = await Open(database, ct);
            return await Read(conn, null, sql, row_limit, ct);
        });

    [McpServerTool(Name = "check_query", ReadOnly = true)]
    [Description("Validate SQL against the live database WITHOUT executing it: syntax, table and column names, and types. "
        + "Returns the output columns (name, type) of the first result set and warnings about likely logic mistakes. "
        + "Use it for SQL you will not run yourself: writes you are proposing, or queries too heavy to execute.")]
    public static Task<string> CheckQuery(
        string sql,
        [Description(DatabaseHelp)] string? database = null,
        CancellationToken ct = default) =>
        Guard(async () =>
        {
            if (SqlGate.OutsideProblem(sql) is { } problem) throw new ArgumentException(problem);
            var batches = SqlGate.SplitBatches(sql);
            var warnings = SqlLint.Warnings(sql);
            await using var conn = await Open(database, ct);
            List<object>? columns = null;
            foreach (var batch in batches)
            {
                // Compiles the batch against the real objects and reports its result shape; nothing is executed.
                await using var cmd = new SqlCommand("sys.sp_describe_first_result_set", conn) { CommandType = System.Data.CommandType.StoredProcedure, CommandTimeout = 60 };
                cmd.Parameters.AddWithValue("@tsql", batch);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                var described = new List<object>();
                while (await reader.ReadAsync(ct))
                    described.Add(new { name = reader.IsDBNull(2) ? "" : reader.GetString(2), type = reader.GetString(5), nullable = reader.GetBoolean(3) });
                if (columns == null && described.Count > 0) columns = described;
            }
            return JsonSerializer.Serialize(new { valid = true, statements = SqlGate.Kinds(sql), columns, warnings = warnings.Count > 0 ? warnings : null }, Json);
        });

    [McpServerTool(Name = "test_query", ReadOnly = true)]
    [Description("Test a SELECT on sample data you define, for questions whose tables are NOT in this database (a schema given in the question or in a screenshot). "
        + "setup_sql creates and fills #temp tables (CREATE TABLE #Name, INSERT #Name ...) using the sample rows from the question; "
        + "sql is the single SELECT, written against those #temp tables. Compare the rows that come back with the expected output. "
        + "Nothing is kept: the #temp tables vanish afterwards and real tables cannot be changed here.")]
    public static Task<string> TestQuery(
        [Description("CREATE TABLE #... and INSERT #... statements only.")] string setup_sql,
        [Description("The SELECT to test, reading the #temp tables.")] string sql,
        CancellationToken ct = default) =>
        Guard(async () =>
        {
            if (SqlGate.ScratchSetupProblem(setup_sql) is { } setupProblem) throw new ArgumentException(setupProblem);
            if (SqlGate.ReadOnlyProblem(sql) is { } problem) throw new ArgumentException(problem);
            await using var conn = await Open(null, ct);
            // Rolled back when disposed. The gate above already allows only #temp tables; this is the second lock.
            await using var transaction = (SqlTransaction)await conn.BeginTransactionAsync(ct);
            foreach (var batch in SqlGate.SplitBatches(setup_sql))
            {
                await using var cmd = new SqlCommand(batch, conn, transaction) { CommandTimeout = 60 };
                await cmd.ExecuteNonQueryAsync(ct);
            }
            return await Read(conn, transaction, sql, 200, ct);
        });

    [McpServerTool(Name = "explain_query", ReadOnly = true)]
    [Description("Get the estimated execution plan (SHOWPLAN XML) for a query. The query itself is NOT executed.")]
    public static Task<string> ExplainQuery(
        string sql,
        [Description(DatabaseHelp)] string? database = null,
        CancellationToken ct = default) =>
        Guard(async () =>
        {
            if (SqlGate.OutsideProblem(sql) is { } problem) throw new ArgumentException(problem);
            await using var conn = await Open(database, ct);
            await Execute(conn, "SET SHOWPLAN_XML ON", ct); // must be alone in its batch; from here on nothing executes
            try
            {
                await using var cmd = new SqlCommand(sql, conn);
                await using var reader = await cmd.ExecuteReaderAsync(ct);
                var plans = new List<string>();
                do { while (await reader.ReadAsync(ct)) plans.Add(reader.GetString(0)); }
                while (await reader.NextResultAsync(ct));
                var xml = string.Join("\n", plans);
                return xml.Length <= MaxPlanChars ? xml : xml[..MaxPlanChars] + "\n<!-- plan truncated -->";
            }
            finally
            {
                await Execute(conn, "SET SHOWPLAN_XML OFF", CancellationToken.None);
            }
        });

    [McpServerTool(Name = "run_write_query", Destructive = true)]
    [Description("Run anything that is not a plain SELECT: INSERT, UPDATE, DELETE, MERGE, DDL, EXEC. GO separators are allowed. "
        + "The user sees the exact SQL in a dialog and must click Run; if they deny, nothing is executed. "
        + "The script runs in one transaction, so an error rolls everything back. Returns the affected row count for each batch.")]
    public static Task<string> RunWriteQuery(
        string sql,
        [Description(DatabaseHelp)] string? database = null,
        CancellationToken ct = default) =>
        Guard(async () =>
        {
            if (SqlGate.HiddenCharacterProblem(sql) is { } problem) throw new ArgumentException(problem);
            var batches = SqlGate.SplitBatches(sql);
            var builder = new SqlConnectionStringBuilder(ConnectionString);
            var target = string.IsNullOrWhiteSpace(database) ? builder.InitialCatalog : database;
            if (!await Approval.AskAsync(sql, builder.DataSource, target, SqlGate.Kinds(sql), SqlLint.Warnings(sql)))
                return "DENIED: the user rejected this SQL. Nothing was executed. Ask them what to change.";

            await using var conn = await Open(database, ct);
            // Scripts SQL Server cannot run in a transaction (CREATE DATABASE, BACKUP) or that manage their own run as they are.
            await using var transaction = SqlGate.CanWrapInTransaction(sql) ? (SqlTransaction)await conn.BeginTransactionAsync(ct) : null;
            var affected = new List<int>();
            try
            {
                foreach (var batch in batches)
                {
                    await using var cmd = new SqlCommand(batch, conn, transaction) { CommandTimeout = 300 };
                    affected.Add(await cmd.ExecuteNonQueryAsync(ct));
                }
                if (transaction != null) await transaction.CommitAsync(ct);
            }
            catch (SqlException e) when (transaction != null)
            {
                throw new InvalidOperationException("The script failed and was rolled back; nothing was changed. " + e.Message);
            }
            return JsonSerializer.Serialize(new { batches = affected.Count, rows_affected = affected });
        });

    /// <summary>`--schema`: prints the schema snapshot so the SSMS pane can hand it to Claude with the first question.</summary>
    public static Task<int> PrintSchemaAsync(string? tables = null) => PrintAsync(conn => Schema.SnapshotAsync(conn, tables, CancellationToken.None));

    /// <summary>`--objects`: the list of tables, views, procedures and functions behind the pane's @ references.</summary>
    public static Task<int> PrintObjectsAsync() => PrintAsync(conn => Schema.ObjectListAsync(conn, CancellationToken.None));

    static async Task<int> PrintAsync(Func<SqlConnection, Task<string>> read)
    {
        try
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            await using var conn = await Open(null, CancellationToken.None);
            Console.Write(await read(conn));
            return 0;
        }
        catch (Exception e) when (e is SqlException or InvalidOperationException)
        {
            Console.Error.WriteLine(e.Message);
            return 1;
        }
    }

    static string ConnectionString =>
        Environment.GetEnvironmentVariable("SQLAGENT_CONNECTION") is { Length: > 0 } cs
            ? cs
            : throw new InvalidOperationException("SQLAGENT_CONNECTION is not set, so there is no database to connect to.");

    static async Task<SqlConnection> Open(string? database, CancellationToken ct)
    {
        // The application name lets a DBA see which sessions belong to the assistant.
        var conn = new SqlConnection(new SqlConnectionStringBuilder(ConnectionString) { ApplicationName = "SQL AI Assistant" }.ConnectionString);
        await conn.OpenAsync(ct);
        if (!string.IsNullOrWhiteSpace(database)) conn.ChangeDatabase(database);
        return conn;
    }

    static async Task Execute(SqlConnection conn, string sql, CancellationToken ct)
    {
        await using var cmd = new SqlCommand(sql, conn);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    static async Task<string> Read(SqlConnection conn, SqlTransaction? transaction, string sql, int limit, CancellationToken ct)
    {
        limit = Math.Clamp(limit, 1, 1000);
        var warnings = SqlLint.Warnings(sql);
        await using var cmd = new SqlCommand(sql, conn, transaction) { CommandTimeout = 60 };
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var columns = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToArray();
        // An unnamed or repeated column is legal SQL but rarely what an "exact output" question wants.
        if (columns.Any(c => c.Length == 0)) warnings.Add("A result column has no name. Give every expression an alias with AS.");
        if (columns.Distinct(StringComparer.OrdinalIgnoreCase).Count() < columns.Length) warnings.Add("Two result columns share a name. Alias them apart.");

        var rows = new List<object?[]>();
        var truncated = false;
        while (await reader.ReadAsync(ct))
        {
            if (rows.Count == limit) { truncated = true; cmd.Cancel(); break; } // Cancel stops the server streaming the rest
            rows.Add(Enumerable.Range(0, reader.FieldCount).Select(i => Cell(reader, i)).ToArray());
        }
        return JsonSerializer.Serialize(new { columns, rows, truncated, warnings = warnings.Count > 0 ? warnings : null }, Json);
    }

    static object? Cell(SqlDataReader reader, int i)
    {
        if (reader.IsDBNull(i)) return null;
        try
        {
            return reader.GetValue(i) switch
            {
                byte[] b => "0x" + Convert.ToHexString(b, 0, Math.Min(b.Length, 64)) + (b.Length > 64 ? "..." : ""),
                // SSMS-style text, so a date column reads 2025-01-05 and not 2025-01-05T00:00:00
                DateTime d when reader.GetDataTypeName(i) == "date" => d.ToString("yyyy-MM-dd"),
                DateTime d => d.ToString(d.Ticks % TimeSpan.TicksPerSecond == 0 ? "yyyy-MM-dd HH:mm:ss" : "yyyy-MM-dd HH:mm:ss.FFFFFFF"),
                var v => v,
            };
        }
        catch (Exception)
        {
            return $"<{reader.GetDataTypeName(i)}>"; // shortcut: CLR types (geography, hierarchyid) are not decoded; CAST them to text in SQL
        }
    }

    // SQL and validation errors go back to Claude as tool errors it can read and fix.
    static async Task<string> Guard(Func<Task<string>> run)
    {
        try { return await run(); }
        catch (Exception e) when (e is SqlException or ArgumentException or InvalidOperationException)
        {
            throw new McpException(e.Message);
        }
    }
}
