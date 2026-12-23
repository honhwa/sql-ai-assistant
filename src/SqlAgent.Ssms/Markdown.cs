using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace SqlAgent.Ssms
{
    enum MdKind { Paragraph, Heading, Code, ListItem, Table, Rule, Quote }

    sealed class MdSpan
    {
        public string Text;
        public bool Bold, Italic, Code;
        public string Link;
    }

    sealed class MdBlock
    {
        public MdKind Kind;
        public List<MdSpan> Spans = new List<MdSpan>();   // paragraph, heading, list item, quote
        public int Level;                                 // heading level, or list indent (0 = top)
        public string Marker;                             // list item: "•" or "1."
        public string Language, Code;                     // code block
        public List<List<List<MdSpan>>> Rows;             // table: first row is the header
    }

    /// <summary>
    /// The subset of Markdown that chat answers use: headings, paragraphs, lists, tables, code fences, quotes,
    /// bold, italic, inline code and links. Parsing only; ChatWindow draws the blocks.
    /// </summary>
    static class Markdown
    {
        static readonly Regex Fence = new Regex(@"^ {0,3}(`{3,}|~{3,})\s*([\w+#-]*)\s*$");
        static readonly Regex Heading = new Regex(@"^ {0,3}(#{1,6})\s+(.*?)\s*#*\s*$");
        static readonly Regex ListItem = new Regex(@"^(\s*)([-*+]|\d{1,3}[.)])\s+(.*)$");
        static readonly Regex Rule = new Regex(@"^ {0,3}([-*_])(\s*\1){2,}\s*$");
        static readonly Regex TableDivider = new Regex(@"^\s*\|?\s*:?-+:?\s*(\|\s*:?-+:?\s*)*\|?\s*$");

        public static List<MdBlock> Parse(string markdown)
        {
            var blocks = new List<MdBlock>();
            var lines = (markdown ?? "").Replace("\r\n", "\n").Split('\n');
            var paragraph = new List<string>();
            Action flush = () =>
            {
                if (paragraph.Count == 0) return;
                blocks.Add(new MdBlock { Kind = MdKind.Paragraph, Spans = Inline(string.Join("\n", paragraph)) });
                paragraph.Clear();
            };

            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                Match m;
                if ((m = Fence.Match(line)).Success)
                {
                    flush();
                    var close = m.Groups[1].Value;
                    var code = new List<string>();
                    for (i++; i < lines.Length && !lines[i].TrimStart().StartsWith(close); i++) code.Add(lines[i]);
                    blocks.Add(new MdBlock { Kind = MdKind.Code, Language = m.Groups[2].Value.ToLowerInvariant(), Code = string.Join("\n", code).TrimEnd() });
                }
                else if (line.Trim().Length == 0) flush();
                else if ((m = Heading.Match(line)).Success)
                {
                    flush();
                    blocks.Add(new MdBlock { Kind = MdKind.Heading, Level = m.Groups[1].Length, Spans = Inline(m.Groups[2].Value) });
                }
                else if (Rule.IsMatch(line)) { flush(); blocks.Add(new MdBlock { Kind = MdKind.Rule }); }
                else if (line.Contains("|") && i + 1 < lines.Length && TableDivider.IsMatch(lines[i + 1]) && lines[i + 1].Contains("-"))
                {
                    flush();
                    var rows = new List<List<List<MdSpan>>> { Cells(line) };
                    for (i += 2; i < lines.Length && lines[i].Contains("|") && lines[i].Trim().Length > 0; i++) rows.Add(Cells(lines[i]));
                    i--;
                    blocks.Add(new MdBlock { Kind = MdKind.Table, Rows = rows });
                }
                else if ((m = ListItem.Match(line)).Success)
                {
                    flush();
                    var marker = m.Groups[2].Value;
                    blocks.Add(new MdBlock
                    {
                        Kind = MdKind.ListItem,
                        Level = Math.Min(m.Groups[1].Value.Replace("\t", "  ").Length / 2, 3),
                        Marker = char.IsDigit(marker[0]) ? marker.TrimEnd(')', '.') + "." : "•",
                        Spans = Inline(m.Groups[3].Value),
                    });
                }
                else if (line.TrimStart().StartsWith(">"))
                {
                    flush();
                    blocks.Add(new MdBlock { Kind = MdKind.Quote, Spans = Inline(line.TrimStart().Substring(1).TrimStart()) });
                }
                else if (paragraph.Count == 0 && blocks.Count > 0 && blocks[blocks.Count - 1].Kind == MdKind.ListItem && line.StartsWith("  "))
                {
                    // an indented line right after a list item continues that item
                    var item = blocks[blocks.Count - 1];
                    item.Spans.Add(new MdSpan { Text = "\n" });
                    item.Spans.AddRange(Inline(line.Trim()));
                }
                else paragraph.Add(line.TrimEnd());
            }
            flush();
            return blocks;
        }

        /// <summary>The last ```sql block (or the last unlabelled one), which is the answer when a query was asked for.</summary>
        public static string LastSql(string markdown)
        {
            var code = Parse(markdown).Where(b => b.Kind == MdKind.Code).ToList();
            var sql = code.LastOrDefault(b => b.Language == "sql" || b.Language == "tsql" || b.Language == "t-sql") ?? code.LastOrDefault(b => b.Language == "");
            return sql?.Code;
        }

        static List<List<MdSpan>> Cells(string line)
        {
            var cells = new List<List<MdSpan>>();
            var cell = new StringBuilder();
            var inCode = false;
            var text = line.Trim();
            if (text.StartsWith("|")) text = text.Substring(1);
            if (text.EndsWith("|") && !text.EndsWith("\\|")) text = text.Substring(0, text.Length - 1);
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (c == '\\' && i + 1 < text.Length && text[i + 1] == '|') { cell.Append('|'); i++; }
                else if (c == '|' && !inCode) { cells.Add(Inline(cell.ToString().Trim())); cell.Clear(); }
                else { if (c == '`') inCode = !inCode; cell.Append(c); }
            }
            cells.Add(Inline(cell.ToString().Trim()));
            return cells;
        }

        /// <summary>Inline formatting. A marker with no partner stays literal, so "SELECT *" and "order_id" survive.</summary>
        public static List<MdSpan> Inline(string text)
        {
            var spans = new List<MdSpan>();
            var plain = new StringBuilder();
            bool bold = false, italic = false;
            Action flush = () =>
            {
                if (plain.Length > 0) spans.Add(new MdSpan { Text = plain.ToString(), Bold = bold, Italic = italic });
                plain.Clear();
            };

            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (c == '\\' && i + 1 < text.Length && "\\`*_[]()#+-.!|>".IndexOf(text[i + 1]) >= 0) { plain.Append(text[++i]); continue; }

                if (c == '`')
                {
                    var ticks = 1;
                    while (i + ticks < text.Length && text[i + ticks] == '`') ticks++;
                    var close = text.IndexOf(new string('`', ticks), i + ticks, StringComparison.Ordinal);
                    if (close > 0)
                    {
                        flush();
                        spans.Add(new MdSpan { Text = text.Substring(i + ticks, close - i - ticks).Trim(), Code = true, Bold = bold, Italic = italic });
                        i = close + ticks - 1;
                        continue;
                    }
                }
                else if (c == '[')
                {
                    var m = Regex.Match(text.Substring(i), @"^\[([^\]]+)\]\((https?://[^)\s]+)\)");
                    if (m.Success)
                    {
                        flush();
                        spans.Add(new MdSpan { Text = m.Groups[1].Value, Link = m.Groups[2].Value, Bold = bold, Italic = italic });
                        i += m.Length - 1;
                        continue;
                    }
                }
                else if (c == '*' || c == '_')
                {
                    var two = i + 1 < text.Length && text[i + 1] == c;
                    var width = two ? 2 : 1;
                    var isOn = two ? bold : italic;
                    var prev = i > 0 ? text[i - 1] : ' ';
                    var next = i + width < text.Length ? text[i + width] : ' ';
                    // an underscore inside a word (order_id) is never emphasis
                    var wordInternal = c == '_' && char.IsLetterOrDigit(prev) && char.IsLetterOrDigit(next);
                    // emphasis starts before a word, not before punctuation: the star in COUNT(*) is just a star
                    var startsWord = char.IsLetterOrDigit(next) || "`[(\"'".IndexOf(next) >= 0;
                    var canOpen = !isOn && startsWord && !wordInternal && HasCloser(text, i + width, c, two);
                    var canClose = isOn && !char.IsWhiteSpace(prev) && !wordInternal;
                    if (canOpen || canClose)
                    {
                        flush();
                        if (two) bold = !bold; else italic = !italic;
                        i += width - 1;
                        continue;
                    }
                }
                plain.Append(c);
            }
            flush();
            return spans;
        }

        static bool HasCloser(string text, int from, char marker, bool two)
        {
            for (var i = from; i < text.Length; i++)
            {
                if (text[i] == '`') { var end = text.IndexOf('`', i + 1); if (end < 0) return false; i = end; continue; }
                if (text[i] != marker || char.IsWhiteSpace(text[i - 1])) continue;
                var isTwo = i + 1 < text.Length && text[i + 1] == marker;
                if (two && isTwo) return true;
                if (!two && !isTwo)
                {
                    var next = i + 1 < text.Length ? text[i + 1] : ' ';
                    if (marker == '_' && char.IsLetterOrDigit(next)) continue;
                    return true;
                }
                if (isTwo) i++;
            }
            return false;
        }
    }
}
