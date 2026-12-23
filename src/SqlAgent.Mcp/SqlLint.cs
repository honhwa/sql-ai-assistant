using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SqlAgent.Mcp;

/// <summary>
/// Static checks for SQL that compiles and runs but quietly returns the wrong rows.
/// Only high-precision checks live here: a warning the model learns to ignore is worse than none.
/// </summary>
static class SqlLint
{
    public static List<string> Warnings(string sql)
    {
        var visitor = new Visitor();
        foreach (var batch in SqlGate.Parse(sql)) batch.Accept(visitor);
        return visitor.Found.Distinct().ToList();
    }

    sealed class Visitor : TSqlFragmentVisitor
    {
        public readonly List<string> Found = [];

        public override void Visit(BooleanComparisonExpression node)
        {
            if (node.FirstExpression is NullLiteral || node.SecondExpression is NullLiteral)
                Found.Add($"Line {node.StartLine}: comparing with NULL using =, <> or != is never true. Use IS NULL or IS NOT NULL.");
        }

        public override void Visit(InPredicate node)
        {
            if (node.NotDefined && node.Subquery != null)
                Found.Add($"Line {node.StartLine}: NOT IN (subquery) returns no rows at all if the subquery returns a NULL. Use NOT EXISTS, or exclude NULLs in the subquery.");
        }

        public override void Visit(QuerySpecification node)
        {
            if (node.TopRowFilter != null && node.OrderByClause == null)
                Found.Add($"Line {node.StartLine}: TOP without ORDER BY returns arbitrary rows.");
            OuterJoinFilteredInWhere(node);
        }

        public override void Visit(UpdateSpecification node)
        {
            if (node.WhereClause == null) Found.Add($"Line {node.StartLine}: UPDATE without WHERE changes every row.");
        }

        public override void Visit(DeleteSpecification node)
        {
            if (node.WhereClause == null) Found.Add($"Line {node.StartLine}: DELETE without WHERE removes every row.");
        }

        // LEFT JOIN b ... WHERE b.col = x throws away the NULL rows the outer join added.
        void OuterJoinFilteredInWhere(QuerySpecification query)
        {
            if (query.FromClause == null || query.WhereClause == null) return;
            var nullable = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var table in query.FromClause.TableReferences) CollectNullable(table, false, nullable);
            if (nullable.Count == 0) return;

            foreach (var condition in Conjuncts(query.WhereClause.SearchCondition))
            {
                ScalarExpression?[] operands = condition switch
                {
                    BooleanComparisonExpression c => [c.FirstExpression, c.SecondExpression],
                    LikePredicate l => [l.FirstExpression],
                    InPredicate i => [i.Expression],
                    BooleanTernaryExpression t => [t.FirstExpression], // BETWEEN
                    _ => [],
                };
                foreach (var column in operands.OfType<ColumnReferenceExpression>())
                {
                    var parts = column.MultiPartIdentifier?.Identifiers;
                    if (parts is { Count: >= 2 } && nullable.Contains(parts[^2].Value))
                        Found.Add($"Line {condition.StartLine}: the WHERE condition on {parts[^2].Value}.{parts[^1].Value} removes the NULL rows of the outer join, which turns it into an inner join. Move the condition into the ON clause unless that is intended.");
                }
            }
        }

        // Aliases (or table names) whose columns an outer join can fill with NULLs.
        static void CollectNullable(TableReference table, bool nullSide, HashSet<string> into)
        {
            switch (table)
            {
                case QualifiedJoin join:
                    CollectNullable(join.FirstTableReference, nullSide || join.QualifiedJoinType is QualifiedJoinType.RightOuter or QualifiedJoinType.FullOuter, into);
                    CollectNullable(join.SecondTableReference, nullSide || join.QualifiedJoinType is QualifiedJoinType.LeftOuter or QualifiedJoinType.FullOuter, into);
                    break;
                case UnqualifiedJoin join:
                    CollectNullable(join.FirstTableReference, nullSide, into);
                    CollectNullable(join.SecondTableReference, nullSide || join.UnqualifiedJoinType == UnqualifiedJoinType.OuterApply, into);
                    break;
                case JoinParenthesisTableReference parenthesis:
                    CollectNullable(parenthesis.Join, nullSide, into);
                    break;
                case TableReferenceWithAlias aliased when nullSide:
                    var name = aliased.Alias?.Value ?? (aliased as NamedTableReference)?.SchemaObject.BaseIdentifier.Value;
                    if (name != null) into.Add(name);
                    break;
            }
        }

        // Only top-level AND parts: a condition under OR or NOT may keep the NULL rows.
        static IEnumerable<BooleanExpression> Conjuncts(BooleanExpression expression) => expression switch
        {
            BooleanBinaryExpression { BinaryExpressionType: BooleanBinaryExpressionType.And } and =>
                Conjuncts(and.FirstExpression).Concat(Conjuncts(and.SecondExpression)),
            BooleanParenthesisExpression parenthesis => Conjuncts(parenthesis.Expression),
            _ => [expression],
        };
    }

    public static void SelfTest()
    {
        static bool Warns(string sql, string about) => Warnings(sql).Any(w => w.Contains(about));
        SqlGate.Check(Warns("SELECT * FROM t WHERE a = NULL", "IS NULL"), "= NULL is flagged");
        SqlGate.Check(Warns("SELECT * FROM t WHERE a <> NULL", "IS NULL"), "<> NULL is flagged");
        SqlGate.Check(Warns("SELECT * FROM t WHERE a NOT IN (SELECT b FROM u)", "NOT EXISTS"), "NOT IN subquery is flagged");
        SqlGate.Check(!Warns("SELECT * FROM t WHERE a NOT IN (1, 2)", "NOT EXISTS"), "NOT IN a literal list is fine");
        SqlGate.Check(Warns("SELECT TOP 3 * FROM t", "TOP without ORDER BY"), "TOP without ORDER BY is flagged");
        SqlGate.Check(!Warns("SELECT TOP 3 * FROM t ORDER BY a", "TOP"), "TOP with ORDER BY is fine");
        SqlGate.Check(Warns("UPDATE t SET a = 1", "every row"), "UPDATE without WHERE is flagged");
        SqlGate.Check(Warns("DELETE FROM t", "every row"), "DELETE without WHERE is flagged");
        SqlGate.Check(!Warns("DELETE FROM t WHERE a = 1", "every row"), "DELETE with WHERE is fine");
        SqlGate.Check(Warns("SELECT * FROM c LEFT JOIN o ON o.cid = c.id WHERE o.amount > 5", "inner join"), "filter on the outer side is flagged");
        SqlGate.Check(Warns("SELECT * FROM o RIGHT JOIN c ON o.cid = c.id WHERE c.x = 1 AND o.status = 'x'", "o.status"), "RIGHT JOIN flags the left table");
        SqlGate.Check(!Warns("SELECT * FROM c LEFT JOIN o ON o.cid = c.id WHERE o.id IS NULL", "inner join"), "the anti-join pattern is fine");
        SqlGate.Check(!Warns("SELECT * FROM c LEFT JOIN o ON o.cid = c.id AND o.amount > 5 WHERE c.city = 'x'", "inner join"), "a filter in ON is fine");
        SqlGate.Check(!Warns("SELECT * FROM c LEFT JOIN o ON o.cid = c.id WHERE (o.amount > 5 OR o.id IS NULL)", "inner join"), "a filter under OR is left alone");
        SqlGate.Check(Warnings("SELECT c.id, COUNT(o.id) FROM c LEFT JOIN o ON o.cid = c.id WHERE c.city IS NOT NULL GROUP BY c.id ORDER BY 2 DESC").Count == 0, "a clean query has no warnings");
    }
}
