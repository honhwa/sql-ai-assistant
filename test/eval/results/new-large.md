# SQL accuracy evaluation: new

Run 2026-12-23 14:02. 5 of 5 cases passed (100%).

| Skill | Passed | Median seconds | Median words outside code | Tool calls per case |
|---|---|---|---|---|
| Lost customers | 1/1 | 25.0 | 56 | 4.0 |
| Late deliveries | 1/1 | 15.6 | 42 | 3.0 |
| Profit by category | 1/1 | 16.4 | 15 | 4.0 |
| Repeat buyers | 1/1 | 10.3 | 57 | 2.0 |
| Store trends | 1/1 | 16.1 | 38 | 4.0 |
| all | 5/5 | 16.1 | 42 | 3.4 |

Total cost reported by Claude Code: $0.32.

| Case | Result | Seconds | Words | Verdict |
|---|---|---|---|---|
| losing-good-customers | pass | 25.0 | 56 | rows match |
| late-carriers | pass | 15.6 | 42 | rows match |
| top-level-category-profit | pass | 16.4 | 15 | rows match |
| repeat-within-60-days | pass | 10.3 | 57 | rows match |
| store-year-over-year | pass | 16.1 | 38 | rows match |

## Answers

### losing-good-customers: pass

We lost 15,522 good customers, who spent about $42.67 million in total. The South is hit hardest, with 4,088 customers and $11.37 million.

```sql
WITH PeriodOrders AS (
    SELECT
        o.OrderId,
        o.CustomerId
    FROM Sales.Orders AS o
    WHERE o.Status = 'Completed'
        AND o.PlacedAt >= '20250901'
        AND o.PlacedAt < '20260901'
),
Amounts AS (
    SELECT
        po.CustomerId,
        ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0 AS Amount
    FROM PeriodOrders AS po
    INNER JOIN Sales.OrderLines AS ol
        ON ol.OrderId = po.OrderId
    UNION ALL
    SELECT
        po.CustomerId,
        -r.RefundAmount
    FROM PeriodOrders AS po
    INNER JOIN Sales.Returns AS r
        ON r.OrderId = po.OrderId
),
GoodCustomers AS (
    SELECT
        a.CustomerId,
        SUM(a.Amount) AS NetSpend
    FROM Amounts AS a
    GROUP BY a.CustomerId
    HAVING SUM(a.Amount) >= 2000
),
LostCustomers AS (
    SELECT
        gc.CustomerId,
        gc.NetSpend,
        CASE
            WHEN EXISTS (
                SELECT 1
                FROM Support.Tickets AS t
                WHERE t.CustomerId = gc.CustomerId
                    AND t.ClosedAt IS NULL
            ) THEN 1
            ELSE 0
        END AS HasOpenTicket
    FROM GoodCustomers AS gc
    WHERE NOT EXISTS (
        SELECT 1
        FROM Sales.Orders AS o
        WHERE o.CustomerId = gc.CustomerId
            AND o.Status = 'Completed'
            AND o.PlacedAt >= '20260901'
    )
)
SELECT
    rg.RegionName,
    COUNT(*) AS LostCustomers,
    CAST(SUM(lc.NetSpend) AS decimal(19, 2)) AS TotalSpend,
    SUM(lc.HasOpenTicket) AS WithOpenTicket
FROM LostCustomers AS lc
INNER JOIN Crm.Addresses AS ad
    ON ad.CustomerId = lc.CustomerId
    AND ad.IsPrimary = 1
INNER JOIN Geo.Cities AS ci
    ON ci.CityId = ad.CityId
INNER JOIN Geo.States AS s
    ON s.StateId = ci.StateId
INNER JOIN Geo.Regions AS rg
    ON rg.RegionId = s.RegionId
GROUP BY
    rg.RegionId,
    rg.RegionName
ORDER BY TotalSpend DESC;
```

Order data ends on November 30, 2026, so "lost" means no completed order from September through November. Spend excludes shipping fees, and a ticket counts as open when it has no `ClosedAt` date.

### late-carriers: pass

Parcel One was worst, with 9.8% of delivered packages late, just ahead of BlueLine Express (9.7%) and NorthStar Freight (9.6%).

```sql
SELECT
    c.CarrierName,
    COUNT(s.DeliveredAt) AS DeliveredCount,
    COUNT(CASE WHEN CAST(s.DeliveredAt AS date) > s.PromisedOn THEN 1 END) AS LateCount,
    CAST(100.0 * COUNT(CASE WHEN CAST(s.DeliveredAt AS date) > s.PromisedOn THEN 1 END)
        / NULLIF(COUNT(s.DeliveredAt), 0) AS decimal(5,1)) AS LatePct
FROM Stock.Carriers AS c
LEFT JOIN Stock.Shipments AS s
    ON s.CarrierId = c.CarrierId
    AND s.ShippedAt >= '2026-07-01'
    AND s.ShippedAt < '2026-10-01'
GROUP BY c.CarrierId, c.CarrierName
ORDER BY
    100.0 * COUNT(CASE WHEN CAST(s.DeliveredAt AS date) > s.PromisedOn THEN 1 END)
        / NULLIF(COUNT(s.DeliveredAt), 0) DESC,
    c.CarrierName;
```

Delivery at any time on the promised day counts as on time, and the 1,003 shipments with no delivery date are excluded.

### top-level-category-profit: pass

```sql
WITH CategoryTree AS (
    SELECT
        c.CategoryId,
        c.CategoryId AS TopCategoryId,
        c.CategoryName AS TopCategoryName
    FROM Catalog.Categories AS c
    WHERE c.ParentCategoryId IS NULL
    UNION ALL
    SELECT
        c.CategoryId,
        t.TopCategoryId,
        t.TopCategoryName
    FROM Catalog.Categories AS c
    INNER JOIN CategoryTree AS t
        ON t.CategoryId = c.ParentCategoryId
),
LineAmounts AS (
    SELECT
        p.CategoryId,
        ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0 AS SalesAmount,
        ol.Quantity * p.UnitCost AS CostAmount
    FROM Sales.Orders AS o
    INNER JOIN Sales.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    INNER JOIN Catalog.Products AS p
        ON p.ProductId = ol.ProductId
    WHERE o.Status = 'Completed'
        AND o.PlacedAt >= '20261101'
        AND o.PlacedAt < '20261201'
)
SELECT
    t.TopCategoryName AS CategoryName,
    CAST(ROUND(COALESCE(SUM(la.SalesAmount), 0), 2) AS decimal(19, 2)) AS Sales,
    CAST(ROUND(COALESCE(SUM(la.SalesAmount - la.CostAmount), 0), 2) AS decimal(19, 2)) AS GrossProfit
FROM CategoryTree AS t
LEFT JOIN LineAmounts AS la
    ON la.CategoryId = t.CategoryId
GROUP BY
    t.TopCategoryId,
    t.TopCategoryName
ORDER BY Sales DESC;
```

Returns, order-level promotions and shipping fees are not included; only the line discounts are applied.

### repeat-within-60-days: pass

Of the 3,116 customers whose first completed order was in January 2026, 964 placed another completed order within 60 days.

```sql
WITH CompletedOrders AS (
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
    COUNT(CASE WHEN c.NextPlacedAt <= DATEADD(DAY, 60, c.PlacedAt) THEN 1 END) AS CameBackWithin60Days
FROM CompletedOrders AS c
WHERE c.OrderSeq = 1
    AND c.PlacedAt >= '20260101'
    AND c.PlacedAt < '20260201';
```

"First ever" means first in this database, where orders begin on 2024-12-01; the 60 days are counted from the exact time of the first order, and a second order on the same day counts as coming back.

### store-year-over-year: pass

**Store 1317** had the biggest drop (-28,810.18), followed by Store 1103, Store 1328, Store 1243 and Store 1082.

```sql
WITH StoreSales AS (
    SELECT
        o.StoreId,
        SUM(CASE WHEN o.PlacedAt < '20251101' THEN ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0 ELSE 0 END) AS SalesOct2025,
        SUM(CASE WHEN o.PlacedAt >= '20261001' THEN ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0 ELSE 0 END) AS SalesOct2026
    FROM Sales.Orders AS o
    INNER JOIN Sales.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
        AND (
            (o.PlacedAt >= '20251001' AND o.PlacedAt < '20251101')
            OR (o.PlacedAt >= '20261001' AND o.PlacedAt < '20261101')
        )
    GROUP BY o.StoreId
)
SELECT TOP (5) WITH TIES
    s.StoreName,
    CAST(ss.SalesOct2025 AS decimal(19, 2)) AS SalesOct2025,
    CAST(ss.SalesOct2026 AS decimal(19, 2)) AS SalesOct2026,
    CAST(CAST(ss.SalesOct2026 AS decimal(19, 4)) - CAST(ss.SalesOct2025 AS decimal(19, 4)) AS decimal(19, 2)) AS SalesChange
FROM StoreSales AS ss
INNER JOIN Sales.Stores AS s
    ON s.StoreId = ss.StoreId
WHERE s.ClosedOn IS NULL
    AND ss.SalesOct2026 < ss.SalesOct2025
ORDER BY SalesChange;
```

"Biggest drop" is measured in absolute sales, not percent; orders with no store, shipping fees and returns are not included.

