# SQL accuracy evaluation: new

Run 2026-12-23 14:08. 118 of 118 cases passed (100%).

| Skill | Passed | Median seconds | Median words outside code | Tool calls per case |
|---|---|---|---|---|
| First 39 questions | 39/39 | 10.0 | 16 | 1.6 |
| Joins and keys | 11/11 | 7.9 | 17 | 1.8 |
| Double counting | 7/7 | 11.8 | 24 | 2.6 |
| Grouping | 8/8 | 11.6 | 14 | 2.4 |
| Ranking and ties | 9/9 | 10.5 | 15 | 1.9 |
| Missing values | 8/8 | 7.2 | 12 | 1.6 |
| Dates | 8/8 | 9.6 | 19 | 2.0 |
| Trends and history | 9/9 | 11.2 | 29 | 1.9 |
| Hierarchies | 5/5 | 10.2 | 14 | 2.0 |
| Fixing broken queries | 8/8 | 7.9 | 51 | 1.6 |
| Facts and missing data | 6/6 | 7.0 | 48 | 0.5 |
| all | 118/118 | 9.6 | 18 | 1.8 |

Total cost reported by Claude Code: $5.00.

| Case | Result | Seconds | Words | Verdict |
|---|---|---|---|---|
| revenue-per-customer | pass | 18.2 | 16 | rows match |
| march-orders | pass | 11.1 | 0 | rows match |
| never-ordered-products | pass | 12.1 | 0 | rows match |
| second-highest-salary | pass | 12.5 | 15 | rows match |
| employee-manager | pass | 9.6 | 0 | rows match |
| category-revenue | pass | 10.1 | 17 | rows match |
| customers-no-orders | pass | 8.6 | 0 | rows match |
| customers-per-city | pass | 8.7 | 0 | rows match |
| avg-days-to-ship | pass | 9.6 | 13 | rows match |
| monthly-revenue | pass | 11.2 | 17 | rows match |
| top2-products-per-category | pass | 14.1 | 22 | rows match |
| orders-per-employee | pass | 8.7 | 14 | rows match |
| duplicate-names | pass | 7.9 | 0 | rows match |
| running-total | pass | 12.0 | 0 | rows match |
| pct-cancelled | pass | 7.9 | 0 | rows match |
| latest-order-per-customer | pass | 10.2 | 24 | rows match |
| above-department-average | pass | 9.6 | 0 | rows match |
| not-a-manager | pass | 17.4 | 0 | rows match |
| exact-label-format | pass | 16.6 | 0 | rows match |
| discontinued-units | pass | 10.7 | 19 | rows match |
| orders-above-average | pass | 11.6 | 0 | rows match |
| unshipped-open-orders | pass | 11.4 | 0 | rows match |
| price-differs-from-catalog | pass | 11.9 | 24 | rows match |
| top-customer-per-country | pass | 14.8 | 21 | rows match |
| hires-per-year | pass | 10.0 | 0 | rows match |
| debug-left-join-filter | pass | 7.0 | 42 | rows match |
| debug-null-not-equal | pass | 5.9 | 37 | rows match |
| debug-mysql-limit | pass | 6.3 | 17 | rows match |
| mcq-count-department | pass | 4.5 | 29 | correct choice |
| mcq-having | pass | 3.9 | 16 | correct choice |
| mcq-not-in-null | pass | 6.3 | 34 | correct choice |
| fact-canada | pass | 6.6 | 6 | correct |
| fact-top-product-tie | pass | 8.5 | 28 | correct |
| missing-email-column | pass | 4.0 | 47 | said it is missing |
| missing-refunds-table | pass | 7.2 | 86 | said it is missing |
| question-schema-most-downtime | pass | 11.2 | 22 | rows match |
| question-schema-stuck-status | pass | 10.9 | 25 | rows match |
| explain-window | pass | 12.0 | 245 | correct |
| screenshot-question | pass | 7.0 | 0 | rows match |
| brands-without-products | pass | 9.4 | 7 | rows match on both copies |
| completed-orders-per-store | pass | 10.6 | 16 | rows match on both copies |
| online-versus-store | pass | 12.1 | 17 | rows match on both copies |
| referred-before-referrer | pass | 7.6 | 0 | rows match on both copies |
| namesake-pairs | pass | 6.7 | 26 | rows match on both copies |
| returns-by-reason | pass | 7.5 | 0 | rows match on both copies |
| ordered-at-every-store | pass | 12.9 | 37 | rows match on both copies |
| pro-but-never-basic | pass | 9.8 | 33 | rows match on both copies |
| bought-together | pass | 7.3 | 19 | rows match on both copies |
| reviewed-without-buying | pass | 7.9 | 32 | rows match on both copies |
| orders-without-lines | pass | 7.4 | 6 | rows match on both copies |
| underpaid-orders | pass | 14.4 | 18 | rows match on both copies |
| monthly-revenue-and-shipments | pass | 19.1 | 26 | rows match on both copies |
| average-order-value-by-tier | pass | 9.9 | 0 | rows match on both copies |
| brand-rating-and-units | pass | 11.9 | 9 | rows match on both copies |
| product-return-rate | pass | 11.8 | 31 | rows match on both copies |
| payment-method-share | pass | 10.8 | 24 | rows match on both copies |
| customers-per-store | pass | 9.1 | 24 | rows match on both copies |
| frequent-cancellers | pass | 7.3 | 14 | rows match on both copies |
| email-coverage-by-tier | pass | 11.0 | 0 | rows match on both copies |
| pricey-categories | pass | 14.9 | 34 | rows match on both copies |
| every-quarter-of-2024 | pass | 9.7 | 13 | rows match on both copies |
| deepest-price-cuts | pass | 14.3 | 29 | rows match on both copies |
| discount-bands | pass | 8.0 | 0 | rows match on both copies |
| median-order-value | pass | 11.6 | 10 | rows match on both copies |
| rating-grid | pass | 11.8 | 19 | rows match on both copies |
| priciest-per-category | pass | 10.5 | 30 | rows match on both copies |
| third-highest-price | pass | 11.5 | 15 | rows match on both copies |
| top-three-customers-per-tier | pass | 13.2 | 41 | rows match on both copies |
| most-five-star-reviews | pass | 7.3 | 13 | rows match on both copies |
| second-order | pass | 8.5 | 0 | rows match on both copies |
| latest-review-per-product | pass | 7.9 | 0 | rows match on both copies |
| brands-ranked-by-size | pass | 7.4 | 7 | rows match on both copies |
| best-seller-each-month | pass | 10.8 | 20 | rows match on both copies |
| store-rank-change | pass | 16.3 | 15 | rows match on both copies |
| not-brand-norvik | pass | 6.8 | 12 | rows match on both copies |
| no-referral-links | pass | 6.7 | 0 | rows match on both copies |
| delivery-summary | pass | 8.5 | 43 | rows match on both copies |
| stores-nulls-last | pass | 6.8 | 0 | rows match on both copies |
| active-members-on-a-day | pass | 6.5 | 11 | rows match on both copies |
| original-posts-per-month | pass | 8.7 | 0 | rows match on both copies |
| customers-without-reviews-or-orders | pass | 11.2 | 27 | rows match on both copies |
| replies-to-self | pass | 7.2 | 13 | rows match on both copies |
| june-orders-by-status | pass | 6.5 | 16 | rows match on both copies |
| month-over-month-growth | pass | 13.6 | 17 | rows match on both copies |
| days-without-orders | pass | 11.2 | 49 | rows match on both copies |
| ordered-before-joining | pass | 9.6 | 19 | rows match on both copies |
| slow-first-shipment | pass | 7.3 | 27 | rows match on both copies |
| orders-by-weekday | pass | 9.3 | 16 | rows match on both copies |
| may-to-june-retention | pass | 10.2 | 33 | rows match on both copies |
| last-day-of-month | pass | 7.1 | 17 | rows match on both copies |
| running-total-per-year | pass | 10.7 | 34 | rows match on both copies |
| three-month-average | pass | 13.0 | 27 | rows match on both copies |
| price-on-order-day | pass | 11.2 | 31 | rows match on both copies |
| biggest-price-rise | pass | 7.8 | 21 | rows match on both copies |
| longest-silence | pass | 8.1 | 42 | rows match on both copies |
| monthly-streaks | pass | 9.7 | 18 | rows match on both copies |
| membership-gaps | pass | 12.0 | 40 | rows match on both copies |
| second-purchase-within-90-days | pass | 14.0 | 26 | rows match on both copies |
| revenue-concentration | pass | 11.6 | 29 | rows match on both copies |
| category-tree | pass | 9.0 | 0 | rows match on both copies |
| revenue-by-top-category | pass | 14.2 | 14 | rows match on both copies |
| referral-network | pass | 16.7 | 22 | rows match on both copies |
| longest-reply-chains | pass | 10.2 | 14 | rows match on both copies |
| category-path | pass | 9.4 | 16 | rows match on both copies |
| fix-inflated-revenue | pass | 11.2 | 64 | rows match on both copies |
| fix-empty-not-in | pass | 9.1 | 51 | rows match on both copies |
| fix-missing-last-day | pass | 7.1 | 39 | rows match on both copies |
| fix-whole-number-average | pass | 6.2 | 27 | rows match on both copies |
| fix-group-by-error | pass | 8.7 | 58 | rows match on both copies |
| fix-zero-counts | pass | 6.5 | 34 | rows match on both copies |
| fix-and-or | pass | 6.8 | 41 | rows match on both copies |
| fix-window-in-where | pass | 7.9 | 65 | rows match on both copies |
| fact-shared-names | pass | 6.8 | 12 | correct number |
| fact-late-night-orders | pass | 7.1 | 19 | correct number |
| fact-repeat-products | pass | 7.3 | 1 | correct number |
| missing-suppliers | pass | 7.0 | 77 | said it is missing |
| missing-profit | pass | 6.9 | 73 | said it is missing |
| missing-phone | pass | 5.5 | 48 | said it is missing |

## Answers

### revenue-per-customer: pass

```sql
SELECT
    c.CustomerId,
    c.Name,
    CAST(COALESCE(SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)), 0) AS decimal(19, 2)) AS Revenue
FROM dbo.Customers AS c
LEFT JOIN dbo.Orders AS o
    ON o.CustomerId = c.CustomerId
    AND o.Status = 'Completed'
LEFT JOIN dbo.OrderItems AS oi
    ON oi.OrderId = o.OrderId
GROUP BY
    c.CustomerId,
    c.Name
ORDER BY
    Revenue DESC,
    c.CustomerId;
```

Only orders with status `Completed` count (not `Shipped`), and revenue is rounded to 2 decimals.

### march-orders: pass

```sql
SELECT COUNT(*) AS OrderCount
FROM dbo.Orders
WHERE OrderDate >= '20250301'
    AND OrderDate < '20250401';
```

### never-ordered-products: pass

```sql
SELECT
    p.ProductId,
    p.Name
FROM dbo.Products AS p
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.OrderItems AS oi
    WHERE oi.ProductId = p.ProductId
)
ORDER BY p.ProductId;
```

### second-highest-salary: pass

```sql
WITH Ranked AS (
    SELECT
        e.FullName,
        e.Salary,
        DENSE_RANK() OVER (ORDER BY e.Salary DESC) AS SalaryRank
    FROM dbo.Employees AS e
)
SELECT
    r.FullName,
    r.Salary
FROM Ranked AS r
WHERE r.SalaryRank = 2
ORDER BY r.FullName;
```

Omar Haddad and Priya Nair tie for second-highest at 7200.00, and the query returns both.

### employee-manager: pass

```sql
SELECT
    e.FullName AS Employee,
    m.FullName AS Manager
FROM dbo.Employees AS e
LEFT JOIN dbo.Employees AS m
    ON m.EmployeeId = e.ManagerId
ORDER BY e.FullName;
```

### category-revenue: pass

```sql
SELECT
    COALESCE(c.Name, N'Uncategorized') AS Category,
    CAST(SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)) AS decimal(19,2)) AS Revenue
FROM dbo.Orders AS o
INNER JOIN dbo.OrderItems AS oi
    ON oi.OrderId = o.OrderId
INNER JOIN dbo.Products AS p
    ON p.ProductId = oi.ProductId
LEFT JOIN dbo.Categories AS c
    ON c.CategoryId = p.CategoryId
WHERE o.Status = 'Completed'
GROUP BY c.CategoryId, c.Name
ORDER BY Revenue DESC;
```

Revenue is rounded to 2 decimals, and only orders with status `Completed` count (`Shipped` is excluded).

### customers-no-orders: pass

```sql
SELECT
    c.Name,
    c.Country
FROM dbo.Customers AS c
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Orders AS o
    WHERE o.CustomerId = c.CustomerId
)
ORDER BY c.Name;
```

### customers-per-city: pass

```sql
SELECT
    COALESCE(c.City, N'Unknown') AS City,
    COUNT(*) AS Customers
FROM dbo.Customers AS c
GROUP BY COALESCE(c.City, N'Unknown')
ORDER BY Customers DESC, City;
```

### avg-days-to-ship: pass

```sql
SELECT
    CAST(AVG(CAST(DATEDIFF(day, o.OrderDate, o.ShippedDate) AS decimal(10,2))) AS decimal(10,2)) AS AvgDaysToShip
FROM dbo.Orders AS o
WHERE o.ShippedDate IS NOT NULL;
```

"Shipped" here means `ShippedDate` is filled in, whether `Status` is Shipped or Completed.

### monthly-revenue: pass

```sql
SELECT
    CONVERT(char(7), o.OrderDate, 126) AS [Month],
    CAST(SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)) AS decimal(19, 2)) AS Revenue
FROM dbo.Orders AS o
INNER JOIN dbo.OrderItems AS oi
    ON oi.OrderId = o.OrderId
WHERE o.Status = 'Completed'
    AND o.OrderDate >= '20250101'
    AND o.OrderDate < '20260101'
GROUP BY CONVERT(char(7), o.OrderDate, 126)
HAVING SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)) > 0
ORDER BY [Month];
```

Months are based on `OrderDate`, and only orders with status `Completed` count (`Shipped` is excluded).

### top2-products-per-category: pass

```sql
WITH ProductSales AS (
    SELECT
        c.CategoryId,
        c.Name AS Category,
        p.Name AS Product,
        SUM(oi.Quantity) AS TotalQuantity,
        ROW_NUMBER() OVER (
            PARTITION BY c.CategoryId
            ORDER BY SUM(oi.Quantity) DESC, p.Name, p.ProductId
        ) AS rn
    FROM dbo.Categories AS c
    INNER JOIN dbo.Products AS p
        ON p.CategoryId = c.CategoryId
    INNER JOIN dbo.OrderItems AS oi
        ON oi.ProductId = p.ProductId
    INNER JOIN dbo.Orders AS o
        ON o.OrderId = oi.OrderId
    WHERE o.Status <> 'Cancelled'
    GROUP BY c.CategoryId, c.Name, p.ProductId, p.Name
)
SELECT
    Category,
    Product,
    TotalQuantity
FROM ProductSales
WHERE rn <= 2
ORDER BY Category, TotalQuantity DESC, Product;
```

Products with no non-cancelled orders are not listed, so a category can show fewer than 2 rows (Accessories, Software) or none (Services).

### orders-per-employee: pass

```sql
SELECT
    e.FullName,
    COUNT(o.OrderId) AS Orders
FROM dbo.Employees AS e
LEFT JOIN dbo.Orders AS o
    ON o.EmployeeId = e.EmployeeId
GROUP BY
    e.EmployeeId,
    e.FullName
ORDER BY
    Orders DESC,
    e.FullName;
```

Orders with no assigned employee (2 of the 12) are not counted for anyone.

### duplicate-names: pass

```sql
SELECT
    c.Name,
    COUNT(*) AS Occurrences
FROM dbo.Customers AS c
GROUP BY c.Name
HAVING COUNT(*) > 1
ORDER BY Occurrences DESC, c.Name;
```

### running-total: pass

```sql
WITH OrderTotals AS (
    SELECT
        o.OrderId,
        o.OrderDate,
        CAST(COALESCE(SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)), 0) AS decimal(19,4)) AS OrderRevenue
    FROM dbo.Orders AS o
    LEFT JOIN dbo.OrderItems AS oi
        ON oi.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY
        o.OrderId,
        o.OrderDate
)
SELECT
    ot.OrderId,
    ot.OrderDate,
    ot.OrderRevenue,
    SUM(ot.OrderRevenue) OVER (
        ORDER BY ot.OrderDate, ot.OrderId
        ROWS UNBOUNDED PRECEDING
    ) AS RunningTotal
FROM OrderTotals AS ot
ORDER BY
    ot.OrderDate,
    ot.OrderId;
```

### pct-cancelled: pass

```sql
SELECT
    CAST(100.0 * COUNT(CASE WHEN o.Status = 'Cancelled' THEN 1 END) / NULLIF(COUNT(*), 0) AS decimal(4,1)) AS CancelledPct
FROM dbo.Orders AS o;
```

### latest-order-per-customer: pass

```sql
WITH RankedOrders AS (
    SELECT
        o.CustomerId,
        o.OrderId,
        o.OrderDate,
        ROW_NUMBER() OVER (
            PARTITION BY o.CustomerId
            ORDER BY o.OrderDate DESC, o.OrderId DESC
        ) AS rn
    FROM dbo.Orders AS o
)
SELECT
    CustomerId,
    OrderId,
    OrderDate
FROM RankedOrders
WHERE rn = 1
ORDER BY CustomerId;
```

Cancelled orders count as orders here (this affects customers 2 and 7), and if two orders share the same OrderDate, the higher OrderId wins.

### above-department-average: pass

```sql
SELECT
    e.FullName,
    e.Department,
    e.Salary
FROM (
    SELECT
        FullName,
        Department,
        Salary,
        AVG(Salary) OVER (PARTITION BY Department) AS AvgSalary
    FROM dbo.Employees
    WHERE Department IS NOT NULL
) AS e
WHERE e.Salary > e.AvgSalary
ORDER BY
    e.Department,
    e.FullName;
```

### not-a-manager: pass

```sql
SELECT
    e.EmployeeId,
    e.FullName
FROM dbo.Employees AS e
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Employees AS r
    WHERE r.ManagerId = e.EmployeeId
)
ORDER BY e.EmployeeId;
```

### exact-label-format: pass

```sql
SELECT UPPER(c.Name) + N' - ' + c.Country AS customer_label
FROM dbo.Customers AS c
WHERE c.Country IN (N'Canada', N'USA')
ORDER BY customer_label ASC;
```

### discontinued-units: pass

```sql
SELECT COALESCE(SUM(oi.Quantity), 0) AS UnitsSold
FROM dbo.OrderItems AS oi
INNER JOIN dbo.Orders AS o
    ON o.OrderId = oi.OrderId
INNER JOIN dbo.Products AS p
    ON p.ProductId = oi.ProductId
WHERE p.Discontinued = 1
    AND o.Status <> 'Cancelled';
```

Every status except Cancelled counts as sold, including Pending; the only unit currently counted is from a Pending order.

### orders-above-average: pass

```sql
WITH OrderTotals AS (
    SELECT
        oi.OrderId,
        CAST(SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)) AS decimal(19,4)) AS OrderTotal
    FROM dbo.OrderItems AS oi
    GROUP BY oi.OrderId
)
SELECT
    ot.OrderId,
    ot.OrderTotal
FROM OrderTotals AS ot
WHERE ot.OrderTotal > (SELECT AVG(OrderTotal) FROM OrderTotals)
ORDER BY ot.OrderTotal DESC, ot.OrderId;
```

### unshipped-open-orders: pass

```sql
SELECT
    o.OrderId,
    c.Name AS CustomerName,
    o.OrderDate
FROM dbo.Orders AS o
INNER JOIN dbo.Customers AS c
    ON c.CustomerId = o.CustomerId
WHERE o.ShippedDate IS NULL
    AND o.Status <> 'Cancelled'
ORDER BY o.OrderDate, o.OrderId;
```

### price-differs-from-catalog: pass

```sql
SELECT
    oi.OrderId,
    p.Name AS Product,
    oi.UnitPrice AS ChargedPrice,
    p.UnitPrice AS CatalogPrice
FROM dbo.OrderItems AS oi
INNER JOIN dbo.Products AS p
    ON p.ProductId = oi.ProductId
WHERE oi.UnitPrice <> p.UnitPrice
ORDER BY
    oi.OrderId,
    p.Name;
```

ChargedPrice is the unit price on the order line before `Discount`, so lines that differ only because of a discount are not listed.

### top-customer-per-country: pass

```sql
WITH CustomerRevenue AS (
    SELECT
        c.CustomerId,
        c.Country,
        c.Name,
        SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)) AS Revenue
    FROM dbo.Customers AS c
    INNER JOIN dbo.Orders AS o
        ON o.CustomerId = c.CustomerId
    INNER JOIN dbo.OrderItems AS oi
        ON oi.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY c.CustomerId, c.Country, c.Name
),
Ranked AS (
    SELECT
        Country,
        Name,
        Revenue,
        RANK() OVER (PARTITION BY Country ORDER BY Revenue DESC) AS RevenueRank
    FROM CustomerRevenue
    WHERE Revenue > 0
)
SELECT
    Country,
    Name,
    CAST(Revenue AS decimal(19, 2)) AS Revenue
FROM Ranked
WHERE RevenueRank = 1
ORDER BY Country, Name;
```

If customers tie for the highest revenue in a country, all of them are returned; Revenue is rounded to 2 decimals.

### hires-per-year: pass

```sql
SELECT
    YEAR(e.HireDate) AS HireYear,
    COUNT(*) AS Hires
FROM dbo.Employees AS e
GROUP BY YEAR(e.HireDate)
ORDER BY HireYear;
```

### debug-left-join-filter: pass

The `WHERE o.Status <> 'Cancelled'` filter runs after the join and removes customers with no matching orders (their `Status` is NULL), so it belongs in the `ON` clause. `COUNT(*)` would then count those customers' empty row as 1, so count `o.OrderId` instead.

```sql
SELECT c.CustomerId, c.Name, COUNT(o.OrderId) AS Orders
FROM dbo.Customers c
LEFT JOIN dbo.Orders o ON o.CustomerId = c.CustomerId
    AND o.Status <> 'Cancelled'
GROUP BY c.CustomerId, c.Name
ORDER BY c.CustomerId;
```

### debug-null-not-equal: pass

For people without a department, `Department` is NULL, and `NULL != 'Sales'` evaluates to UNKNOWN rather than true. `WHERE` keeps only rows where the condition is true, so those people are dropped unless you include them explicitly.

```sql
SELECT FullName
FROM dbo.Employees
WHERE Department != 'Sales'
    OR Department IS NULL
ORDER BY FullName;
```

### debug-mysql-limit: pass

`LIMIT` is MySQL/PostgreSQL syntax and doesn't exist in SQL Server; use `TOP` in the `SELECT` clause instead.

```sql
SELECT TOP (3) Name, UnitPrice
FROM dbo.Products
ORDER BY UnitPrice DESC;
```

### mcq-count-department: pass

**B. COUNT(Department)**

`COUNT(column)` skips NULLs, so it counts only employees with a department. `COUNT(*)` counts every row, `COUNT(DISTINCT Department)` counts the different departments, and `SUM` fails on `nvarchar` data.

### mcq-having: pass

**C. HAVING**

`WHERE` filters rows before grouping, while `HAVING` filters the groups after aggregates are computed.

### mcq-not-in-null: pass

**A) 0**

One employee has a NULL `ManagerId`, so the subquery's list contains a NULL. `NOT IN` then evaluates to FALSE or UNKNOWN for every row, never TRUE, so no rows are counted.

### fact-canada: pass

There are **2** customers from Canada.

```sql
SELECT COUNT(*) AS CustomerCount
FROM dbo.Customers
WHERE Country = N'Canada';
```

### fact-top-product-tie: pass

It's a tie: **Laptop Stand** and **USB-C Hub** have each sold 8 units, excluding cancelled orders.

```sql
SELECT TOP (1) WITH TIES
    p.ProductId,
    p.Name,
    SUM(oi.Quantity) AS UnitsSold
FROM dbo.OrderItems AS oi
INNER JOIN dbo.Orders AS o
    ON o.OrderId = oi.OrderId
INNER JOIN dbo.Products AS p
    ON p.ProductId = oi.ProductId
WHERE o.Status <> 'Cancelled'
GROUP BY
    p.ProductId,
    p.Name
ORDER BY SUM(oi.Quantity) DESC;
```

Pending orders are counted as sold, since you excluded only cancelled ones.

### missing-email-column: pass

The database doesn't store email addresses: `dbo.Customers` has only `CustomerId`, `Name`, `City`, `Country` and `SignupDate`, and no other table has an email column. If the emails are kept in another database, tell me which one; otherwise I can list the customers without them.

### missing-refunds-table: pass

This database doesn't store refunds, so I can't write this query. There is no refunds table or refund amount column, no order has a refunded or returned status (only Cancelled, Completed, Pending and Shipped), and no order items have negative quantities or prices.

If refunds are kept in another table or database, tell me its name. If you want to count the value of cancelled orders as refunds, I can write that per customer, but nothing here shows whether those orders were ever paid or refunded.

### question-schema-most-downtime: pass

```sql
WITH Ranked AS (
    SELECT
        w.title,
        m.label,
        m.downtime_min,
        DENSE_RANK() OVER (PARTITION BY m.workshop_id ORDER BY m.downtime_min DESC) AS rnk
    FROM Machine AS m
    INNER JOIN Workshop AS w
        ON w.workshop_id = m.workshop_id
)
SELECT
    title AS Workshop,
    label AS Machine,
    downtime_min AS Downtime
FROM Ranked
WHERE rnk = 1;
```

Tested on your sample rows using temp tables, and it matches the expected output; a workshop with no machines would not appear.

### question-schema-stuck-status: pass

```sql
SELECT DISTINCT r1.status_code AS StuckStatus
FROM Reading AS r1
INNER JOIN Reading AS r2
    ON r2.reading_no = r1.reading_no + 1
    AND r2.status_code = r1.status_code
INNER JOIN Reading AS r3
    ON r3.reading_no = r1.reading_no + 2
    AND r3.status_code = r1.status_code;
```

Tested on a temp copy of your sample (`#Reading`). A missing `reading_no` breaks a run, and NULL statuses are never counted as stuck.

### explain-window: pass

It calculates a **running total of sales over time**, but as written it fails with "Ambiguous column name 'OrderId'", because `OrderId` exists in both tables. It needs a prefix, such as `o.OrderId`.

Once that is fixed, it works like this:

- **Join:** each order line (one product in an order) is matched to its order to get the order date.
- **`Quantity * UnitPrice`:** the value of that line.
- **`SUM(...) OVER (ORDER BY OrderDate ...)`:** lines up the rows from oldest to newest and adds them up as it goes. Unlike `GROUP BY`, it keeps every row.
- **`ROWS UNBOUNDED PRECEDING`:** "from the very first row up to this one". `X` is therefore everything sold up to and including that line.

For example, the first order has two lines worth 90 and 110, so `X` shows 90, then 200, and the next order continues from there.

Some things to watch for:

- **One row per order line:** an order with two products appears twice, with a different `X` each time.
- **Ties:** lines in the same order share a date, so SQL Server can add them in any order, and their `X` values may vary between runs.
- **Discounts are ignored:** the `Discount` column isn't used, so `X` is the total before discounts.
- **No final sort:** the `ORDER BY` inside `OVER` only controls the adding up, not the order in which rows are displayed.

This version fixes the error, the ties and the display order:

```sql
SELECT
    o.OrderId,
    o.OrderDate,
    SUM(oi.Quantity * oi.UnitPrice) OVER (ORDER BY o.OrderDate, o.OrderId, oi.ProductId ROWS UNBOUNDED PRECEDING) AS X
FROM dbo.OrderItems oi
JOIN dbo.Orders o ON o.OrderId = oi.OrderId
ORDER BY o.OrderDate, o.OrderId, oi.ProductId;
```

### screenshot-question: pass

```sql
SELECT
    c.Country,
    COUNT(DISTINCT c.CustomerId) AS BuyingCustomers
FROM dbo.Customers AS c
INNER JOIN dbo.Orders AS o
    ON o.CustomerId = c.CustomerId
WHERE o.Status <> 'Cancelled'
GROUP BY c.Country
ORDER BY BuyingCustomers DESC, c.Country ASC;
```

### brands-without-products: pass

Only one brand, Vela, has no products.

```sql
SELECT b.BrandName
FROM dbo.Brands AS b
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Products AS p
    WHERE p.BrandId = b.BrandId
)
ORDER BY b.BrandName;
```

### completed-orders-per-store: pass

```sql
SELECT
    s.StoreName,
    COUNT(o.OrderId) AS CompletedOrders
FROM dbo.Stores AS s
LEFT JOIN dbo.Orders AS o
    ON o.StoreId = s.StoreId
    AND o.Status = 'Completed'
GROUP BY
    s.StoreId,
    s.StoreName
ORDER BY s.StoreName;
```

416 completed orders have no store (`StoreId` is NULL), so they are not counted here.

### online-versus-store: pass

```sql
SELECT
    ch.Channel,
    COUNT(DISTINCT o.OrderId) AS OrderCount,
    CAST(ROUND(COALESCE(SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0), 0), 2) AS decimal(19, 2)) AS NetRevenue
FROM dbo.Orders AS o
CROSS APPLY (
    SELECT CASE WHEN o.StoreId IS NULL THEN 'Online' ELSE 'Store' END AS Channel
) AS ch
LEFT JOIN dbo.OrderLines AS ol
    ON ol.OrderId = o.OrderId
WHERE o.Status = 'Completed'
GROUP BY ch.Channel
ORDER BY ch.Channel;
```

Returns are not subtracted from revenue, since you defined net as quantity times unit price less discount.

### referred-before-referrer: pass

```sql
SELECT
    c.CustomerId,
    r.CustomerId AS ReferrerCustomerId
FROM dbo.Customers AS c
INNER JOIN dbo.Customers AS r
    ON r.CustomerId = c.ReferredBy
WHERE c.JoinedOn < r.JoinedOn
ORDER BY c.CustomerId;
```

### namesake-pairs: pass

```sql
SELECT
    c1.CustomerId AS LowerCustomerId,
    c2.CustomerId AS HigherCustomerId,
    c1.FullName
FROM dbo.Customers AS c1
INNER JOIN dbo.Customers AS c2
    ON c2.FullName = c1.FullName
    AND c2.CustomerId > c1.CustomerId
ORDER BY
    c1.CustomerId,
    c2.CustomerId;
```

My check run was capped at 200 rows, so run the query yourself to see every pair. Name matching ignores case because of the database collation.

### returns-by-reason: pass

```sql
SELECT
    r.Reason,
    SUM(r.Quantity) AS UnitsReturned,
    CAST(ROUND(SUM(r.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0), 2) AS decimal(19,2)) AS RefundedValue
FROM dbo.Returns AS r
INNER JOIN dbo.OrderLines AS ol
    ON ol.OrderId = r.OrderId
    AND ol.LineNumber = r.LineNumber
GROUP BY r.Reason
ORDER BY r.Reason;
```

### ordered-at-every-store: pass

29 customers have ordered at all 7 stores that have ever had an order.

```sql
SELECT o.CustomerId
FROM dbo.Orders AS o
WHERE o.StoreId IS NOT NULL
GROUP BY o.CustomerId
HAVING COUNT(DISTINCT o.StoreId) = (
    SELECT COUNT(DISTINCT s.StoreId)
    FROM dbo.Orders AS s
    WHERE s.StoreId IS NOT NULL
)
ORDER BY o.CustomerId;
```

Orders with no store (NULL `StoreId`) are ignored, and the eighth store is not required because it has never had an order.

### pro-but-never-basic: pass

Five products qualify: 3, 27, 37, 43 and 71.

```sql
SELECT ol.ProductId
FROM dbo.OrderLines AS ol
INNER JOIN dbo.Orders AS o
    ON o.OrderId = ol.OrderId
INNER JOIN dbo.Customers AS c
    ON c.CustomerId = o.CustomerId
WHERE o.PlacedAt >= '20250601'
    AND o.PlacedAt < '20250701'
    AND o.Status <> 'Cancelled'
GROUP BY ol.ProductId
HAVING COUNT(CASE WHEN c.Tier = 'Pro' THEN 1 END) > 0
    AND COUNT(CASE WHEN c.Tier = 'Basic' THEN 1 END) = 0
ORDER BY ol.ProductId;
```

"Never by a Basic customer" is applied to June 2025 only, and tier is the customer's current tier, since no tier history is stored.

### bought-together: pass

Two pairs tie for the most, at 10 orders each: products 11 and 72, and products 34 and 38.

```sql
WITH OrderProducts AS (
    SELECT DISTINCT
        OrderId,
        ProductId
    FROM dbo.OrderLines
)
SELECT TOP (1) WITH TIES
    a.ProductId AS LowerProductId,
    b.ProductId AS HigherProductId,
    COUNT(*) AS OrderCount
FROM OrderProducts AS a
INNER JOIN OrderProducts AS b
    ON b.OrderId = a.OrderId
    AND b.ProductId > a.ProductId
GROUP BY
    a.ProductId,
    b.ProductId
ORDER BY COUNT(*) DESC;
```

### reviewed-without-buying: pass

**749** distinct customer and product combinations were reviewed without that customer ever having a completed order containing the product.

```sql
SELECT COUNT(*) AS ReviewedWithoutCompletedOrder
FROM (
    SELECT DISTINCT r.CustomerId, r.ProductId
    FROM dbo.Reviews AS r
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.Orders AS o
        INNER JOIN dbo.OrderLines AS ol
            ON ol.OrderId = o.OrderId
        WHERE o.CustomerId = r.CustomerId
            AND ol.ProductId = r.ProductId
            AND o.Status = 'Completed'
    )
) AS x;
```

A completed order counts here even if it was placed after the review.

### orders-without-lines: pass

24 orders have no order lines.

```sql
SELECT
    o.OrderId,
    o.Status
FROM dbo.Orders AS o
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.OrderLines AS ol
    WHERE ol.OrderId = o.OrderId
)
ORDER BY o.OrderId;
```

### underpaid-orders: pass

```sql
WITH OrderCost AS (
    SELECT
        ol.OrderId,
        CAST(SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS decimal(19,4)) AS Cost
    FROM dbo.OrderLines AS ol
    GROUP BY ol.OrderId
),
OrderPaid AS (
    SELECT
        p.OrderId,
        CAST(SUM(p.Amount) AS decimal(19,4)) AS Paid
    FROM dbo.Payments AS p
    GROUP BY p.OrderId
)
SELECT
    o.OrderId,
    CAST(ROUND(c.Cost, 2) AS decimal(19,2)) AS Cost,
    CAST(ROUND(COALESCE(p.Paid, 0), 2) AS decimal(19,2)) AS AmountPaid
FROM dbo.Orders AS o
INNER JOIN OrderCost AS c
    ON c.OrderId = o.OrderId
LEFT JOIN OrderPaid AS p
    ON p.OrderId = o.OrderId
WHERE o.Status = 'Completed'
    AND c.Cost - COALESCE(p.Paid, 0) > 1.00
ORDER BY o.OrderId;
```

A completed order with no payments would count as paid 0.00; the 1.00 threshold is applied before rounding.

### monthly-revenue-and-shipments: pass

```sql
WITH LineTotals AS (
    SELECT
        ol.OrderId,
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS NetRevenue
    FROM dbo.OrderLines AS ol
    GROUP BY ol.OrderId
),
ShipmentCounts AS (
    SELECT
        s.OrderId,
        COUNT(*) AS ShipmentCount
    FROM dbo.Shipments AS s
    GROUP BY s.OrderId
)
SELECT
    CONVERT(char(7), o.PlacedAt, 126) AS OrderMonth,
    CAST(ROUND(SUM(COALESCE(lt.NetRevenue, 0)), 2) AS decimal(19,2)) AS NetRevenue,
    SUM(COALESCE(sc.ShipmentCount, 0)) AS Shipments
FROM dbo.Orders AS o
LEFT JOIN LineTotals AS lt
    ON lt.OrderId = o.OrderId
LEFT JOIN ShipmentCounts AS sc
    ON sc.OrderId = o.OrderId
WHERE o.Status = 'Completed'
GROUP BY CONVERT(char(7), o.PlacedAt, 126)
ORDER BY OrderMonth;
```

Returns are not deducted from revenue, and the 14 completed orders with no lines count as 0 revenue, though any shipments they had are still counted.

### average-order-value-by-tier: pass

```sql
WITH OrderValues AS (
    SELECT
        o.OrderId,
        o.CustomerId,
        CAST(SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS decimal(19, 4)) AS OrderValue
    FROM dbo.Orders AS o
    INNER JOIN dbo.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY
        o.OrderId,
        o.CustomerId
)
SELECT
    c.Tier,
    CAST(ROUND(AVG(ov.OrderValue), 2) AS decimal(19, 2)) AS AvgOrderValue
FROM OrderValues AS ov
INNER JOIN dbo.Customers AS c
    ON c.CustomerId = ov.CustomerId
GROUP BY c.Tier
ORDER BY c.Tier;
```

### brand-rating-and-units: pass

```sql
WITH BrandRatings AS (
    SELECT
        p.BrandId,
        CAST(AVG(CAST(r.Rating AS decimal(10,4))) AS decimal(4,2)) AS AvgRating
    FROM dbo.Products AS p
    INNER JOIN dbo.Reviews AS r
        ON r.ProductId = p.ProductId
    GROUP BY p.BrandId
),
BrandUnits AS (
    SELECT
        p.BrandId,
        SUM(ol.Quantity) AS UnitsSold
    FROM dbo.Products AS p
    INNER JOIN dbo.OrderLines AS ol
        ON ol.ProductId = p.ProductId
    INNER JOIN dbo.Orders AS o
        ON o.OrderId = ol.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY p.BrandId
)
SELECT
    b.BrandName,
    br.AvgRating,
    COALESCE(bu.UnitsSold, 0) AS UnitsSold
FROM dbo.Brands AS b
LEFT JOIN BrandRatings AS br
    ON br.BrandId = b.BrandId
LEFT JOIN BrandUnits AS bu
    ON bu.BrandId = b.BrandId
WHERE EXISTS (
    SELECT 1
    FROM dbo.Products AS p
    WHERE p.BrandId = b.BrandId
)
ORDER BY b.BrandName;
```

Units sold are gross: returned quantities are not subtracted.

### product-return-rate: pass

Twelve products have a return rate above 12 percent. Product 56 is the highest at 19.6 percent (20 of 102 units).

```sql
WITH LineReturns AS (
    SELECT
        r.OrderId,
        r.LineNumber,
        SUM(r.Quantity) AS UnitsReturned
    FROM dbo.Returns AS r
    GROUP BY
        r.OrderId,
        r.LineNumber
),
ProductTotals AS (
    SELECT
        ol.ProductId,
        SUM(ol.Quantity) AS UnitsOrdered,
        SUM(COALESCE(lr.UnitsReturned, 0)) AS UnitsReturned
    FROM dbo.Orders AS o
    INNER JOIN dbo.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    LEFT JOIN LineReturns AS lr
        ON lr.OrderId = ol.OrderId
        AND lr.LineNumber = ol.LineNumber
    WHERE o.Status = 'Completed'
    GROUP BY ol.ProductId
)
SELECT
    pt.ProductId,
    pt.UnitsOrdered,
    pt.UnitsReturned,
    CAST(ROUND(100.0 * pt.UnitsReturned / pt.UnitsOrdered, 1) AS decimal(5,1)) AS ReturnRatePct
FROM ProductTotals AS pt
WHERE 100.0 * pt.UnitsReturned > 12 * pt.UnitsOrdered
ORDER BY
    ReturnRatePct DESC,
    pt.ProductId;
```

The 12 percent cutoff is applied to the unrounded rate.

### payment-method-share: pass

Card accounts for the largest share of money paid at 40.2%, followed by Gift card at 21.3%, PayPal at 19.7% and Cash at 18.8%.

```sql
SELECT
    p.Method,
    CAST(100.0 * CAST(SUM(p.Amount) AS decimal(19,4))
        / SUM(CAST(SUM(p.Amount) AS decimal(19,4))) OVER () AS decimal(5,1)) AS PctOfTotalPaid
FROM dbo.Payments AS p
GROUP BY p.Method
ORDER BY PctOfTotalPaid DESC, p.Method;
```

### customers-per-store: pass

```sql
SELECT
    s.StoreName,
    COUNT(DISTINCT o.OrderId) AS OrderCount,
    COUNT(DISTINCT o.CustomerId) AS CustomerCount,
    COUNT(DISTINCT ol.ProductId) AS ProductCount
FROM dbo.Stores AS s
INNER JOIN dbo.Orders AS o
    ON o.StoreId = s.StoreId
LEFT JOIN dbo.OrderLines AS ol
    ON ol.OrderId = o.OrderId
GROUP BY
    s.StoreId,
    s.StoreName
ORDER BY s.StoreName;
```

All order statuses are counted; the 693 orders with no store (`StoreId` is NULL) belong to no store, so they are not shown.

### frequent-cancellers: pass

14 customers have cancelled at least 6 orders, led by customer 2 with 13.

```sql
SELECT
    o.CustomerId,
    COUNT(*) AS CancelledOrders
FROM dbo.Orders AS o
WHERE o.Status = 'Cancelled'
GROUP BY o.CustomerId
HAVING COUNT(*) >= 6
ORDER BY CancelledOrders DESC, o.CustomerId;
```

### email-coverage-by-tier: pass

```sql
SELECT
    c.Tier,
    COUNT(*) AS Customers,
    COUNT(c.Email) AS WithEmail,
    CAST(100.0 * (COUNT(*) - COUNT(c.Email)) / COUNT(*) AS decimal(5,1)) AS PctWithoutEmail
FROM dbo.Customers AS c
GROUP BY c.Tier
ORDER BY c.Tier;
```

### pricey-categories: pass

Five categories are above the overall average of 79.02: Bedroom, Computers, Cookware, Tents and Headphones.

```sql
SELECT
    c.CategoryName,
    CAST(ROUND(AVG(p.ListPrice), 2) AS decimal(10,2)) AS AvgListPrice
FROM dbo.Products AS p
INNER JOIN dbo.Categories AS c
    ON c.CategoryId = p.CategoryId
WHERE p.RetiredOn IS NULL
GROUP BY c.CategoryId, c.CategoryName
HAVING AVG(p.ListPrice) > (
    SELECT AVG(p2.ListPrice)
    FROM dbo.Products AS p2
    WHERE p2.RetiredOn IS NULL
)
ORDER BY AvgListPrice DESC;
```

Each product counts only toward its directly assigned category, so subcategory products are not rolled up into parent categories.

### every-quarter-of-2024: pass

45 customers placed at least one completed order in every quarter of 2024.

```sql
SELECT o.CustomerId
FROM dbo.Orders AS o
WHERE o.Status = 'Completed'
    AND o.PlacedAt >= '20240101'
    AND o.PlacedAt < '20250101'
GROUP BY o.CustomerId
HAVING COUNT(DISTINCT DATEPART(QUARTER, o.PlacedAt)) = 4
ORDER BY o.CustomerId;
```

### deepest-price-cuts: pass

76 products have been sold below 66 percent of their current list price.

```sql
SELECT
    p.ProductId,
    MIN(ol.UnitPrice) AS LowestUnitPrice
FROM dbo.Products AS p
INNER JOIN dbo.OrderLines AS ol
    ON ol.ProductId = p.ProductId
GROUP BY
    p.ProductId,
    p.ListPrice
HAVING MIN(ol.UnitPrice) < 0.66 * p.ListPrice
ORDER BY p.ProductId;
```

This counts every order line, including those on cancelled orders; excluding cancelled orders leaves 73 products.

### discount-bands: pass

```sql
SELECT
    b.DiscountBand,
    COUNT(*) AS LineCount,
    SUM(ol.Quantity) AS Units
FROM dbo.OrderLines AS ol
CROSS APPLY (
    SELECT CASE
        WHEN ol.DiscountPct = 0 THEN 'None'
        WHEN ol.DiscountPct BETWEEN 1 AND 10 THEN 'Small'
        WHEN ol.DiscountPct > 10 THEN 'Large'
    END AS DiscountBand
) AS b
GROUP BY b.DiscountBand
ORDER BY LineCount DESC;
```

### median-order-value: pass

The median net value of completed orders is **296.96**.

```sql
WITH OrderValues AS (
    SELECT
        o.OrderId,
        SUM(CAST(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0 AS decimal(19,4))) AS OrderValue
    FROM dbo.Orders AS o
    INNER JOIN dbo.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'completed'
    GROUP BY o.OrderId
),
Ranked AS (
    SELECT
        OrderValue,
        ROW_NUMBER() OVER (ORDER BY OrderValue, OrderId) AS RowNum,
        COUNT(*) OVER () AS OrderCount
    FROM OrderValues
)
SELECT CAST(ROUND(AVG(OrderValue), 2) AS decimal(19,2)) AS MedianOrderValue
FROM Ranked
WHERE RowNum IN ((OrderCount + 1) / 2, (OrderCount + 2) / 2);
```

### rating-grid: pass

```sql
SELECT
    b.BrandName,
    COUNT(CASE WHEN r.Rating = 1 THEN 1 END) AS Stars1,
    COUNT(CASE WHEN r.Rating = 2 THEN 1 END) AS Stars2,
    COUNT(CASE WHEN r.Rating = 3 THEN 1 END) AS Stars3,
    COUNT(CASE WHEN r.Rating = 4 THEN 1 END) AS Stars4,
    COUNT(CASE WHEN r.Rating = 5 THEN 1 END) AS Stars5
FROM dbo.Brands AS b
LEFT JOIN dbo.Products AS p
    ON p.BrandId = b.BrandId
LEFT JOIN dbo.Reviews AS r
    ON r.ProductId = p.ProductId
GROUP BY
    b.BrandId,
    b.BrandName
ORDER BY b.BrandName;
```

100 of the 900 reviews are for products with no brand, so they are not counted in this grid.

### priciest-per-category: pass

```sql
WITH Ranked AS (
    SELECT
        c.CategoryId,
        c.CategoryName,
        p.ProductName,
        p.ListPrice,
        DENSE_RANK() OVER (PARTITION BY c.CategoryId ORDER BY p.ListPrice DESC) AS PriceRank
    FROM dbo.Categories AS c
    INNER JOIN dbo.Products AS p
        ON p.CategoryId = c.CategoryId
)
SELECT
    CategoryName,
    ProductName,
    ListPrice
FROM Ranked
WHERE PriceRank = 1
ORDER BY
    CategoryName,
    CategoryId,
    ProductName;
```

Each product counts only toward its directly assigned category, so Home, Electronics, Outdoor and Gift Cards, which have no products of their own, do not appear; retired products are included.

### third-highest-price: pass

Ten products share the third-highest list price, 99.99.

```sql
WITH Ranked AS (
    SELECT
        p.ProductId,
        p.ListPrice,
        DENSE_RANK() OVER (ORDER BY p.ListPrice DESC) AS PriceRank
    FROM dbo.Products AS p
)
SELECT
    r.ProductId,
    r.ListPrice
FROM Ranked AS r
WHERE r.PriceRank = 3
ORDER BY r.ProductId;
```

Retired products are included in the ranking.

### top-three-customers-per-tier: pass

The top customers by tier, in order, are 22, 8 and 38 for Basic; 3, 1 and 4 for Plus; and 2, 40 and 7 for Pro.

```sql
WITH CustomerRevenue AS (
    SELECT
        c.Tier,
        c.CustomerId,
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS Revenue
    FROM dbo.Customers AS c
    INNER JOIN dbo.Orders AS o
        ON o.CustomerId = c.CustomerId
    INNER JOIN dbo.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY
        c.Tier,
        c.CustomerId
),
Ranked AS (
    SELECT
        Tier,
        RANK() OVER (PARTITION BY Tier ORDER BY Revenue DESC) AS Place,
        CustomerId,
        Revenue
    FROM CustomerRevenue
)
SELECT
    Tier,
    Place,
    CustomerId,
    CAST(ROUND(Revenue, 2) AS decimal(19,2)) AS Revenue
FROM Ranked
WHERE Place <= 3
ORDER BY
    Tier,
    Place,
    CustomerId;
```

Returned items are not subtracted, since your definition of net covers only the discount.

### most-five-star-reviews: pass

Products 21 and 28 are tied for first, with 9 five-star reviews each.

```sql
SELECT TOP (1) WITH TIES
    r.ProductId,
    COUNT(*) AS FiveStarReviews
FROM dbo.Reviews AS r
WHERE r.Rating = 5
GROUP BY r.ProductId
ORDER BY COUNT(*) DESC;
```

### second-order: pass

```sql
WITH RankedOrders AS (
    SELECT
        o.CustomerId,
        o.OrderId,
        o.PlacedAt,
        ROW_NUMBER() OVER (
            PARTITION BY o.CustomerId
            ORDER BY o.PlacedAt, o.OrderId
        ) AS OrderSeq
    FROM dbo.Orders AS o
)
SELECT
    r.CustomerId,
    r.OrderId,
    r.PlacedAt
FROM RankedOrders AS r
WHERE r.OrderSeq = 2
ORDER BY r.CustomerId;
```

### latest-review-per-product: pass

```sql
WITH RankedReviews AS (
    SELECT
        r.ProductId,
        r.ReviewId,
        r.Rating,
        ROW_NUMBER() OVER (
            PARTITION BY r.ProductId
            ORDER BY r.PostedAt DESC, r.ReviewId DESC
        ) AS rn
    FROM dbo.Reviews AS r
)
SELECT
    ProductId,
    ReviewId,
    Rating
FROM RankedReviews
WHERE rn = 1
ORDER BY ProductId;
```

### brands-ranked-by-size: pass

```sql
SELECT
    b.BrandName,
    COUNT(p.ProductId) AS ProductCount,
    DENSE_RANK() OVER (ORDER BY COUNT(p.ProductId) DESC) AS Place
FROM dbo.Brands AS b
LEFT JOIN dbo.Products AS p
    ON p.BrandId = b.BrandId
GROUP BY b.BrandId, b.BrandName
ORDER BY Place, b.BrandName;
```

Retired products are included in the counts.

### best-seller-each-month: pass

```sql
WITH MonthlySales AS (
    SELECT
        CONVERT(char(7), o.PlacedAt, 120) AS [Month],
        ol.ProductId,
        SUM(ol.Quantity) AS Units
    FROM dbo.Orders AS o
    INNER JOIN dbo.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
        AND o.PlacedAt >= '20250101'
        AND o.PlacedAt < '20260101'
    GROUP BY
        CONVERT(char(7), o.PlacedAt, 120),
        ol.ProductId
),
Ranked AS (
    SELECT
        [Month],
        ProductId,
        Units,
        RANK() OVER (PARTITION BY [Month] ORDER BY Units DESC) AS SalesRank
    FROM MonthlySales
)
SELECT
    [Month],
    ProductId,
    Units
FROM Ranked
WHERE SalesRank = 1
ORDER BY
    [Month],
    ProductId;
```

Only January to June 2025 appear because the order data ends on 2025-06-30; units are gross, with returns not subtracted.

### store-rank-change: pass

```sql
WITH StoreRevenue AS (
    SELECT
        o.StoreId,
        YEAR(o.PlacedAt) AS SalesYear,
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS NetRevenue
    FROM dbo.Orders AS o
    INNER JOIN dbo.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
        AND o.StoreId IS NOT NULL
        AND (
            (o.PlacedAt >= '20240101' AND o.PlacedAt < '20240701')
            OR (o.PlacedAt >= '20250101' AND o.PlacedAt < '20250701')
        )
    GROUP BY
        o.StoreId,
        YEAR(o.PlacedAt)
),
Ranked AS (
    SELECT
        StoreId,
        SalesYear,
        RANK() OVER (PARTITION BY SalesYear ORDER BY NetRevenue DESC) AS Place
    FROM StoreRevenue
)
SELECT
    s.StoreName,
    r24.Place AS Place2024,
    r25.Place AS Place2025
FROM Ranked AS r24
INNER JOIN Ranked AS r25
    ON r25.StoreId = r24.StoreId
    AND r25.SalesYear = 2025
INNER JOIN dbo.Stores AS s
    ON s.StoreId = r24.StoreId
WHERE r24.SalesYear = 2024
ORDER BY
    r25.Place,
    s.StoreName;
```

Assumes orders with no `StoreId` are the online orders; returns are not deducted from revenue.

### not-brand-norvik: pass

81 products are not made by Norvik, including those with no brand.

```sql
SELECT COUNT(*) AS ProductCount
FROM dbo.Products AS p
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Brands AS b
    WHERE b.BrandId = p.BrandId
        AND b.BrandName = N'Norvik'
);
```

### no-referral-links: pass

```sql
SELECT c.CustomerId
FROM dbo.Customers AS c
WHERE c.ReferredBy IS NULL
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.Customers AS r
        WHERE r.ReferredBy = c.CustomerId
    )
ORDER BY c.CustomerId;
```

### delivery-summary: pass

There are 2,067 shipments, 347 of them have no delivery time yet, and delivered ones took 88.5 hours on average.

```sql
SELECT
    COUNT(*) AS ShipmentCount,
    COUNT(*) - COUNT(s.DeliveredAt) AS UndeliveredCount,
    CAST(ROUND(AVG(CAST(DATEDIFF(HOUR, s.ShippedAt, s.DeliveredAt) AS decimal(19, 4))), 1) AS decimal(10, 1)) AS AvgDeliveryHours
FROM dbo.Shipments AS s;
```

`DATEDIFF(HOUR, ...)` counts hour boundaries crossed, so a single shipment's hours can differ from its true elapsed time by up to one hour.

### stores-nulls-last: pass

```sql
SELECT
    s.StoreName,
    s.City
FROM dbo.Stores AS s
ORDER BY
    CASE WHEN s.City IS NULL THEN 1 ELSE 0 END,
    s.City,
    s.StoreName;
```

### active-members-on-a-day: pass

**154** different customers had an active membership on June 30, 2024.

```sql
SELECT COUNT(DISTINCT m.CustomerId) AS ActiveCustomers
FROM dbo.Memberships AS m
WHERE m.StartDate <= '20240630'
    AND (m.EndDate >= '20240630' OR m.EndDate IS NULL);
```

### original-posts-per-month: pass

```sql
SELECT
    CONVERT(char(7), p.PostedAt, 126) AS [Month],
    SUM(CASE WHEN p.ReplyTo IS NULL AND p.RepostOf IS NULL THEN 1 ELSE 0 END) AS OriginalPosts,
    SUM(CASE WHEN p.ReplyTo IS NOT NULL THEN 1 ELSE 0 END) AS Replies,
    SUM(CASE WHEN p.RepostOf IS NOT NULL THEN 1 ELSE 0 END) AS Reposts
FROM dbo.Posts AS p
GROUP BY CONVERT(char(7), p.PostedAt, 126)
ORDER BY [Month];
```

### customers-without-reviews-or-orders: pass

Only one customer, CustomerId 266, has neither placed an order nor written a review.

```sql
SELECT
    c.CustomerId,
    COALESCE(c.Email, N'none') AS Email
FROM dbo.Customers AS c
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Orders AS o
    WHERE o.CustomerId = c.CustomerId
)
AND NOT EXISTS (
    SELECT 1
    FROM dbo.Reviews AS r
    WHERE r.CustomerId = c.CustomerId
)
ORDER BY c.CustomerId;
```

Orders of any status count as placed, including any that were later cancelled.

### replies-to-self: pass

Customers wrote 4 replies to their own posts and 190 to other people's.

```sql
SELECT
    COUNT(CASE WHEN r.CustomerId = p.CustomerId THEN 1 END) AS own,
    COUNT(CASE WHEN r.CustomerId <> p.CustomerId THEN 1 END) AS others
FROM dbo.Posts AS r
INNER JOIN dbo.Posts AS p
    ON p.PostId = r.ReplyTo;
```

### june-orders-by-status: pass

140 orders were placed in June 2025: 94 Completed, 26 Cancelled, 13 Pending and 7 Shipped.

```sql
SELECT
    o.Status,
    COUNT(*) AS OrderCount
FROM dbo.Orders AS o
WHERE o.PlacedAt >= '20250601'
    AND o.PlacedAt < '20250701'
GROUP BY o.Status
ORDER BY o.Status;
```

### month-over-month-growth: pass

```sql
WITH MonthlyRevenue AS (
    SELECT
        DATEFROMPARTS(YEAR(o.PlacedAt), MONTH(o.PlacedAt), 1) AS MonthStart,
        CAST(SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS decimal(19,4)) AS NetRevenue
    FROM dbo.Orders AS o
    INNER JOIN dbo.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
        AND o.PlacedAt >= '20240101'
        AND o.PlacedAt < '20250101'
    GROUP BY DATEFROMPARTS(YEAR(o.PlacedAt), MONTH(o.PlacedAt), 1)
),
WithPrevious AS (
    SELECT
        MonthStart,
        NetRevenue,
        LAG(NetRevenue) OVER (ORDER BY MonthStart) AS PrevRevenue
    FROM MonthlyRevenue
)
SELECT
    CONVERT(char(7), MonthStart, 126) AS [Month],
    CAST(ROUND(NetRevenue, 2) AS decimal(19,2)) AS NetRevenue,
    CAST(ROUND(100.0 * (NetRevenue - PrevRevenue) / NULLIF(PrevRevenue, 0), 1) AS decimal(9,1)) AS PctChange
FROM WithPrevious
ORDER BY MonthStart;
```

Months are based on the order date (`PlacedAt`), and returns are not subtracted from revenue.

### days-without-orders: pass

The Harbor store got no orders on 20 days in March 2025: March 1–3, 5, 7–11, 13, 14, 16, 17, 19, 20, 24, 27, 28, 30 and 31.

```sql
SELECT d.OrderDate
FROM (
    SELECT DATEADD(DAY, value, CAST('20250301' AS date)) AS OrderDate
    FROM GENERATE_SERIES(0, 30)
) AS d
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Orders AS o
    INNER JOIN dbo.Stores AS s
        ON s.StoreId = o.StoreId
    WHERE s.StoreName = N'Harbor'
        AND o.PlacedAt >= d.OrderDate
        AND o.PlacedAt < DATEADD(DAY, 1, d.OrderDate)
)
ORDER BY d.OrderDate;
```

Cancelled orders count as orders here, so March 12, 21, 25 and 26, which had only cancelled orders, are not listed.

### ordered-before-joining: pass

88 customers placed their first order before the day they joined.

```sql
SELECT
    c.CustomerId,
    c.JoinedOn,
    CAST(MIN(o.PlacedAt) AS date) AS FirstOrderDate
FROM dbo.Customers AS c
INNER JOIN dbo.Orders AS o
    ON o.CustomerId = c.CustomerId
GROUP BY
    c.CustomerId,
    c.JoinedOn
HAVING CAST(MIN(o.PlacedAt) AS date) < c.JoinedOn
ORDER BY c.CustomerId;
```

Orders of every status count, including cancelled ones.

### slow-first-shipment: pass

**448** completed orders had their first shipment more than 5 calendar days after the day they were placed.

```sql
SELECT COUNT(*) AS SlowFirstShipmentOrders
FROM dbo.Orders AS o
INNER JOIN (
    SELECT OrderId, MIN(ShippedAt) AS FirstShippedAt
    FROM dbo.Shipments
    GROUP BY OrderId
) AS s
    ON s.OrderId = o.OrderId
WHERE o.Status = 'Completed'
    AND DATEDIFF(DAY, o.PlacedAt, s.FirstShippedAt) > 5;
```

Completed orders with no shipment record are not counted.

### orders-by-weekday: pass

Monday had the most orders (373) and Sunday the fewest (305), counting orders of every status.

```sql
SELECT
    d.DayName,
    COUNT(o.OrderId) AS OrderCount
FROM (VALUES
    (0, 'Monday'),
    (1, 'Tuesday'),
    (2, 'Wednesday'),
    (3, 'Thursday'),
    (4, 'Friday'),
    (5, 'Saturday'),
    (6, 'Sunday')
) AS d (DayNumber, DayName)
LEFT JOIN dbo.Orders AS o
    ON DATEDIFF(DAY, '19000101', o.PlacedAt) % 7 = d.DayNumber
GROUP BY
    d.DayNumber,
    d.DayName
ORDER BY d.DayNumber;
```

### may-to-june-retention: pass

Of the 101 customers who ordered in May 2025, 53 also ordered in June 2025, which is 52.5%.

```sql
WITH MayCustomers AS (
    SELECT DISTINCT o.CustomerId
    FROM dbo.Orders AS o
    WHERE o.PlacedAt >= '20250501'
      AND o.PlacedAt < '20250601'
),
JuneCustomers AS (
    SELECT DISTINCT o.CustomerId
    FROM dbo.Orders AS o
    WHERE o.PlacedAt >= '20250601'
      AND o.PlacedAt < '20250701'
)
SELECT
    COUNT(*) AS MayCustomers,
    COUNT(j.CustomerId) AS ReturnedInJune,
    CAST(ROUND(100.0 * COUNT(j.CustomerId) / NULLIF(COUNT(*), 0), 1) AS decimal(5,1)) AS ReturnedPct
FROM MayCustomers AS m
LEFT JOIN JuneCustomers AS j
    ON j.CustomerId = m.CustomerId;
```

This counts orders of every status, including cancelled ones, because you asked for "any order".

### last-day-of-month: pass

**163** orders were placed on the last calendar day of a month, counting orders of every status.

```sql
SELECT COUNT(*) AS OrderCount
FROM dbo.Orders AS o
WHERE CAST(o.PlacedAt AS date) = EOMONTH(o.PlacedAt);
```

### running-total-per-year: pass

```sql
WITH Monthly AS (
    SELECT
        YEAR(o.PlacedAt) AS OrderYear,
        MONTH(o.PlacedAt) AS OrderMonth,
        CAST(SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS decimal(19,4)) AS NetRevenue
    FROM dbo.Orders AS o
    INNER JOIN dbo.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY YEAR(o.PlacedAt), MONTH(o.PlacedAt)
)
SELECT
    OrderYear AS [Year],
    OrderMonth AS [Month],
    CAST(ROUND(NetRevenue, 2) AS decimal(19,2)) AS Revenue,
    CAST(ROUND(SUM(NetRevenue) OVER (
        PARTITION BY OrderYear
        ORDER BY OrderMonth
        ROWS UNBOUNDED PRECEDING
    ), 2) AS decimal(19,2)) AS RunningTotal
FROM Monthly
ORDER BY OrderYear, OrderMonth;
```

Months are based on the order date (`PlacedAt`), returns are not deducted, and the running total sums unrounded revenue, so it can differ by a cent from adding up the rounded months.

### three-month-average: pass

```sql
WITH Bounds AS (
    SELECT
        DATETRUNC(MONTH, MIN(PlacedAt)) AS FirstMonth,
        DATETRUNC(MONTH, MAX(PlacedAt)) AS LastMonth
    FROM dbo.Orders
    WHERE Status = 'Completed'
),
Months AS (
    SELECT DATEADD(MONTH, s.value, b.FirstMonth) AS MonthStart
    FROM Bounds AS b
    CROSS APPLY GENERATE_SERIES(0, DATEDIFF(MONTH, b.FirstMonth, b.LastMonth)) AS s
),
Monthly AS (
    SELECT
        m.MonthStart,
        COUNT(o.OrderId) AS CompletedOrders
    FROM Months AS m
    LEFT JOIN dbo.Orders AS o
        ON o.PlacedAt >= m.MonthStart
        AND o.PlacedAt < DATEADD(MONTH, 1, m.MonthStart)
        AND o.Status = 'Completed'
    GROUP BY m.MonthStart
)
SELECT
    CONVERT(char(7), MonthStart, 126) AS [Month],
    CompletedOrders,
    CASE
        WHEN ROW_NUMBER() OVER (ORDER BY MonthStart) >= 3
        THEN CAST(ROUND(AVG(CAST(CompletedOrders AS decimal(19, 4))) OVER (
            ORDER BY MonthStart
            ROWS BETWEEN 2 PRECEDING AND CURRENT ROW
        ), 2) AS decimal(19, 2))
    END AS ThreeMonthAvg
FROM Monthly
ORDER BY MonthStart;
```

Months are based on `PlacedAt`, and a month with no completed orders would count as 0 in the average (there are none in the current data).

### price-on-order-day: pass

```sql
SELECT
    ol.OrderId,
    ol.LineNumber,
    ph.Price
FROM dbo.Orders AS o
INNER JOIN dbo.OrderLines AS ol
    ON ol.OrderId = o.OrderId
OUTER APPLY (
    SELECT TOP (1) h.Price
    FROM dbo.PriceHistory AS h
    WHERE h.ProductId = ol.ProductId
        AND h.EffectiveFrom <= CAST(o.PlacedAt AS date)
    ORDER BY h.EffectiveFrom DESC
) AS ph
WHERE o.Status = 'Completed'
    AND o.PlacedAt >= '2025-06-01'
    AND o.PlacedAt < '2025-07-01'
ORDER BY ol.OrderId, ol.LineNumber;
```

A price that took effect on the order date itself counts as in effect. A line with no price in effect yet would show NULL, but none do in June 2025.

### biggest-price-rise: pass

Seven products had a price increase of more than 30 percent from one price to the next, each of them once.

```sql
WITH PriceChanges AS (
    SELECT
        ph.ProductId,
        ph.EffectiveFrom,
        LAG(ph.Price) OVER (PARTITION BY ph.ProductId ORDER BY ph.EffectiveFrom) AS OldPrice,
        ph.Price AS NewPrice
    FROM dbo.PriceHistory AS ph
)
SELECT
    pc.ProductId,
    pc.EffectiveFrom,
    pc.OldPrice,
    pc.NewPrice
FROM PriceChanges AS pc
WHERE pc.NewPrice > pc.OldPrice * 1.30
ORDER BY
    pc.ProductId,
    pc.EffectiveFrom;
```

### longest-silence: pass

31 customers went more than 250 days between two consecutive orders; the longest gap is 483 days (customer 199).

```sql
WITH OrderGaps AS (
    SELECT
        o.CustomerId,
        DATEDIFF(
            DAY,
            LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt, o.OrderId),
            o.PlacedAt
        ) AS GapDays
    FROM dbo.Orders AS o
)
SELECT
    g.CustomerId,
    MAX(g.GapDays) AS LongestGapDays
FROM OrderGaps AS g
GROUP BY g.CustomerId
HAVING MAX(g.GapDays) > 250
ORDER BY LongestGapDays DESC, g.CustomerId;
```

Days are counted between calendar dates, ignoring time of day. The time since a customer's last order is not counted as a gap.

### monthly-streaks: pass

16 customers ordered in 8 or more consecutive calendar months; the longest streak is 18 months (customer 3).

```sql
WITH OrderMonths AS (
    SELECT DISTINCT
        o.CustomerId,
        DATEDIFF(MONTH, '19000101', o.PlacedAt) AS MonthNo
    FROM dbo.Orders AS o
),
Grouped AS (
    SELECT
        om.CustomerId,
        om.MonthNo - ROW_NUMBER() OVER (PARTITION BY om.CustomerId ORDER BY om.MonthNo) AS StreakId
    FROM OrderMonths AS om
),
Streaks AS (
    SELECT
        g.CustomerId,
        COUNT(*) AS StreakMonths
    FROM Grouped AS g
    GROUP BY
        g.CustomerId,
        g.StreakId
)
SELECT
    s.CustomerId,
    MAX(s.StreakMonths) AS LongestStreakMonths
FROM Streaks AS s
GROUP BY s.CustomerId
HAVING MAX(s.StreakMonths) >= 8
ORDER BY
    LongestStreakMonths DESC,
    s.CustomerId;
```

### membership-gaps: pass

```sql
WITH Ordered AS (
    SELECT
        m.CustomerId,
        m.EndDate,
        LEAD(m.StartDate) OVER (PARTITION BY m.CustomerId ORDER BY m.StartDate) AS NextStartDate
    FROM dbo.Memberships AS m
)
SELECT
    o.CustomerId,
    o.EndDate,
    o.NextStartDate
FROM Ordered AS o
WHERE DATEDIFF(DAY, o.EndDate, o.NextStartDate) > 60
ORDER BY
    o.CustomerId,
    o.EndDate;
```

The gap is counted as start date minus end date, and a customer appears once per qualifying gap. If you count only the full days in between, change `> 60` to `> 61`, which drops one row (customer 185).

### second-purchase-within-90-days: pass

```sql
WITH OrderedOrders AS (
    SELECT
        o.CustomerId,
        CAST(o.PlacedAt AS date) AS OrderDate,
        ROW_NUMBER() OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt, o.OrderId) AS OrderSeq
    FROM dbo.Orders AS o
),
FirstOrders AS (
    SELECT
        f.CustomerId,
        DATEPART(QUARTER, f.OrderDate) AS FirstQuarter,
        CASE WHEN s.OrderDate <= DATEADD(DAY, 90, f.OrderDate) THEN 1 ELSE 0 END AS OrderedAgain
    FROM OrderedOrders AS f
    LEFT JOIN OrderedOrders AS s
        ON s.CustomerId = f.CustomerId
        AND s.OrderSeq = 2
    WHERE f.OrderSeq = 1
        AND f.OrderDate >= '20240101'
        AND f.OrderDate < '20250101'
)
SELECT
    q.Quarter,
    COUNT(fo.CustomerId) AS NewCustomers,
    COALESCE(SUM(fo.OrderedAgain), 0) AS OrderedAgainWithin90Days
FROM (VALUES (1), (2), (3), (4)) AS q (Quarter)
LEFT JOIN FirstOrders AS fo
    ON fo.FirstQuarter = q.Quarter
GROUP BY q.Quarter
ORDER BY q.Quarter;
```

"First order" means the customer's first order ever, regardless of status; the data has no orders before 2024, so this matches their first order within 2024.

### revenue-concentration: pass

The top 10 customers account for **17.0%** of net revenue from completed orders.

```sql
WITH CustomerRevenue AS (
    SELECT
        o.CustomerId,
        CAST(SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS decimal(19,4)) AS NetRevenue
    FROM dbo.Orders AS o
    INNER JOIN dbo.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY o.CustomerId
),
Ranked AS (
    SELECT
        NetRevenue,
        ROW_NUMBER() OVER (ORDER BY NetRevenue DESC, CustomerId) AS RevenueRank
    FROM CustomerRevenue
)
SELECT
    CAST(ROUND(
        100.0 * CAST(SUM(CASE WHEN RevenueRank <= 10 THEN NetRevenue ELSE 0 END) AS decimal(19,4))
        / NULLIF(CAST(SUM(NetRevenue) AS decimal(19,4)), 0)
    , 1) AS decimal(5,1)) AS Top10RevenueSharePct
FROM Ranked;
```

Returned items are not deducted, since your net amount definition covers only quantity, price and discount.

### category-tree: pass

```sql
WITH CategoryTree AS (
    SELECT
        c.CategoryId,
        c.CategoryName,
        c.CategoryName AS TopLevelCategory,
        1 AS CategoryLevel
    FROM dbo.Categories AS c
    WHERE c.ParentCategoryId IS NULL
    UNION ALL
    SELECT
        c.CategoryId,
        c.CategoryName,
        t.TopLevelCategory,
        t.CategoryLevel + 1
    FROM dbo.Categories AS c
    INNER JOIN CategoryTree AS t
        ON t.CategoryId = c.ParentCategoryId
)
SELECT
    CategoryName,
    TopLevelCategory,
    CategoryLevel
FROM CategoryTree
ORDER BY TopLevelCategory, CategoryLevel, CategoryName
OPTION (MAXRECURSION 0);
```

### revenue-by-top-category: pass

```sql
WITH CategoryTree AS (
    SELECT
        c.CategoryId,
        c.CategoryId AS RootId
    FROM dbo.Categories AS c
    WHERE c.ParentCategoryId IS NULL
    UNION ALL
    SELECT
        c.CategoryId,
        ct.RootId
    FROM dbo.Categories AS c
    INNER JOIN CategoryTree AS ct
        ON ct.CategoryId = c.ParentCategoryId
),
RootRevenue AS (
    SELECT
        ct.RootId,
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS Revenue
    FROM CategoryTree AS ct
    INNER JOIN dbo.Products AS p
        ON p.CategoryId = ct.CategoryId
    INNER JOIN dbo.OrderLines AS ol
        ON ol.ProductId = p.ProductId
    INNER JOIN dbo.Orders AS o
        ON o.OrderId = ol.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY ct.RootId
)
SELECT
    c.CategoryName,
    CAST(ROUND(COALESCE(rr.Revenue, 0), 2) AS decimal(19, 2)) AS Revenue
FROM dbo.Categories AS c
LEFT JOIN RootRevenue AS rr
    ON rr.RootId = c.CategoryId
WHERE c.ParentCategoryId IS NULL
ORDER BY Revenue DESC, c.CategoryName;
```

Returned items are not deducted, since your definition of net covers only the discount.

### referral-network: pass

Customer 8 brought in 4 customers at step 1, and the chain ends there because none of those 4 has referred anyone.

```sql
WITH ReferralChain AS (
    SELECT
        c.CustomerId,
        1 AS Step,
        CAST(CONCAT('/8/', c.CustomerId, '/') AS varchar(max)) AS Path
    FROM dbo.Customers AS c
    WHERE c.ReferredBy = 8
        AND c.CustomerId <> 8
    UNION ALL
    SELECT
        c.CustomerId,
        rc.Step + 1,
        CAST(CONCAT(rc.Path, c.CustomerId, '/') AS varchar(max))
    FROM ReferralChain AS rc
    INNER JOIN dbo.Customers AS c
        ON c.ReferredBy = rc.CustomerId
    WHERE rc.Path NOT LIKE CONCAT('%/', c.CustomerId, '/%')
)
SELECT
    Step,
    COUNT(*) AS CustomerCount
FROM ReferralChain
GROUP BY Step
ORDER BY Step
OPTION (MAXRECURSION 0);
```

### longest-reply-chains: pass

The longest reply chain reaches depth 3, and 12 posts are at that depth.

```sql
WITH Chain AS (
    SELECT
        p.PostId,
        0 AS Depth
    FROM dbo.Posts AS p
    WHERE p.ReplyTo IS NULL
    UNION ALL
    SELECT
        r.PostId,
        c.Depth + 1
    FROM dbo.Posts AS r
    INNER JOIN Chain AS c
        ON r.ReplyTo = c.PostId
)
SELECT TOP (1)
    Depth AS GreatestDepth,
    COUNT(*) AS PostCount
FROM Chain
GROUP BY Depth
ORDER BY Depth DESC
OPTION (MAXRECURSION 0);
```

### category-path: pass

```sql
WITH CategoryPaths AS (
    SELECT
        c.CategoryId,
        CAST(c.CategoryName AS nvarchar(4000)) AS CategoryPath
    FROM dbo.Categories AS c
    WHERE c.ParentCategoryId IS NULL
    UNION ALL
    SELECT
        c.CategoryId,
        CAST(cp.CategoryPath + N' > ' + c.CategoryName AS nvarchar(4000))
    FROM dbo.Categories AS c
    INNER JOIN CategoryPaths AS cp
        ON cp.CategoryId = c.ParentCategoryId
)
SELECT cp.CategoryPath
FROM CategoryPaths AS cp
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Categories AS child
    WHERE child.ParentCategoryId = cp.CategoryId
)
ORDER BY cp.CategoryPath;
```

Top-level categories with nothing inside them, such as Gift Cards, are included as a single-name path.

### fix-inflated-revenue: pass

The totals were too high because an order paid more than once with the same method had all its lines counted once per payment. This version totals each order first, then joins it to its distinct payment methods.

```sql
WITH OrderRevenue AS (
    SELECT
        o.OrderId,
        SUM(l.Quantity * l.UnitPrice * (100 - l.DiscountPct) / 100.0) AS NetRevenue
    FROM dbo.Orders o
    JOIN dbo.OrderLines l ON l.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY o.OrderId
),
OrderMethods AS (
    SELECT DISTINCT
        p.OrderId,
        p.Method
    FROM dbo.Payments p
)
SELECT
    m.Method,
    ROUND(SUM(r.NetRevenue), 2) AS Revenue
FROM OrderRevenue r
JOIN OrderMethods m ON m.OrderId = r.OrderId
GROUP BY m.Method
```

An order paid with two different methods counts in full under each, as you asked, so the rows can add up to more than total revenue.

### fix-empty-not-in: pass

`ReferredBy` is NULL for customers nobody referred (150 of 300 rows), and `NOT IN` never evaluates to true when the subquery's list contains a NULL. Each comparison comes out as false or unknown, so every row is filtered out. `NOT EXISTS` isn't affected by the NULLs and correctly returns 247 customers.

```sql
SELECT c.CustomerId, c.FullName
FROM dbo.Customers AS c
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Customers AS r
    WHERE r.ReferredBy = c.CustomerId
)
```

### fix-missing-last-day: pass

`PlacedAt` includes a time, so `'2025-03-31'` means midnight at the start of March 31, and almost all of that day's orders were left out. The original query returns 126; the corrected one returns 133, so 7 orders were missing.

```sql
SELECT COUNT(*) AS MarchOrders
FROM dbo.Orders
WHERE PlacedAt >= '2025-03-01'
    AND PlacedAt < '2025-04-01'
```

### fix-whole-number-average: pass

`Rating` is an `int`, so `AVG` does integer arithmetic and drops the decimals. Convert it to decimal before averaging, then round the result to 2 places.

```sql
SELECT ProductId, CAST(AVG(CAST(Rating AS decimal(10,4))) AS decimal(10,2)) AS AvgRating
FROM dbo.Reviews
GROUP BY ProductId
```

### fix-group-by-error: pass

`OrderId` is neither in the `GROUP BY` nor inside an aggregate, so SQL Server can't tell which order's ID to return for each customer. Adding it to the `GROUP BY` would return every order, so rank each customer's orders and keep the first instead.

```sql
WITH Ranked AS (
    SELECT
        CustomerId,
        OrderId,
        PlacedAt,
        ROW_NUMBER() OVER (
            PARTITION BY CustomerId
            ORDER BY PlacedAt DESC, OrderId DESC
        ) AS rn
    FROM dbo.Orders
)
SELECT
    CustomerId,
    OrderId,
    PlacedAt
FROM Ranked
WHERE rn = 1
ORDER BY CustomerId;
```

Customers with no orders are not listed, and orders of every status are counted.

### fix-zero-counts: pass

`COUNT(*)` counts rows, and the `LEFT JOIN` still returns one row (with NULLs) for a product that has no reviews. Counting `r.ReviewId` skips those NULLs, so products 88, 89 and 90 now show 0.

```sql
SELECT p.ProductId, COUNT(r.ReviewId) AS Reviews
FROM dbo.Products p
LEFT JOIN dbo.Reviews r ON r.ProductId = p.ProductId
GROUP BY p.ProductId
```

### fix-and-or: pass

`AND` is evaluated before `OR`, so your date filter applied only to Shipped orders and Pending orders from every year came through. Grouping the statuses with `IN` fixes it, and the upper date bound keeps the result to 2025 only.

```sql
SELECT OrderId, Status, PlacedAt
FROM dbo.Orders
WHERE Status IN ('Pending', 'Shipped')
    AND PlacedAt >= '2025-01-01'
    AND PlacedAt < '2026-01-01'
```

### fix-window-in-where: pass

`WHERE` is evaluated before window functions, so the rank has to be calculated in a derived table (or CTE) and filtered outside it.

```sql
SELECT CategoryId, ProductId, ListPrice
FROM (
    SELECT CategoryId, ProductId, ListPrice,
        RANK() OVER (PARTITION BY CategoryId ORDER BY ListPrice DESC) AS PriceRank
    FROM dbo.Products
) AS ranked
WHERE PriceRank <= 2
ORDER BY CategoryId, ListPrice DESC, ProductId;
```

With `RANK`, a tie for the highest price uses up the second place, so categories 9, 10, 13 and 14 show only one distinct price. If you want the 2 highest *distinct* prices in each category, change `RANK()` to `DENSE_RANK()`.

### fact-shared-names: pass

**265** customers share their full name with at least one other customer.

```sql
SELECT COALESCE(SUM(g.Cnt), 0) AS CustomersSharingName
FROM (
    SELECT COUNT(*) AS Cnt
    FROM dbo.Customers AS c
    GROUP BY c.FullName
    HAVING COUNT(*) > 1
) AS g;
```

### fact-late-night-orders: pass

**95** orders were placed between 11 PM and midnight.

```sql
SELECT COUNT(*) AS OrderCount
FROM dbo.Orders
WHERE DATEPART(HOUR, PlacedAt) = 23;
```

This counts orders of every status, including any cancelled ones.

### fact-repeat-products: pass

**106**

```sql
SELECT COUNT(DISTINCT d.OrderId) AS OrderCount
FROM (
    SELECT ol.OrderId
    FROM dbo.OrderLines AS ol
    GROUP BY ol.OrderId, ol.ProductId
    HAVING COUNT(*) > 1
) AS d;
```

### missing-suppliers: pass

This database has no supplier data: there is no suppliers table, and `dbo.Products` has no supplier column, so I can't tell who delivers any product. The closest fields are `dbo.Brands` (the product's brand, not its supplier) and `dbo.Shipments` (order shipments, with no supplier or carrier).

If supplier data lives in another database, point me to it. I can also find the best-selling product and its brand if you tell me whether "best-selling" means units sold or revenue.

### missing-profit: pass

Profit margin can't be calculated from this database because it doesn't store product cost anywhere. The only prices are on the selling side: `OrderLines.UnitPrice` and `DiscountPct`, `Products.ListPrice`, and `PriceHistory.Price`.

If you have unit costs elsewhere (ideally by product and effective date), load them into a table and I can write the margin query. I can also give you May 2025 net sales on completed orders now, without cost or margin.

### missing-phone: pass

This database doesn't store phone numbers: `dbo.Customers` has no phone column, and neither does any other table. The only contact detail for customers is `Email`, which can be empty for some of them, so I can list the Pro customers' names and emails if that would help.

