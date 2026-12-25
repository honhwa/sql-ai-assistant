using System.Text;
using Microsoft.Data.SqlClient;

namespace SqlAgent.Mcp;

/// <summary>
/// The database's real schema as compact text: tables, columns, types, keys and foreign keys.
/// Handing this to the model up front is what stops it guessing names and joins.
/// </summary>
static class Schema
{
    const int MaxColumns = 700; // above this the overview lists table names only; the model then asks for the tables it needs

    public static async Task<string> SnapshotAsync(SqlConnection conn, string? tables, CancellationToken ct)
    {
        var text = new StringBuilder(await HeaderAsync(conn, ct)).AppendLine();
        var names = (tables ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (names.Length == 0)
        {
            await using var count = new SqlCommand(
                "SELECT COUNT(*) FROM sys.columns c JOIN sys.objects o ON o.object_id = c.object_id WHERE o.type IN ('U', 'V') AND o.is_ms_shipped = 0", conn);
            if ((int)(await count.ExecuteScalarAsync(ct))! > MaxColumns)
                return await TableListAsync(conn, text, ct);
        }

        await using var cmd = new SqlCommand($"""
            SELECT s.name, o.name, o.type,
                   (SELECT SUM(p.rows) FROM sys.partitions p WHERE p.object_id = o.object_id AND p.index_id IN (0, 1)),
                   c.name, TYPE_NAME(c.user_type_id), c.max_length, c.precision, c.scale, c.is_nullable, c.is_identity, c.is_computed,
                   CAST(CASE WHEN pk.column_id IS NULL THEN 0 ELSE 1 END AS bit), fk.target,
                   CASE WHEN c.collation_name <> CAST(DATABASEPROPERTYEX(DB_NAME(), 'Collation') AS nvarchar(128)) THEN c.collation_name END,
                   (SELECT CAST(e.value AS nvarchar(300)) FROM sys.extended_properties e
                    WHERE e.class = 1 AND e.major_id = c.object_id AND e.minor_id = c.column_id AND e.name = 'MS_Description')
            FROM sys.objects o
            JOIN sys.schemas s ON s.schema_id = o.schema_id
            JOIN sys.columns c ON c.object_id = o.object_id
            LEFT JOIN (SELECT ic.object_id, ic.column_id FROM sys.indexes i
                       JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
                       WHERE i.is_primary_key = 1) pk ON pk.object_id = c.object_id AND pk.column_id = c.column_id
            OUTER APPLY (SELECT TOP (1) OBJECT_SCHEMA_NAME(f.referenced_object_id) + '.' + OBJECT_NAME(f.referenced_object_id)
                                + '.' + COL_NAME(f.referenced_object_id, f.referenced_column_id) AS target
                         FROM sys.foreign_key_columns f
                         WHERE f.parent_object_id = c.object_id AND f.parent_column_id = c.column_id
                         ORDER BY f.constraint_object_id) fk
            WHERE o.type IN ('U', 'V') AND o.is_ms_shipped = 0
              {(names.Length > 0 ? "AND o.object_id IN (" + string.Join(", ", names.Select((_, i) => $"OBJECT_ID(@n{i})")) + ")" : "")}
            ORDER BY s.name, o.name, c.column_id
            """, conn) { CommandTimeout = 60 };
        for (var i = 0; i < names.Length; i++) cmd.Parameters.AddWithValue("@n" + i, names[i]);

        string? current = null;
        await using (var reader = await cmd.ExecuteReaderAsync(ct))
            while (await reader.ReadAsync(ct))
            {
                var table = reader.GetString(0) + "." + reader.GetString(1);
                if (table != current)
                {
                    current = table;
                    var isView = reader.GetString(2).Trim() == "V";
                    text.AppendLine().Append(isView ? "VIEW " : "TABLE ").Append(table);
                    if (!isView && !reader.IsDBNull(3)) text.Append($"  -- {reader.GetInt64(3)} rows");
                    text.AppendLine();
                }
                text.Append("  ").Append(reader.GetString(4)).Append(' ')
                    .Append(TypeName(reader.GetString(5), reader.GetInt16(6), reader.GetByte(7), reader.GetByte(8)))
                    .Append(reader.GetBoolean(9) ? " NULL" : " NOT NULL");
                if (reader.GetBoolean(12)) text.Append(" PK");
                if (reader.GetBoolean(10)) text.Append(" IDENTITY");
                if (reader.GetBoolean(11)) text.Append(" COMPUTED");
                if (!reader.IsDBNull(13)) text.Append(" -> ").Append(reader.GetString(13));
                if (!reader.IsDBNull(14)) text.Append(" COLLATE ").Append(reader.GetString(14));
                if (!reader.IsDBNull(15)) text.Append("  -- ").Append(string.Join(' ', reader.GetString(15).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)));
                text.AppendLine();
            }

        // a named procedure or function has no columns; its definition is what the model needs
        var routines = names.Length > 0 ? await RoutinesAsync(conn, names, ct) : "";
        text.Append(routines);

        if (current == null && routines.Length == 0)
            text.AppendLine().AppendLine(names.Length > 0
                ? "No table or view matches: " + string.Join(", ", names) + ". Call get_schema without `tables` to list what exists."
                : "This database has no user tables or views (or this login cannot see them).");
        return text.ToString();
    }

    const int MaxDefinitionChars = 8000;

    static async Task<string> RoutinesAsync(SqlConnection conn, string[] names, CancellationToken ct)
    {
        var text = new StringBuilder();
        await using var cmd = new SqlCommand($"""
            SELECT o.type, s.name, o.name, OBJECT_DEFINITION(o.object_id)
            FROM sys.objects o JOIN sys.schemas s ON s.schema_id = o.schema_id
            WHERE o.type IN ('P', 'FN', 'IF', 'TF') AND o.is_ms_shipped = 0
              AND o.object_id IN ({string.Join(", ", names.Select((_, i) => $"OBJECT_ID(@n{i})"))})
            ORDER BY s.name, o.name
            """, conn) { CommandTimeout = 60 };
        for (var i = 0; i < names.Length; i++) cmd.Parameters.AddWithValue("@n" + i, names[i]);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var kind = reader.GetString(0).Trim() switch { "P" => "PROCEDURE", "FN" => "SCALAR FUNCTION", "IF" => "INLINE TABLE FUNCTION", _ => "TABLE FUNCTION" };
            text.AppendLine().AppendLine($"{kind} {reader.GetString(1)}.{reader.GetString(2)}");
            var definition = reader.IsDBNull(3) ? "-- definition not available (encrypted, or this login may not read it)" : reader.GetString(3).Trim();
            text.AppendLine(definition.Length <= MaxDefinitionChars ? definition : definition[..MaxDefinitionChars] + "\n-- definition truncated");
        }
        return text.ToString();
    }

    /// <summary>Tables, views, procedures and functions as tab-separated lines (T, V, P or F; schema; name): the list behind @ in the pane.</summary>
    public static async Task<string> ObjectListAsync(SqlConnection conn, CancellationToken ct)
    {
        var text = new StringBuilder();
        await using var cmd = new SqlCommand("""
            SELECT TOP (5000) o.type, s.name, o.name
            FROM sys.objects o JOIN sys.schemas s ON s.schema_id = o.schema_id
            WHERE o.is_ms_shipped = 0 AND o.type IN ('U', 'V', 'P', 'FN', 'IF', 'TF')
              AND o.name <> 'sysdiagrams' AND o.name NOT LIKE '[sf][pn][_]%diagram%'
            ORDER BY s.name, o.name
            """, conn) { CommandTimeout = 60 };
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var type = reader.GetString(0).Trim();
            text.Append(type switch { "U" => "T", "V" => "V", "P" => "P", _ => "F" }).Append('\t')
                .Append(reader.GetString(1)).Append('\t').Append(reader.GetString(2)).Append('\n');
        }
        return text.ToString();
    }

    static async Task<string> TableListAsync(SqlConnection conn, StringBuilder text, CancellationToken ct)
    {
        text.AppendLine().AppendLine("Large database: names only. Call get_schema with `tables` (comma-separated) to see columns and keys.").AppendLine();
        await using var cmd = new SqlCommand("""
            SELECT TOP (3000) s.name, o.name, o.type,
                   (SELECT SUM(p.rows) FROM sys.partitions p WHERE p.object_id = o.object_id AND p.index_id IN (0, 1))
            FROM sys.objects o JOIN sys.schemas s ON s.schema_id = o.schema_id
            WHERE o.type IN ('U', 'V') AND o.is_ms_shipped = 0
            ORDER BY s.name, o.name
            """, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var isView = reader.GetString(2).Trim() == "V";
            text.Append(isView ? "VIEW " : "TABLE ").Append(reader.GetString(0)).Append('.').Append(reader.GetString(1));
            if (!isView && !reader.IsDBNull(3)) text.Append($"  -- {reader.GetInt64(3)} rows");
            text.AppendLine();
        }
        return text.ToString();
    }

    // The engine version and collation decide which T-SQL is valid and how strings compare.
    static async Task<string> HeaderAsync(SqlConnection conn, CancellationToken ct)
    {
        await using var cmd = new SqlCommand("""
            SELECT CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(50)), CAST(SERVERPROPERTY('EngineEdition') AS int), DB_NAME(),
                   (SELECT compatibility_level FROM sys.databases WHERE database_id = DB_ID()),
                   CAST(DATABASEPROPERTYEX(DB_NAME(), 'Collation') AS nvarchar(128))
            """, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        await reader.ReadAsync(ct);
        var version = reader.GetString(0);
        var product = reader.GetInt32(1) switch
        {
            5 => "Azure SQL Database",
            8 => "Azure SQL Managed Instance",
            _ => "SQL Server " + (version.Split('.')[0] switch { "17" => "2025", "16" => "2022", "15" => "2019", "14" => "2017", "13" => "2016", "12" => "2014", "11" => "2012", var v => "v" + v }),
        };
        var collation = reader.IsDBNull(4) ? "" : reader.GetString(4);
        var sensitivity = collation.Contains("_CS") || collation.Contains("_BIN") ? "case-sensitive" : "case-insensitive";
        return $"-- {product} ({version}), compatibility level {(reader.IsDBNull(3) ? "?" : reader.GetByte(3))}, database {reader.GetString(2)}, collation {collation} ({sensitivity})";
    }

    static string TypeName(string type, short maxLength, byte precision, byte scale) => type switch
    {
        "nvarchar" or "nchar" => $"{type}({(maxLength == -1 ? "max" : (maxLength / 2).ToString())})",
        "varchar" or "char" or "varbinary" or "binary" => $"{type}({(maxLength == -1 ? "max" : maxLength.ToString())})",
        "decimal" or "numeric" => $"{type}({precision},{scale})",
        "datetime2" or "time" or "datetimeoffset" when scale != 7 => $"{type}({scale})",
        _ => type,
    };
}
