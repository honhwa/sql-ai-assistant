# SQL accuracy evaluation: new

Run 2026-12-23 14:00. 4 of 5 cases passed (80%).

| Skill | Passed | Median seconds | Median words outside code | Tool calls per case |
|---|---|---|---|---|
| Lost customers | 0/1 | 31.7 | 55 | 5.0 |
| Late deliveries | 1/1 | 11.8 | 38 | 1.0 |
| Profit by category | 1/1 | 16.1 | 14 | 4.0 |
| Repeat buyers | 1/1 | 10.2 | 60 | 2.0 |
| Store trends | 1/1 | 20.3 | 34 | 4.0 |
| all | 4/5 | 16.1 | 38 | 3.2 |

Total cost reported by Claude Code: $0.57.

| Case | Result | Seconds | Words | Verdict |
|---|---|---|---|---|
| losing-good-customers | **FAIL** | 31.7 | 55 | rows differ |
| late-carriers | pass | 11.8 | 38 | rows match |
| top-level-category-profit | pass | 16.1 | 14 | rows match |
| repeat-within-60-days | pass | 10.2 | 60 | rows match |
| store-year-over-year | pass | 20.3 | 34 | rows match |

## Answers

### losing-good-customers: FAIL: rows differ

We lost 15,522 good customers, who spent about $42.67M in total. The South lost the most: 4,088 customers and $11.37M. Across all regions, 2,951 of the lost customers still have an open support ticket.

```sql
WITH LineSales AS (
    SELECT
        o.CustomerId,
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS Amount
    FROM Sales.Orders AS o
    JOIN Sales.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
        AND o.PlacedAt >= '20250901'
        AND o.PlacedAt < '20260901'
    GROUP BY o.CustomerId
),
Refunds AS (
    SELECT
        o.CustomerId,
        SUM(r.RefundAmount) AS Amount
    FROM Sales.Orders AS o
    JOIN Sales.Returns AS r
        ON r.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
        AND o.PlacedAt >= '20250901'
        AND o.PlacedAt < '20260901'
    GROUP BY o.CustomerId
),
LostCustomers AS (
    SELECT
        s.CustomerId,
        s.Amount - COALESCE(rf.Amount, 0) AS NetSpend
    FROM LineSales AS s
    LEFT JOIN Refunds AS rf
        ON rf.CustomerId = s.CustomerId
    WHERE s.Amount - COALESCE(rf.Amount, 0) >= 2000
        AND NOT EXISTS (
            SELECT 1
            FROM Sales.Orders AS o
            WHERE o.CustomerId = s.CustomerId
                AND o.Status = 'Completed'
                AND o.PlacedAt >= '20260901'
        )
),
OpenTickets AS (
    SELECT DISTINCT t.CustomerId
    FROM Support.Tickets AS t
    WHERE t.ClosedAt IS NULL
)
SELECT
    rg.RegionName,
    COUNT(*) AS LostCustomers,
    CAST(SUM(lc.NetSpend) AS decimal(18, 2)) AS TotalSpent,
    COUNT(ot.CustomerId) AS WithOpenTicket
FROM LostCustomers AS lc
JOIN Crm.Addresses AS a
    ON a.CustomerId = lc.CustomerId
    AND a.IsPrimary = 1
JOIN Geo.Cities AS c
    ON c.CityId = a.CityId
JOIN Geo.States AS st
    ON st.StateId = c.StateId
JOIN Geo.Regions AS rg
    ON rg.RegionId = st.RegionId
LEFT JOIN OpenTickets AS ot
    ON ot.CustomerId = lc.CustomerId
GROUP BY rg.RegionId, rg.RegionName
ORDER BY TotalSpent DESC;
```

Order data ends on November 30, 2026, so "lost" means no completed order in September through November. Spend excludes shipping fees.

```
expected:
RegionName | Customers | Spent | WithOpenTicket
South | 4088 | 11367272.47 | 776
West | 2940 | 8112808.88 | 575
Midwest | 2963 | 8108000.37 | 558
Northeast | 2823 | 7646584.3 | 507
Southwest | 2708 | 7439557.72 | 535
got:
RegionName | LostCustomers | TotalSpent | WithOpenTicket
South | 4088 | 11367273.55 | 776
West | 2940 | 8112809.61 | 575
Midwest | 2963 | 8108001.17 | 558
Northeast | 2823 | 7646585.19 | 507
Southwest | 2708 | 7439558.26 | 535
```

### late-carriers: pass

Parcel One has the highest late share at 9.8%, just ahead of BlueLine Express (9.7%) and NorthStar Freight (9.6%).

```sql
SELECT
    c.CarrierName,
    COUNT(s.ShipmentId) AS DeliveredCount,
    COUNT(CASE WHEN s.DeliveredAt >= DATEADD(DAY, 1, s.PromisedOn) THEN 1 END) AS LateCount,
    CAST(100.0 * COUNT(CASE WHEN s.DeliveredAt >= DATEADD(DAY, 1, s.PromisedOn) THEN 1 END)
        / NULLIF(COUNT(s.ShipmentId), 0) AS decimal(5,1)) AS LatePct
FROM Stock.Shipments AS s
INNER JOIN Stock.Carriers AS c
    ON c.CarrierId = s.CarrierId
WHERE s.ShippedAt >= '2026-07-01'
    AND s.ShippedAt < '2026-10-01'
    AND s.DeliveredAt IS NOT NULL
GROUP BY
    c.CarrierId,
    c.CarrierName
ORDER BY
    1.0 * COUNT(CASE WHEN s.DeliveredAt >= DATEADD(DAY, 1, s.PromisedOn) THEN 1 END)
        / NULLIF(COUNT(s.ShipmentId), 0) DESC,
    c.CarrierName;
```

Deliveries at any time on the promised day count as on time, and packages not yet delivered are excluded.

### top-level-category-profit: pass

```sql
WITH CategoryTree AS (
    SELECT
        CategoryId,
        CategoryId AS TopCategoryId,
        CategoryName AS TopCategoryName
    FROM Catalog.Categories
    WHERE ParentCategoryId IS NULL
    UNION ALL
    SELECT
        c.CategoryId,
        ct.TopCategoryId,
        ct.TopCategoryName
    FROM Catalog.Categories AS c
    INNER JOIN CategoryTree AS ct
        ON ct.CategoryId = c.ParentCategoryId
),
CategorySales AS (
    SELECT
        ct.TopCategoryId,
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS Sales,
        SUM(ol.Quantity * p.UnitCost) AS Cost
    FROM Sales.Orders AS o
    INNER JOIN Sales.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    INNER JOIN Catalog.Products AS p
        ON p.ProductId = ol.ProductId
    INNER JOIN CategoryTree AS ct
        ON ct.CategoryId = p.CategoryId
    WHERE o.Status = 'Completed'
        AND o.PlacedAt >= '20261101'
        AND o.PlacedAt < '20261201'
    GROUP BY ct.TopCategoryId
)
SELECT
    c.CategoryName,
    CAST(ROUND(COALESCE(cs.Sales, 0), 2) AS decimal(18, 2)) AS Sales,
    CAST(ROUND(COALESCE(cs.Sales - cs.Cost, 0), 2) AS decimal(18, 2)) AS GrossProfit
FROM Catalog.Categories AS c
LEFT JOIN CategorySales AS cs
    ON cs.TopCategoryId = c.CategoryId
WHERE c.ParentCategoryId IS NULL
ORDER BY Sales DESC;
```

Sales use line discounts only; returns, shipping fees and order-level promotions are not included.

### repeat-within-60-days: pass

In January 2026, 3,116 customers placed their first completed order, and 964 of them (about 31%) placed another completed order within 60 days.

```sql
WITH Ranked AS (
    SELECT
        o.CustomerId,
        o.PlacedAt,
        ROW_NUMBER() OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt, o.OrderId) AS OrderSeq,
        LEAD(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt, o.OrderId) AS NextPlacedAt
    FROM Sales.Orders AS o
    WHERE o.Status = 'Completed'
)
SELECT
    COUNT(*) AS FirstTimeCustomers,
    COUNT(CASE WHEN r.NextPlacedAt <= DATEADD(DAY, 60, r.PlacedAt) THEN 1 END) AS CameBackWithin60Days
FROM Ranked AS r
WHERE r.OrderSeq = 1
    AND r.PlacedAt >= '20260101'
    AND r.PlacedAt < '20260201';
```

The 60 days are counted from the exact time of the first order, and a second order on the same day counts as coming back. Order data starts on 2024-12-01, so any earlier purchases are not visible.

### store-year-over-year: pass

Store 1317 had the biggest drop (-28,810.18), followed by Stores 1103, 1328, 1243 and 1082.

```sql
WITH StoreSales AS (
    SELECT
        o.StoreId,
        SUM(CASE WHEN o.PlacedAt < '20251101' THEN ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0 ELSE 0 END) AS SalesOct2025,
        SUM(CASE WHEN o.PlacedAt >= '20261001' THEN ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0 ELSE 0 END) AS SalesOct2026
    FROM Sales.Orders AS o
    JOIN Sales.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
        AND ((o.PlacedAt >= '20251001' AND o.PlacedAt < '20251101')
            OR (o.PlacedAt >= '20261001' AND o.PlacedAt < '20261101'))
    GROUP BY o.StoreId
)
SELECT TOP (5) WITH TIES
    s.StoreName,
    CAST(ss.SalesOct2025 AS decimal(18, 2)) AS SalesOct2025,
    CAST(ss.SalesOct2026 AS decimal(18, 2)) AS SalesOct2026,
    CAST(ss.SalesOct2026 - ss.SalesOct2025 AS decimal(18, 2)) AS SalesChange
FROM StoreSales AS ss
JOIN Sales.Stores AS s
    ON s.StoreId = ss.StoreId
WHERE s.ClosedOn IS NULL
    AND ss.SalesOct2026 < ss.SalesOct2025
ORDER BY ss.SalesOct2026 - ss.SalesOct2025;
```

"Biggest drop" is measured in absolute sales, not percent; shipping fees and returns are not included in the figures.

