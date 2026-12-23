using System;
using System.Collections.Generic;
using System.Text;

namespace SqlAgent.Ssms
{
    enum SqlTokenKind { Other, Keyword, Function, String, Comment, Number, Variable }

    struct SqlToken
    {
        public int Start, Length;
        public SqlTokenKind Kind;
    }

    /// <summary>A small T-SQL tokenizer: enough for syntax colours and for telling whether two queries are the same.</summary>
    static class SqlText
    {
        static readonly HashSet<string> Keywords = new HashSet<string>((
            "ADD ALL ALTER AND ANY APPLY AS ASC BEGIN BETWEEN BY CASE CHECK COLUMN COMMIT CONSTRAINT CREATE CROSS CURRENT CURSOR " +
            "DATABASE DECLARE DEFAULT DELETE DESC DISTINCT DROP ELSE END EXCEPT EXEC EXECUTE EXISTS FETCH FIRST FOLLOWING FOR FOREIGN " +
            "FROM FULL FUNCTION GO GROUP HAVING IDENTITY IF IN INDEX INNER INSERT INTERSECT INTO IS JOIN KEY LEFT LIKE MERGE NEXT NOT " +
            "NULL OFFSET ON ONLY OR ORDER OUTER OUTPUT OVER PARTITION PERCENT PIVOT PRECEDING PRIMARY PROCEDURE RANGE REFERENCES " +
            "RETURN RETURNS RIGHT ROLLBACK ROW ROWS SELECT SET TABLE THEN TIES TOP TRANSACTION TRIGGER TRUNCATE UNBOUNDED UNION UNIQUE " +
            "UNPIVOT UPDATE USE USING VALUES VIEW WHEN WHERE WHILE WITH WITHIN " +
            // data types, coloured like keywords as SSMS does
            "BIGINT BINARY BIT CHAR DATE DATETIME DATETIME2 DATETIMEOFFSET DECIMAL FLOAT INT MONEY NCHAR NUMERIC NVARCHAR REAL " +
            "SMALLDATETIME SMALLINT TIME TINYINT UNIQUEIDENTIFIER VARBINARY VARCHAR XML").Split(' '), StringComparer.OrdinalIgnoreCase);

        // After these words a name followed by "(" is a table or routine being named, not a function call.
        static readonly HashSet<string> NameIntroducers = new HashSet<string>(
            "TABLE INTO FROM JOIN UPDATE INSERT VIEW PROCEDURE FUNCTION REFERENCES EXEC EXECUTE INDEX ON".Split(' '), StringComparer.OrdinalIgnoreCase);

        /// <summary>Every token except whitespace, in order.</summary>
        public static List<SqlToken> Tokens(string sql)
        {
            var tokens = new List<SqlToken>();
            var previousWord = "";
            var i = 0;
            while (i < sql.Length)
            {
                var c = sql[i];
                var start = i;
                var kind = SqlTokenKind.Other;
                if (char.IsWhiteSpace(c)) { i++; continue; }

                if (c == '-' && Next(sql, i) == '-')
                {
                    while (i < sql.Length && sql[i] != '\n') i++;
                    kind = SqlTokenKind.Comment;
                }
                else if (c == '/' && Next(sql, i) == '*')
                {
                    var end = sql.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    i = end < 0 ? sql.Length : end + 2;
                    kind = SqlTokenKind.Comment;
                }
                else if (c == '\'' || (c == 'N' || c == 'n') && Next(sql, i) == '\'')
                {
                    i = Quoted(sql, c == '\'' ? i : i + 1, '\'');
                    kind = SqlTokenKind.String;
                }
                else if (c == '[') i = Quoted(sql, i, ']');
                else if (c == '"') i = Quoted(sql, i, '"');
                else if (char.IsDigit(c) || c == '.' && char.IsDigit(Next(sql, i)))
                {
                    while (i < sql.Length && (char.IsLetterOrDigit(sql[i]) || sql[i] == '.')) i++;
                    kind = SqlTokenKind.Number;
                }
                else if (char.IsLetter(c) || c == '_' || c == '@' || c == '#')
                {
                    while (i < sql.Length && (char.IsLetterOrDigit(sql[i]) || sql[i] == '_' || sql[i] == '@' || sql[i] == '#' || sql[i] == '$')) i++;
                    var word = sql.Substring(start, i - start);
                    var after = i;
                    while (after < sql.Length && sql[after] == ' ') after++;
                    kind = c == '@' ? SqlTokenKind.Variable
                        : Keywords.Contains(word) ? SqlTokenKind.Keyword
                        : after < sql.Length && sql[after] == '(' && c != '#' && (start == 0 || sql[start - 1] != '.') && !NameIntroducers.Contains(previousWord) ? SqlTokenKind.Function
                        : SqlTokenKind.Other;
                    previousWord = word;
                }
                else i++;

                tokens.Add(new SqlToken { Start = start, Length = i - start, Kind = kind });
            }
            return tokens;
        }

        /// <summary>
        /// The query reduced to its tokens: layout, letter case, comments and a trailing semicolon do not count; string contents do.
        /// Two queries with the same normal form are the same query, which is how the pane knows an answer was really run.
        /// </summary>
        public static string Normalize(string sql, bool dropTempPrefix = false)
        {
            var text = new StringBuilder();
            foreach (var token in Tokens(sql))
            {
                if (token.Kind == SqlTokenKind.Comment) continue;
                var value = sql.Substring(token.Start, token.Length);
                if (token.Kind != SqlTokenKind.String) value = value.ToUpperInvariant();
                if (dropTempPrefix && value.Length > 1 && value[0] == '#') value = value.Substring(1);
                text.Append(value).Append(' ');
            }
            var normal = text.ToString().TrimEnd();
            while (normal.EndsWith(";")) normal = normal.Substring(0, normal.Length - 1).TrimEnd();
            return normal;
        }

        static char Next(string s, int i) => i + 1 < s.Length ? s[i + 1] : '\0';

        // Index just past the closing quote; a doubled quote inside is an escaped quote.
        static int Quoted(string s, int open, char close)
        {
            var i = open + 1;
            while (i < s.Length)
            {
                if (s[i] == close)
                {
                    if (Next(s, i) == close) { i += 2; continue; }
                    return i + 1;
                }
                i++;
            }
            return s.Length;
        }
    }
}
