using System;
using System.Collections.Generic;
using System.Linq;

namespace SqlAgent.Ssms
{
    /// <summary>A table, view, procedure or function of the selected database, as listed by `SqlAgent.Mcp.exe --objects`.</summary>
    sealed class DbObject
    {
        public string Kind, Schema, Name; // Kind: Table, View, Procedure or Function

        public string Full => Schema + "." + Name;
        public string Quoted => "[" + Schema.Replace("]", "]]") + "].[" + Name.Replace("]", "]]") + "]";

        /// <summary>The text inserted into the chat: @dbo.Orders, or @[dbo].[Order Details] when a name needs brackets.</summary>
        public string Mention => "@" + (Plain(Schema) && Plain(Name) ? Full : "[" + Schema + "].[" + Name + "]");

        public int Order => Kind == "Table" ? 0 : Kind == "View" ? 1 : Kind == "Procedure" ? 2 : 3;

        public static DbObject FromLetter(string letter, string schema, string name) => new DbObject
        {
            Kind = letter == "T" ? "Table" : letter == "V" ? "View" : letter == "P" ? "Procedure" : "Function",
            Schema = schema,
            Name = name,
        };

        static bool Plain(string s) => s.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '$' || c == '#');
    }

    /// <summary>The logic behind typing @ in the chat. No UI types, so the unit tests cover it.</summary>
    static class Mentions
    {
        /// <summary>Is the caret inside an @word? Gives the position of the @ and the text typed after it.</summary>
        public static bool Find(string text, int caret, out int start, out string query)
        {
            start = -1;
            query = "";
            for (var i = Math.Min(caret, text.Length) - 1; i >= 0; i--)
            {
                var c = text[i];
                if (c == '@')
                {
                    // an @ inside a word (an e-mail address) or after other punctuation is not a mention
                    if (i > 0 && !char.IsWhiteSpace(text[i - 1]) && "(,".IndexOf(text[i - 1]) < 0) return false;
                    start = i;
                    query = text.Substring(i + 1, Math.Min(caret, text.Length) - i - 1);
                    return true;
                }
                if (!(char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == '[' || c == ']' || c == '$' || c == '#')) return false;
            }
            return false;
        }

        /// <summary>
        /// Objects that match what was typed, best first: a name that starts with it, then one that contains it, then a kind
        /// (typing "proc" lists procedures). With nothing typed: tables, views, procedures, functions.
        /// </summary>
        public static List<DbObject> Filter(IEnumerable<DbObject> objects, string query, int max, out int total)
        {
            var q = (query ?? "").Replace("[", "").Replace("]", "").Trim();
            IEnumerable<DbObject> found = objects;
            if (q.Length > 0)
                found = objects.Where(o => Rank(o, q) < 4).OrderBy(o => Rank(o, q));
            var ordered = (q.Length > 0 ? ((IOrderedEnumerable<DbObject>)found).ThenBy(o => o.Order) : found.OrderBy(o => o.Order))
                .ThenBy(o => o.Full, StringComparer.OrdinalIgnoreCase).ToList();
            total = ordered.Count;
            return ordered.Take(max).ToList();
        }

        static int Rank(DbObject o, string q) =>
            o.Name.StartsWith(q, StringComparison.OrdinalIgnoreCase) ? 0
            : o.Full.StartsWith(q, StringComparison.OrdinalIgnoreCase) ? 1
            : o.Full.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ? 2
            : o.Kind.StartsWith(q, StringComparison.OrdinalIgnoreCase) ? 3
            : 4;

        /// <summary>The objects a finished prompt refers to with @name (not @dbo.Order when the text says @dbo.OrderItems).</summary>
        public static List<DbObject> ReferencedIn(string prompt, IEnumerable<DbObject> objects)
        {
            var found = new List<DbObject>();
            foreach (var o in objects ?? Enumerable.Empty<DbObject>())
            {
                var mention = o.Mention;
                for (var i = prompt.IndexOf(mention, StringComparison.OrdinalIgnoreCase); i >= 0; i = prompt.IndexOf(mention, i + mention.Length, StringComparison.OrdinalIgnoreCase))
                    if (EndsMention(prompt, i + mention.Length)) { found.Add(o); break; }
                if (found.Count == 20) break; // enough context; more would only dilute it
            }
            return found;
        }

        static bool EndsMention(string text, int end)
        {
            if (end >= text.Length) return true;
            var c = text[end];
            if (char.IsLetterOrDigit(c) || c == '_' || c == '$' || c == '#' || c == '[') return false;
            // "@dbo.Orders." ends a sentence; "@dbo.Orders.Total" goes on
            return !(c == '.' && end + 1 < text.Length && (char.IsLetterOrDigit(text[end + 1]) || text[end + 1] == '_' || text[end + 1] == '['));
        }
    }
}
