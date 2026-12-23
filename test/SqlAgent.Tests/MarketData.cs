using System.Data;
using Microsoft.Data.SqlClient;

namespace SqlAgent.Tests;

/// <summary>
/// Fills an EvalMarket database with generated rows. The same seed always gives the same rows.
/// The data is full of cases that make plausible SQL return wrong rows: namesakes, price ties, NULL stores and brands,
/// customers without orders, orders without lines, split payments and shipments, and orders late on a month's last day.
/// </summary>
static class MarketData
{
    static readonly DateTime Start = new(2024, 1, 1), End = new(2025, 6, 30);

    public static async Task CreateAsync(string server, string schemaSql, string database, int seed)
    {
        await using (var master = new SqlConnection(server + "Database=master;"))
        {
            await master.OpenAsync();
            await Run(master, $"IF DB_ID('{database}') IS NOT NULL BEGIN ALTER DATABASE {database} SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE {database}; END");
            await Run(master, $"CREATE DATABASE {database}");
        }
        await using var db = new SqlConnection(server + $"Database={database};");
        await db.OpenAsync();
        await Run(db, schemaSql);
        foreach (var (table, rows) in Generate(new Random(seed)))
        {
            using var data = new DataTable();
            foreach (var value in rows[0]) data.Columns.Add(); // SQL Server converts each value to its column type
            foreach (var row in rows)
                data.Rows.Add(row.Select(v => v switch { null => DBNull.Value, DateTime d => d.ToString("yyyy-MM-ddTHH:mm:ss"), _ => (object)Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture) }).ToArray());
            using var bulk = new SqlBulkCopy(db, SqlBulkCopyOptions.CheckConstraints, null) { DestinationTableName = "dbo." + table };
            await bulk.WriteToServerAsync(data);
        }
    }

    static async Task Run(SqlConnection connection, string sql)
    {
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    static IEnumerable<(string Table, List<object[]> Rows)> Generate(Random r)
    {
        T Pick<T>(params T[] options) => options[r.Next(options.Length)];
        bool Chance(int percent) => r.Next(100) < percent;
        DateTime Day(DateTime from, DateTime to) => from.AddDays(r.Next((to - from).Days + 1));
        DateTime Moment(DateTime from, DateTime to) => Day(from, to).AddSeconds(r.Next(8 * 3600, 22 * 3600));

        var storeNames = new[] { "Northgate", "Harbor", "Old Town", "Riverside", "Uptown", "Lakeside", "Station", "Airport" };
        var cities = new[] { "Chico", "Sacramento", null, "Oakland", "Reno", "Sacramento", null, "Fresno" };
        yield return ("Stores", storeNames.Select((n, i) => new object[] { i + 1, n, cities[i], Day(new(2018, 1, 1), new(2023, 6, 1)) }).ToList());

        var brands = new[] { "Norvik", "Kestrel", "Bramble", "Ostra", "Pinegate", "Quill", "Solace", "Tarn", "Umbra", "Vela" };
        yield return ("Brands", brands.Select((n, i) => new object[] { i + 1, n }).ToList()); // the last brand gets no products

        (string Name, int Parent)[] tree =
        {
            ("Home", 0), ("Electronics", 0), ("Outdoor", 0), ("Gift Cards", 0), ("Kitchen", 1), ("Bedroom", 1), ("Audio", 2), ("Computers", 2),
            ("Camping", 3), ("Cookware", 5), ("Coffee", 5), ("Headphones", 7), ("Laptops", 8), ("Tents", 9), ("Espresso Machines", 11),
        };
        yield return ("Categories", tree.Select((c, i) => new object[] { i + 1, c.Name, c.Parent == 0 ? null : c.Parent }).ToList());

        var prices = new[] { 9.99m, 14.50m, 19.99m, 24.00m, 39.99m, 49.50m, 79.00m, 99.99m, 149.00m, 249.99m };
        var words = new[] { "Alder", "Birch", "Cedar", "Dune", "Ember", "Flint", "Grove", "Heron", "Iris", "Juniper" };
        var list = new decimal[91];
        var products = new List<object[]>();
        for (var id = 1; id <= 90; id++)
        {
            list[id] = Pick(prices);
            products.Add(new object[] { id, $"{words[id % 10]} {100 + id}", Chance(12) ? null : r.Next(1, 10), r.Next(4) == 0 ? r.Next(5, 10) : r.Next(10, 16), list[id], Chance(15) ? Day(new(2025, 1, 1), End) : null });
        }
        yield return ("Products", products);

        var history = new List<object[]>();
        for (var id = 1; id <= 90; id++)
        {
            var from = Day(new(2023, 6, 1), new(2023, 12, 31));
            for (var n = r.Next(1, 5); n > 0 && from <= End; n--, from = from.AddDays(r.Next(40, 260)))
                history.Add(new object[] { id, from, Math.Round(list[id] * r.Next(80, 121) / 100m, 2) });
        }
        yield return ("PriceHistory", history);

        var first = new[] { "Ana", "Ben", "Chloe", "Dev", "Elif", "Finn", "Gia", "Hugo", "Ines", "Jonas", "Kira", "Leo" };
        var last = new[] { "Abbott", "Bauer", "Costa", "Dahl", "Evans", "Fuentes", "Grant", "Haas", "Ito", "Jansen", "Khan", "Lund" };
        var customers = new List<object[]>();
        for (var id = 1; id <= 300; id++)
        {
            var name = $"{Pick(first)} {Pick(last)}";
            customers.Add(new object[] { id, name, Chance(18) ? null : $"{name.Replace(' ', '.').ToLowerInvariant()}{id}@example.com", Pick("Basic", "Basic", "Basic", "Plus", "Plus", "Pro"),
                id < 5 || Chance(50) ? null : r.Next(1, Math.Min(id, 60)), Day(new(2023, 1, 1), new(2024, 12, 31)) });
        }
        yield return ("Customers", customers);

        var memberships = new List<object[]>();
        for (var id = 1; id <= 300; id++)
        {
            var from = Day(new(2023, 6, 1), new(2024, 9, 1));
            for (var n = r.Next(0, 4); n > 0 && from <= End; n--)
            {
                var to = from.AddDays(r.Next(30, 200));
                memberships.Add(new object[] { id, from, n == 1 && Chance(60) ? null : to });
                from = to.AddDays(r.Next(1, 90));
            }
        }
        yield return ("Memberships", memberships);

        List<object[]> orders = new(), lines = new(), payments = new(), shipments = new(), returns = new();
        for (var id = 10001; id <= 12400; id++)
        {
            var placed = Moment(Start, End);
            if (Chance(4)) placed = new DateTime(placed.Year, placed.Month, DateTime.DaysInMonth(placed.Year, placed.Month), 23, r.Next(60), r.Next(60));
            var status = Pick("Completed", "Completed", "Completed", "Completed", "Completed", "Completed", "Shipped", "Pending", "Cancelled", "Cancelled");
            // Squaring favours low ids, so some customers order often. Customers after 275 never order; store 8 has no orders.
            var customer = 1 + (int)(275 * r.NextDouble() * r.NextDouble());
            orders.Add(new object[] { id, customer, Chance(30) ? null : r.Next(1, 8), placed, status });

            var total = 0m;
            for (int line = 1, count = Chance(1) ? 0 : r.Next(1, 6); line <= count; line++)
            {
                var product = r.Next(1, 85); // products after 84 are never ordered
                var quantity = Pick(1, 1, 1, 2, 2, 3, 5);
                var price = Math.Round(list[product] * r.Next(65, 106) / 100m, 2);
                var discount = Pick(0, 0, 0, 5, 10, 15, 20, 30);
                lines.Add(new object[] { id, line, product, quantity, price, discount });
                total += quantity * price * (100 - discount) / 100m;
                if (status == "Completed" && Chance(8))
                    for (int left = quantity, part; left > 0; left -= part)
                    {
                        part = r.Next(1, left + 1);
                        returns.Add(new object[] { returns.Count + 1, id, line, placed.Date.AddDays(r.Next(3, 40)), part, Pick("Damaged", "Wrong item", "Changed mind", "Too late") });
                        if (Chance(50)) break;
                    }
            }

            total = Math.Round(total, 2, MidpointRounding.AwayFromZero);
            if (status is "Completed" or "Shipped" && total > 0)
            {
                if (Chance(6)) total = Math.Round(total * 0.8m, 2); // short payment
                for (var parts = Pick(1, 1, 1, 2, 3); parts > 0; parts--)
                {
                    var amount = parts == 1 ? total : Math.Round(total / parts, 2);
                    payments.Add(new object[] { payments.Count + 1, id, placed.AddMinutes(r.Next(1, 5000)), amount, Pick("Card", "Card", "PayPal", "Cash", "Gift card") });
                    total -= amount;
                }
                for (var parts = Pick(1, 1, 1, 2); parts > 0; parts--)
                {
                    var shipped = placed.AddHours(r.Next(5, 200));
                    shipments.Add(new object[] { shipments.Count + 1, id, shipped, status == "Shipped" || Chance(4) ? null : shipped.AddHours(r.Next(20, 160)) });
                }
            }
        }
        yield return ("Orders", orders);
        yield return ("OrderLines", lines);
        yield return ("Payments", payments);
        yield return ("Shipments", shipments);
        yield return ("Returns", returns);

        yield return ("Reviews", Enumerable.Range(1, 900).Select(id => new object[] { id, r.Next(1, 88), r.Next(1, 301), Pick(1, 2, 3, 3, 4, 4, 4, 5, 5, 5), Moment(Start, End) }).ToList());

        var posts = new List<object[]>();
        var at = Start;
        for (var id = 1; id <= 700; id++)
        {
            at = at.AddSeconds(r.Next(3600, 2 * 24 * 3600 * 540 / 700));
            var kind = id < 10 ? 0 : r.Next(10);
            posts.Add(new object[] { id, r.Next(1, 121), at, kind is 5 or 6 or 7 ? r.Next(Math.Max(1, id - 40), id) : null, kind > 7 ? r.Next(Math.Max(1, id - 40), id) : null });
        }
        yield return ("Posts", posts);
    }
}
