using System.Globalization;
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SqlAgent.Mcp;

/// <summary>Decides what SQL may run where, using the real T-SQL parser instead of keyword matching.</summary>
static class SqlGate
{
    public static IList<TSqlBatch> Parse(string sql)
    {
        var script = (TSqlScript)new TSql170Parser(initialQuotedIdentifiers: true)
            .Parse(new StringReader(sql), out var errors);
        if (errors.Count > 0)
            throw new ArgumentException("SQL parse error: " + string.Join("; ", errors.Select(e => $"line {e.Line}: {e.Message}")));
        if (script.Batches.Count == 0)
            throw new ArgumentException("No SQL statement found.");
        return script.Batches;
    }

    /// <summary>Exactly one SELECT that cannot change anything.</summary>
    public static bool IsSingleReadOnlySelect(string sql) => ReadOnlyProblem(sql) == null;

    /// <summary>Null when the SQL is exactly one side-effect-free SELECT; otherwise the reason it is not.</summary>
    public static string? ReadOnlyProblem(string sql)
    {
        var statements = Parse(sql).SelectMany(b => b.Statements).ToList();
        if (statements.Count != 1 || statements[0] is not SelectStatement { Into: null } select)
            return "Only a single SELECT without INTO is allowed here. Use run_write_query for anything else.";
        return SideEffect(select);
    }

    /// <summary>
    /// Null when the script only builds sample data: it may create and change #temp tables and variables, nothing else.
    /// This is what lets test_query run without the approval dialog.
    /// </summary>
    public static string? ScratchSetupProblem(string sql)
    {
        foreach (var statement in Parse(sql).SelectMany(b => b.Statements))
        {
            var ok = statement switch
            {
                CreateTableStatement s => IsTemp(s.SchemaObjectName),
                CreateIndexStatement s => IsTemp(s.OnName),
                TruncateTableStatement s => IsTemp(s.TableName),
                InsertStatement s => IsTempTarget(s.InsertSpecification),
                UpdateStatement s => IsTempTarget(s.UpdateSpecification),
                DeleteStatement s => IsTempTarget(s.DeleteSpecification),
                DeclareVariableStatement or DeclareTableVariableStatement or SetVariableStatement => true,
                _ => false,
            };
            if (!ok)
                return $"Line {statement.StartLine}: setup_sql may only CREATE, INSERT, UPDATE or DELETE #temp tables (single #, not ##) and declare variables.";
            var disguise = new TempNameDisguiseFinder();
            statement.Accept(disguise);
            if (disguise.Found) return $"Line {statement.StartLine}: aliases and CTE names may not start with #, because they could disguise a real table as a #temp table.";
            if (SideEffect(statement) is { } problem) return problem;
        }
        return null;
    }

    /// <summary>GO-separated batches. GO is a client-side separator SqlCommand cannot execute.</summary>
    public static List<string> SplitBatches(string sql) =>
        Parse(sql).Select(b => sql.Substring(b.StartOffset, b.FragmentLength)).ToList();

    /// <summary>False for scripts SQL Server refuses to run inside a transaction, or that manage their own.</summary>
    public static bool CanWrapInTransaction(string sql) =>
        !Parse(sql).SelectMany(b => b.Statements).Any(s => s is TransactionStatement or CreateDatabaseStatement
            or AlterDatabaseStatement or DropDatabaseStatement or BackupStatement or RestoreStatement or KillStatement);

    /// <summary>Statement kinds in the script, e.g. "UPDATE, CREATE TABLE".</summary>
    public static string Kinds(string sql) => string.Join(", ", Parse(sql).SelectMany(b => b.Statements)
        .Select(s => System.Text.RegularExpressions.Regex.Replace(s.GetType().Name.Replace("Statement", ""), "(?<=[a-z])(?=[A-Z])", " ").ToUpperInvariant())
        .Distinct());

    static bool IsTemp(SchemaObjectName name) =>
        name.BaseIdentifier.Value.StartsWith('#') && !name.BaseIdentifier.Value.StartsWith("##");

    static bool IsTempTarget(DataModificationSpecification dml) =>
        dml.OutputIntoClause == null && // OUTPUT ... INTO could write to a real table
        (dml.Target is VariableTableReference || dml.Target is NamedTableReference named && IsTemp(named.SchemaObject));

    /// <summary>
    /// Null unless the SQL reaches for a file or another server. Compiling can already open the connection,
    /// so even the tools that never execute (check_query, explain_query) refuse it.
    /// </summary>
    public static string? OutsideProblem(string sql)
    {
        var finder = new SideEffectFinder();
        foreach (var batch in Parse(sql)) batch.Accept(finder);
        return finder.Outside;
    }

    /// <summary>Null unless the SQL holds characters the approval dialog cannot show: a NUL would cut its text short, a direction mark would reorder it.</summary>
    public static string? HiddenCharacterProblem(string sql)
    {
        foreach (var c in sql)
            if (c is not ('\r' or '\n' or '\t') && char.GetUnicodeCategory(c) is UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator)
                return $"The SQL contains the invisible character U+{(int)c:X4}, so the user could not review it. Remove it, or write it as NCHAR({(int)c}).";
        return null;
    }

    static string? SideEffect(TSqlFragment fragment)
    {
        var finder = new SideEffectFinder();
        fragment.Accept(finder);
        return finder.Found;
    }

    /// <summary>Things that look like reads but can change data, run remote commands or touch files.</summary>
    sealed class SideEffectFinder : TSqlFragmentVisitor
    {
        // shortcut: a list of the documented and well-known file functions; add new ones here. A low-privilege login cannot call most of them.
        static readonly HashSet<string> FileFunctions = new(StringComparer.OrdinalIgnoreCase)
        {
            "fn_xe_file_target_read_file", "fn_get_audit_file", "fn_get_audit_file_v2", "fn_trace_gettable", "fn_dump_dblog", "fn_dump_dblog_xtp",
            "dm_os_file_exists", "dm_os_enumerate_filesystem",
        };

        public string? Found, Outside;
        void Reaches(string problem) { Outside ??= problem; Found ??= problem; }
        void Function(string name) { if (FileFunctions.Contains(name)) Reaches(name + " reads files or network paths, so it is not allowed here."); }

        public override void Visit(OpenRowsetTableReference node) => Reaches("OPENROWSET is not allowed here.");
        public override void Visit(InternalOpenRowset node) => Reaches("OPENROWSET is not allowed here.");
        public override void Visit(OpenRowsetCosmos node) => Reaches("OPENROWSET is not allowed here.");
        public override void Visit(BulkOpenRowset node) => Reaches("OPENROWSET(BULK ...) is not allowed here.");
        public override void Visit(OpenQueryTableReference node) => Reaches("OPENQUERY can run remote commands, so it is not allowed here.");
        public override void Visit(AdHocTableReference node) => Reaches("OPENDATASOURCE is not allowed here.");
        public override void Visit(SchemaObjectFunctionTableReference node) => Function(node.SchemaObject.BaseIdentifier.Value);
        public override void Visit(GlobalFunctionTableReference node) => Function(node.Name.Value);
        public override void Visit(BuiltInFunctionTableReference node) => Function(node.Name.Value);
        public override void Visit(NextValueForExpression node) => Found ??= "NEXT VALUE FOR changes a sequence, so it is not allowed here.";
        public override void Visit(DataModificationTableReference node) => Found ??= "A nested INSERT/UPDATE/DELETE/MERGE is not allowed here.";
        public override void Visit(ExecuteInsertSource node) => Found ??= "INSERT ... EXEC is not allowed here.";
    }

    /// <summary>UPDATE [#t] ... FROM dbo.Real AS [#t] changes dbo.Real: T-SQL resolves an UPDATE or DELETE target to an alias or CTE first.</summary>
    sealed class TempNameDisguiseFinder : TSqlFragmentVisitor
    {
        public bool Found;
        public override void Visit(TableReferenceWithAlias node) => Found |= node.Alias?.Value.StartsWith('#') == true;
        public override void Visit(CommonTableExpression node) => Found |= node.ExpressionName.Value.StartsWith('#');
    }

    public static int SelfTest()
    {
        Check(IsSingleReadOnlySelect("SELECT * FROM sys.objects"), "plain SELECT is read-only");
        Check(IsSingleReadOnlySelect("WITH c AS (SELECT 1 AS x) SELECT x FROM c"), "CTE SELECT is read-only");
        Check(!IsSingleReadOnlySelect("SELECT * INTO dbo.Copy FROM sys.objects"), "SELECT INTO is a write");
        Check(!IsSingleReadOnlySelect("DELETE FROM dbo.T"), "DELETE is a write");
        Check(!IsSingleReadOnlySelect("WITH c AS (SELECT 1 AS x) DELETE FROM c"), "CTE DELETE is a write");
        Check(!IsSingleReadOnlySelect("SELECT 1; DROP TABLE dbo.T"), "a DROP smuggled after a SELECT is caught");
        Check(!IsSingleReadOnlySelect("EXEC sp_who"), "EXEC is not a read-only SELECT");
        Check(!IsSingleReadOnlySelect("SELEC 1"), "a typo parses as an implicit EXEC, which is still not a SELECT");
        Check(Throws(() => IsSingleReadOnlySelect("SELECT FROM WHERE")), "invalid SQL is rejected");
        Check(SplitBatches("CREATE TABLE dbo.T (i int)\nGO\nINSERT dbo.T VALUES (1)").Count == 2, "GO splits batches");

        Check(!IsSingleReadOnlySelect("SELECT * FROM OPENQUERY(srv, 'DELETE FROM t')"), "OPENQUERY can write remotely");
        Check(!IsSingleReadOnlySelect("SELECT * FROM OPENROWSET('SQLNCLI', 'x', 'DROP TABLE t')"), "OPENROWSET is blocked");
        Check(!IsSingleReadOnlySelect("SELECT * FROM OPENROWSET(BULK 'c:\\x.txt', SINGLE_CLOB) AS f"), "OPENROWSET BULK is blocked");
        Check(!IsSingleReadOnlySelect("SELECT NEXT VALUE FOR dbo.Seq"), "NEXT VALUE FOR changes a sequence");

        foreach (var call in new[] { @"sys.fn_xe_file_target_read_file('\\host\x', NULL, NULL, NULL)", @"fn_trace_gettable('\\host\x', 1)", @"::fn_trace_gettable('\\host\x', 1)",
                     @"master.sys.[FN_GET_AUDIT_FILE]('\\host\x', NULL, NULL)", @"sys.dm_os_file_exists('\\host\x')" })
            Check(!IsSingleReadOnlySelect("SELECT * FROM " + call), "a read-only SELECT cannot open a file or network path: " + call);
        Check(ScratchSetupProblem("CREATE TABLE #t (i int); INSERT #t SELECT file_exists FROM sys.dm_os_file_exists('x')") != null, "sample data cannot come from a file");
        Check(OutsideProblem(@"INSERT dbo.T SELECT * FROM OPENROWSET(BULK '\\host\x', SINGLE_CLOB) AS f") != null, "check and explain refuse network paths");
        Check(OutsideProblem("UPDATE dbo.T SET i = NEXT VALUE FOR dbo.Seq") == null, "check and explain still accept ordinary writes");
        Check(IsSingleReadOnlySelect("SELECT * FROM sys.dm_exec_sql_text(0x00) CROSS APPLY dbo.fn_mine(1)"), "other functions still work");
        Check(HiddenCharacterProblem("UPDATE dbo.T SET n = N'\0'; DROP TABLE dbo.T") != null, "a NUL cannot hide the rest of a script");
        Check(HiddenCharacterProblem("DELETE dbo.T -- \u202E x") != null, "a direction mark cannot reorder a script");
        Check(HiddenCharacterProblem("UPDATE dbo.T\r\n\tSET n = N'Zoë 日本 😀'") == null, "ordinary text, tabs and lines are fine");

        Check(ScratchSetupProblem("CREATE TABLE #t (i int); INSERT #t VALUES (1), (2); UPDATE #t SET i = 3 WHERE i = 2; DELETE #t WHERE i = 1") == null, "temp-table setup is allowed");
        Check(ScratchSetupProblem("DECLARE @d date = '2025-01-01'; CREATE TABLE #t (d date); INSERT #t SELECT OrderDate FROM dbo.Orders") == null, "setup may read real tables");
        Check(ScratchSetupProblem("CREATE TABLE dbo.T (i int)") != null, "setup cannot create a real table");
        Check(ScratchSetupProblem("CREATE TABLE ##t (i int)") != null, "setup cannot create a global temp table");
        Check(ScratchSetupProblem("INSERT dbo.T VALUES (1)") != null, "setup cannot insert into a real table");
        Check(ScratchSetupProblem("CREATE TABLE #t (i int); DROP TABLE dbo.T") != null, "setup cannot drop");
        Check(ScratchSetupProblem("CREATE TABLE #t (i int); INSERT #t OUTPUT inserted.i INTO dbo.T VALUES (1)") != null, "OUTPUT INTO a real table is caught");
        Check(ScratchSetupProblem("CREATE TABLE #t (i int); INSERT #t EXEC dbo.GetRows") != null, "INSERT EXEC is caught");
        Check(ScratchSetupProblem("CREATE TABLE #t (i int); INSERT #t SELECT d.i FROM (DELETE dbo.T OUTPUT deleted.i) d") != null, "nested DELETE is caught");
        Check(ScratchSetupProblem("CREATE TABLE #t (i int); EXEC sp_who") != null, "setup cannot EXEC");

        Check(ScratchSetupProblem("UPDATE [#t] SET i = 1 FROM dbo.T AS [#t]") != null, "a real table aliased as #t is caught");
        Check(ScratchSetupProblem("DELETE [#t] FROM dbo.T AS [#t]") != null, "DELETE through a # alias is caught");
        Check(ScratchSetupProblem("WITH [#t] AS (SELECT i FROM dbo.T) UPDATE [#t] SET i = 1") != null, "a CTE named like a temp table is caught");
        Check(ScratchSetupProblem("CREATE TABLE #t (i int); UPDATE x SET i = 1 FROM #t AS x") != null, "updating through an alias is refused");
        Check(ScratchSetupProblem("CREATE TABLE #t (i int); UPDATE #t SET i = s.i FROM #t JOIN dbo.T AS s ON s.i = #t.i") == null, "a temp table may be updated from a real one");

        Check(CanWrapInTransaction("UPDATE dbo.T SET i = 1\nGO\nDELETE dbo.T"), "plain DML is wrapped in a transaction");
        Check(!CanWrapInTransaction("CREATE DATABASE X"), "CREATE DATABASE cannot run in a transaction");
        Check(!CanWrapInTransaction("BEGIN TRAN; UPDATE dbo.T SET i = 1; COMMIT"), "scripts with their own transaction are left alone");
        Check(Kinds("UPDATE dbo.T SET i = 1; CREATE TABLE dbo.U (i int); UPDATE dbo.T SET i = 2") == "UPDATE, CREATE TABLE", "statement kinds are summarised");

        SqlLint.SelfTest();
        Console.WriteLine("self-test passed");
        return 0;
    }

    internal static void Check(bool ok, string what)
    {
        if (!ok) throw new Exception("self-test failed: " + what);
    }

    static bool Throws(Action a)
    {
        try { a(); return false; } catch (ArgumentException) { return true; }
    }
}
