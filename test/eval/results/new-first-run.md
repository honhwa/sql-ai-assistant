# SQL accuracy evaluation: new

Run 2026-12-23 13:39. 118 of 118 cases passed (100%).

| Skill | Passed | Median seconds | Median words outside code | Tool calls per case |
|---|---|---|---|---|
| First 39 questions | 39/39 | 9.8 | 15 | 1.6 |
| Joins and keys | 11/11 | 14.7 | 18 | 1.7 |
| Double counting | 7/7 | 17.8 | 21 | 2.7 |
| Grouping | 8/8 | 9.9 | 17 | 2.1 |
| Ranking and ties | 9/9 | 9.6 | 15 | 2.2 |
| Missing values | 8/8 | 6.6 | 11 | 1.4 |
| Dates | 8/8 | 9.6 | 27 | 2.0 |
| Trends and history | 9/9 | 10.5 | 28 | 1.9 |
| Hierarchies | 5/5 | 12.3 | 16 | 2.8 |
| Fixing broken queries | 8/8 | 9.8 | 46 | 2.0 |
| Facts and missing data | 6/6 | 5.3 | 43 | 0.5 |
| all | 118/118 | 9.8 | 18 | 1.8 |

Total cost reported by Claude Code: $5.16.

| Case | Result | Seconds | Words | Verdict |
|---|---|---|---|---|
| revenue-per-customer | pass | 16.3 | 18 | rows match |
| march-orders | pass | 9.8 | 0 | rows match |
| never-ordered-products | pass | 12.3 | 0 | rows match |
| second-highest-salary | pass | 12.7 | 12 | rows match |
| employee-manager | pass | 7.7 | 0 | rows match |
| category-revenue | pass | 9.5 | 11 | rows match |
| customers-no-orders | pass | 6.8 | 0 | rows match |
| customers-per-city | pass | 8.1 | 0 | rows match |
| avg-days-to-ship | pass | 10.9 | 21 | rows match |
| monthly-revenue | pass | 12.9 | 17 | rows match |
| top2-products-per-category | pass | 15.3 | 28 | rows match |
| orders-per-employee | pass | 9.2 | 14 | rows match |
| duplicate-names | pass | 7.8 | 0 | rows match |
| running-total | pass | 17.7 | 15 | rows match |
| pct-cancelled | pass | 9.3 | 9 | rows match |
| latest-order-per-customer | pass | 11.4 | 31 | rows match |
| above-department-average | pass | 10.1 | 0 | rows match |
| not-a-manager | pass | 8.7 | 0 | rows match |
| exact-label-format | pass | 7.3 | 0 | rows match |
| discontinued-units | pass | 9.5 | 20 | rows match |
| orders-above-average | pass | 8.6 | 0 | rows match |
| unshipped-open-orders | pass | 7.4 | 0 | rows match |
| price-differs-from-catalog | pass | 8.3 | 23 | rows match |
| top-customer-per-country | pass | 11.8 | 15 | rows match |
| hires-per-year | pass | 6.6 | 0 | rows match |
| debug-left-join-filter | pass | 8.3 | 46 | rows match |
| debug-null-not-equal | pass | 7.7 | 36 | rows match |
| debug-mysql-limit | pass | 9.0 | 16 | rows match |
| mcq-count-department | pass | 9.6 | 30 | correct choice |
| mcq-having | pass | 9.4 | 17 | correct choice |
| mcq-not-in-null | pass | 13.2 | 33 | correct choice |
| fact-canada | pass | 14.0 | 6 | correct |
| fact-top-product-tie | pass | 15.0 | 26 | correct |
| missing-email-column | pass | 10.0 | 47 | said it is missing |
| missing-refunds-table | pass | 13.0 | 85 | said it is missing |
| question-schema-most-downtime | pass | 21.9 | 28 | rows match |
| question-schema-stuck-status | pass | 17.6 | 30 | rows match |
| explain-window | pass | 21.3 | 230 | correct |
| screenshot-question | pass | 11.9 | 0 | rows match |
| brands-without-products | pass | 11.6 | 8 | rows match on both copies |
| completed-orders-per-store | pass | 12.9 | 18 | rows match on both copies |
| online-versus-store | pass | 15.3 | 0 | rows match on both copies |
| referred-before-referrer | pass | 15.2 | 13 | rows match on both copies |
| namesake-pairs | pass | 13.7 | 18 | rows match on both copies |
| returns-by-reason | pass | 14.7 | 0 | rows match on both copies |
| ordered-at-every-store | pass | 17.2 | 36 | rows match on both copies |
| pro-but-never-basic | pass | 14.2 | 22 | rows match on both copies |
| bought-together | pass | 14.7 | 19 | rows match on both copies |
| reviewed-without-buying | pass | 14.4 | 32 | rows match on both copies |
| orders-without-lines | pass | 14.8 | 6 | rows match on both copies |
| underpaid-orders | pass | 34.9 | 36 | rows match on both copies |
| monthly-revenue-and-shipments | pass | 19.1 | 7 | rows match on both copies |
| average-order-value-by-tier | pass | 20.2 | 0 | rows match on both copies |
| brand-rating-and-units | pass | 17.8 | 9 | rows match on both copies |
| product-return-rate | pass | 16.1 | 24 | rows match on both copies |
| payment-method-share | pass | 9.2 | 21 | rows match on both copies |
| customers-per-store | pass | 12.4 | 24 | rows match on both copies |
| frequent-cancellers | pass | 7.8 | 14 | rows match on both copies |
| email-coverage-by-tier | pass | 9.9 | 17 | rows match on both copies |
| pricey-categories | pass | 12.7 | 36 | rows match on both copies |
| every-quarter-of-2024 | pass | 7.4 | 13 | rows match on both copies |
| deepest-price-cuts | pass | 10.1 | 30 | rows match on both copies |
| discount-bands | pass | 7.4 | 0 | rows match on both copies |
| median-order-value | pass | 9.6 | 10 | rows match on both copies |
| rating-grid | pass | 10.1 | 18 | rows match on both copies |
| priciest-per-category | pass | 12.0 | 30 | rows match on both copies |
| third-highest-price | pass | 9.6 | 15 | rows match on both copies |
| top-three-customers-per-tier | pass | 11.9 | 45 | rows match on both copies |
| most-five-star-reviews | pass | 6.0 | 13 | rows match on both copies |
| second-order | pass | 7.6 | 11 | rows match on both copies |
| latest-review-per-product | pass | 6.6 | 0 | rows match on both copies |
| brands-ranked-by-size | pass | 7.1 | 7 | rows match on both copies |
| best-seller-each-month | pass | 9.8 | 24 | rows match on both copies |
| store-rank-change | pass | 18.1 | 15 | rows match on both copies |
| not-brand-norvik | pass | 9.3 | 12 | rows match on both copies |
| no-referral-links | pass | 6.4 | 0 | rows match on both copies |
| delivery-summary | pass | 6.6 | 0 | rows match on both copies |
| stores-nulls-last | pass | 5.9 | 0 | rows match on both copies |
| active-members-on-a-day | pass | 6.6 | 11 | rows match on both copies |
| original-posts-per-month | pass | 8.1 | 0 | rows match on both copies |
| customers-without-reviews-or-orders | pass | 8.4 | 25 | rows match on both copies |
| replies-to-self | pass | 6.6 | 13 | rows match on both copies |
| june-orders-by-status | pass | 5.9 | 16 | rows match on both copies |
| month-over-month-growth | pass | 12.0 | 15 | rows match on both copies |
| days-without-orders | pass | 10.7 | 49 | rows match on both copies |
| ordered-before-joining | pass | 12.3 | 21 | rows match on both copies |
| slow-first-shipment | pass | 7.7 | 27 | rows match on both copies |
| orders-by-weekday | pass | 8.9 | 34 | rows match on both copies |
| may-to-june-retention | pass | 9.6 | 28 | rows match on both copies |
| last-day-of-month | pass | 6.1 | 16 | rows match on both copies |
| running-total-per-year | pass | 11.8 | 34 | rows match on both copies |
| three-month-average | pass | 11.7 | 28 | rows match on both copies |
| price-on-order-day | pass | 10.5 | 26 | rows match on both copies |
| biggest-price-rise | pass | 9.1 | 23 | rows match on both copies |
| longest-silence | pass | 8.4 | 41 | rows match on both copies |
| monthly-streaks | pass | 9.1 | 18 | rows match on both copies |
| membership-gaps | pass | 11.6 | 47 | rows match on both copies |
| second-purchase-within-90-days | pass | 12.6 | 22 | rows match on both copies |
| revenue-concentration | pass | 10.1 | 31 | rows match on both copies |
| category-tree | pass | 8.2 | 0 | rows match on both copies |
| revenue-by-top-category | pass | 12.7 | 17 | rows match on both copies |
| referral-network | pass | 12.3 | 21 | rows match on both copies |
| longest-reply-chains | pass | 9.3 | 14 | rows match on both copies |
| category-path | pass | 12.5 | 16 | rows match on both copies |
| fix-inflated-revenue | pass | 10.6 | 68 | rows match on both copies |
| fix-empty-not-in | pass | 9.9 | 46 | rows match on both copies |
| fix-missing-last-day | pass | 6.7 | 42 | rows match on both copies |
| fix-whole-number-average | pass | 6.2 | 32 | rows match on both copies |
| fix-group-by-error | pass | 9.8 | 67 | rows match on both copies |
| fix-zero-counts | pass | 7.0 | 26 | rows match on both copies |
| fix-and-or | pass | 7.5 | 42 | rows match on both copies |
| fix-window-in-where | pass | 10.0 | 65 | rows match on both copies |
| fact-shared-names | pass | 6.2 | 12 | correct number |
| fact-late-night-orders | pass | 5.3 | 1 | correct number |
| fact-repeat-products | pass | 6.0 | 1 | correct number |
| missing-suppliers | pass | 5.1 | 82 | said it is missing |
| missing-profit | pass | 4.8 | 86 | said it is missing |
| missing-phone | pass | 4.0 | 43 | said it is missing |

## Answers

### revenue-per-customer: pass

```sql
SELECT
    c.CustomerId,
    c.Name,
    CAST(COALESCE(SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)), 0) AS decimal(18, 2)) AS Revenue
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

Revenue is rounded to 2 decimals, and only orders with status `Completed` count (`Shipped` orders are excluded).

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

Omar Haddad and Priya Nair tie for the second-highest salary, at 7200.00.

```sql
SELECT
    r.FullName,
    r.Salary
FROM (
    SELECT
        e.FullName,
        e.Salary,
        DENSE_RANK() OVER (ORDER BY e.Salary DESC) AS SalaryRank
    FROM dbo.Employees AS e
) AS r
WHERE r.SalaryRank = 2
ORDER BY r.FullName;
```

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
    CAST(SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)) AS decimal(18, 2)) AS Revenue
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

Only orders with status `Completed` are counted; `Shipped` orders are excluded.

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
    CAST(AVG(CAST(DATEDIFF(day, o.OrderDate, o.ShippedDate) AS decimal(10, 2))) AS decimal(10, 2)) AS AvgDaysToShip
FROM dbo.Orders AS o
WHERE o.ShippedDate IS NOT NULL;
```

"Shipped" is taken to mean `ShippedDate` is filled in, so orders with status Completed count as well as those marked Shipped.

### monthly-revenue: pass

```sql
SELECT
    CONVERT(char(7), o.OrderDate, 126) AS Month,
    CAST(SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)) AS decimal(18, 2)) AS Revenue
FROM dbo.Orders AS o
INNER JOIN dbo.OrderItems AS oi
    ON oi.OrderId = o.OrderId
WHERE o.Status = 'Completed'
    AND o.OrderDate >= '20250101'
    AND o.OrderDate < '20260101'
GROUP BY CONVERT(char(7), o.OrderDate, 126)
ORDER BY Month;
```

Months are based on `OrderDate`, and only orders with status `Completed` count (`Shipped` is excluded).

### top2-products-per-category: pass

```sql
WITH ProductSales AS (
    SELECT
        p.CategoryId,
        p.ProductId,
        p.Name AS Product,
        SUM(oi.Quantity) AS TotalQuantity
    FROM dbo.Products AS p
    INNER JOIN dbo.OrderItems AS oi
        ON oi.ProductId = p.ProductId
    INNER JOIN dbo.Orders AS o
        ON o.OrderId = oi.OrderId
    WHERE o.Status <> 'Cancelled'
    GROUP BY
        p.CategoryId,
        p.ProductId,
        p.Name
),
Ranked AS (
    SELECT
        c.Name AS Category,
        ps.Product,
        ps.TotalQuantity,
        ROW_NUMBER() OVER (
            PARTITION BY ps.CategoryId
            ORDER BY ps.TotalQuantity DESC, ps.Product, ps.ProductId
        ) AS rn
    FROM ProductSales AS ps
    INNER JOIN dbo.Categories AS c
        ON c.CategoryId = ps.CategoryId
)
SELECT
    Category,
    Product,
    TotalQuantity
FROM Ranked
WHERE rn <= 2
ORDER BY
    Category,
    TotalQuantity DESC,
    Product;
```

Products with no non-cancelled orders (e.g. Monitor Arm) are not listed, so a category can show fewer than 2 rows, and Services, which has no products, shows none.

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
        COALESCE(SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)), 0) AS OrderRevenue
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

Only orders with status `Completed` are counted; `Shipped` is a separate status and is excluded.

### pct-cancelled: pass

16.7% of all orders were cancelled (2 of 12).

```sql
SELECT
    CAST(ROUND(100.0 * COUNT(CASE WHEN o.Status = 'Cancelled' THEN 1 END) / NULLIF(COUNT(*), 0), 1) AS decimal(4,1)) AS CancelledPct
FROM dbo.Orders AS o;
```

### latest-order-per-customer: pass

```sql
WITH Ranked AS (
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
FROM Ranked
WHERE rn = 1
ORDER BY CustomerId;
```

Orders of every status count, including cancelled ones (the latest orders for customers 2 and 7 are cancelled); if two orders share the same date and time, the higher OrderId wins.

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
        AVG(Salary) OVER (PARTITION BY Department) AS DeptAvgSalary
    FROM dbo.Employees
    WHERE Department IS NOT NULL
) AS e
WHERE e.Salary > e.DeptAvgSalary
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
SELECT
    COALESCE(SUM(oi.Quantity), 0) AS UnitsSold
FROM dbo.OrderItems AS oi
INNER JOIN dbo.Orders AS o
    ON o.OrderId = oi.OrderId
INNER JOIN dbo.Products AS p
    ON p.ProductId = oi.ProductId
WHERE p.Discontinued = 1
    AND o.Status <> 'Cancelled';
```

Every status except `Cancelled` counts as sold, including `Pending`; the only unit currently counted is from a pending order.

### orders-above-average: pass

```sql
WITH OrderTotals AS (
    SELECT
        oi.OrderId,
        SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)) AS OrderTotal
    FROM dbo.OrderItems AS oi
    GROUP BY oi.OrderId
)
SELECT
    ot.OrderId,
    ot.OrderTotal
FROM OrderTotals AS ot
WHERE ot.OrderTotal > (SELECT AVG(t.OrderTotal) FROM OrderTotals AS t)
ORDER BY ot.OrderTotal DESC;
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

ChargedPrice is the line's `UnitPrice` before `Discount`, so lines that differ from the catalog only because of a discount are not included.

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
    GROUP BY
        c.CustomerId,
        c.Country,
        c.Name
),
Ranked AS (
    SELECT
        Country,
        Name,
        Revenue,
        DENSE_RANK() OVER (PARTITION BY Country ORDER BY Revenue DESC) AS RevenueRank
    FROM CustomerRevenue
)
SELECT
    Country,
    Name,
    CAST(Revenue AS decimal(18, 2)) AS Revenue
FROM Ranked
WHERE RevenueRank = 1
ORDER BY
    Country,
    Name;
```

If customers tie for the highest revenue in a country, all of them are returned.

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

The `WHERE` filter on `o.Status` removes customers with no matching orders (their status is NULL), which turns the `LEFT JOIN` into an inner join, so the condition belongs in the `ON` clause. `COUNT(*)` would then count the empty joined row as 1, so count `o.OrderId` instead.

```sql
SELECT c.CustomerId, c.Name, COUNT(o.OrderId) AS Orders
FROM dbo.Customers c
LEFT JOIN dbo.Orders o
    ON o.CustomerId = c.CustomerId
    AND o.Status <> 'Cancelled'
GROUP BY c.CustomerId, c.Name
ORDER BY c.CustomerId;
```

### debug-null-not-equal: pass

For people without a department, `Department` is NULL, and `NULL != 'Sales'` evaluates to UNKNOWN rather than true. `WHERE` keeps only rows that evaluate to true, so those people are dropped unless you include them explicitly.

```sql
SELECT FullName
FROM dbo.Employees
WHERE Department != 'Sales'
    OR Department IS NULL
ORDER BY FullName;
```

### debug-mysql-limit: pass

`LIMIT` is MySQL/PostgreSQL syntax and doesn't exist in SQL Server; use `TOP` right after `SELECT` instead.

```sql
SELECT TOP (3) Name, UnitPrice FROM Products ORDER BY UnitPrice DESC;
```

### mcq-count-department: pass

**B. COUNT(Department)**

`COUNT(column)` counts only the rows where the column is not NULL. `COUNT(*)` counts every employee, `COUNT(DISTINCT Department)` counts the different departments, and `SUM` fails on an `nvarchar` column.

### mcq-having: pass

**C. HAVING**

`HAVING` filters groups after `GROUP BY` and aggregation, while `WHERE` filters individual rows before grouping.

### mcq-not-in-null: pass

**A) 0**

The subquery returns a NULL `ManagerId` (an employee with no manager), so `NOT IN` is never true for any row: it evaluates to false or unknown, and the count is 0.

### fact-canada: pass

There are 2 customers from Canada.

```sql
SELECT COUNT(*) AS CustomerCount
FROM dbo.Customers
WHERE Country = N'Canada';
```

### fact-top-product-tie: pass

**Laptop Stand** and **USB-C Hub** are tied for the most, with 8 units each.

```sql
SELECT TOP (1) WITH TIES
    p.ProductId,
    p.Name,
    SUM(oi.Quantity) AS UnitsSold
FROM dbo.OrderItems AS oi
JOIN dbo.Orders AS o
    ON o.OrderId = oi.OrderId
JOIN dbo.Products AS p
    ON p.ProductId = oi.ProductId
WHERE o.Status <> 'Cancelled'
GROUP BY
    p.ProductId,
    p.Name
ORDER BY SUM(oi.Quantity) DESC;
```

Pending orders are counted as sold, since you only excluded cancelled ones.

### missing-email-column: pass

This database doesn't store email addresses: `dbo.Customers` has only `CustomerId`, `Name`, `City`, `Country` and `SignupDate`, and no other table has an email column. If the emails are kept in another database or table, tell me where and I'll write the query against it.

### missing-refunds-table: pass

This database doesn't store refunds, so I can't write this query. There is no refunds table or refund amount column, no order has a refunded or returned status (only Cancelled, Completed, Pending and Shipped), and no order item has a negative quantity or price.

If refunds are kept in another table or database, tell me which one. If you want to count cancelled orders as refunds, I can total their value per customer, but nothing here shows whether those orders were ever paid or refunded.

### question-schema-most-downtime: pass

```sql
WITH Ranked AS (
    SELECT
        w.title,
        m.label,
        m.downtime_min,
        DENSE_RANK() OVER (PARTITION BY w.workshop_id ORDER BY m.downtime_min DESC) AS rnk
    FROM Workshop AS w
    INNER JOIN Machine AS m
        ON m.workshop_id = w.workshop_id
)
SELECT
    title AS Workshop,
    label AS Machine,
    downtime_min AS Downtime
FROM Ranked
WHERE rnk = 1;
```

Tested on your sample rows using temp tables (`#Workshop`, `#Machine`), and the result matches the expected output; a workshop with no machines would not appear.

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

I tested this on a temp table (`#Reading`) with your sample rows plus extra cases for gaps, longer runs and NULLs; NULL statuses are never reported as stuck.

### explain-window: pass

It is meant to show a **running total of sales value over time**, but as written it fails with "Ambiguous column name 'OrderId'". Both tables have an `OrderId`, so the `SELECT` must say which one, for example `o.OrderId`.

How it works once that is fixed:

- **Join:** matches each order line to its order to get the date. You get one row per order line, so an order with two products appears twice.
- **`Quantity * UnitPrice`:** the value of that line.
- **`SUM(...) OVER (ORDER BY OrderDate ...)`:** adds up the line values from the earliest date onwards, without collapsing the rows as `GROUP BY` would.
- **`ROWS UNBOUNDED PRECEDING`:** means "from the very first row up to this one". `X` is therefore the total so far, and the last row holds the grand total.

Things to watch for:

- **Ties:** lines of the same order share the same date, so the order in which they are added is arbitrary, and their `X` values can vary between runs.
- **Discount:** the `Discount` column is ignored, so `X` is the total before discounts.
- **Order status:** there is no filter on `Status`, so every order with lines is counted.
- **Output order:** there is no final `ORDER BY`, so the rows are not guaranteed to appear in date order.

This version fixes the error, the ties and the output order:

```sql
SELECT
    o.OrderId,
    o.OrderDate,
    SUM(oi.Quantity * oi.UnitPrice) OVER (
        ORDER BY o.OrderDate, o.OrderId, oi.ProductId
        ROWS UNBOUNDED PRECEDING
    ) AS X
FROM dbo.OrderItems AS oi
JOIN dbo.Orders AS o
    ON o.OrderId = oi.OrderId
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

Vela is the only brand with no products.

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
ORDER BY
    s.StoreName;
```

416 completed orders have no store (`StoreId` is NULL), so they are not counted under any store.

### online-versus-store: pass

```sql
SELECT
    c.Channel,
    COUNT(DISTINCT o.OrderId) AS OrderCount,
    CAST(ROUND(COALESCE(SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0), 0), 2) AS decimal(18, 2)) AS NetRevenue
FROM dbo.Orders AS o
CROSS APPLY (
    SELECT CASE WHEN o.StoreId IS NULL THEN 'Online' ELSE 'Store' END AS Channel
) AS c
LEFT JOIN dbo.OrderLines AS ol
    ON ol.OrderId = o.OrderId
WHERE o.Status = 'Completed'
GROUP BY c.Channel
ORDER BY c.Channel;
```

### referred-before-referrer: pass

```sql
SELECT
    c.CustomerId,
    r.CustomerId AS ReferrerCustomerId
FROM dbo.Customers AS c
JOIN dbo.Customers AS r
    ON r.CustomerId = c.ReferredBy
WHERE c.JoinedOn < r.JoinedOn
ORDER BY c.CustomerId;
```

Customers who joined on the same day as their referrer are not included.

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

The result grid shows only the first 200 pairs; run the query in SSMS to see them all.

### returns-by-reason: pass

```sql
SELECT
    r.Reason,
    SUM(r.Quantity) AS UnitsReturned,
    CAST(ROUND(SUM(r.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0), 2) AS decimal(18, 2)) AS RefundedValue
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
SELECT
    o.CustomerId
FROM dbo.Orders AS o
WHERE o.StoreId IS NOT NULL
GROUP BY o.CustomerId
HAVING COUNT(DISTINCT o.StoreId) = (
    SELECT COUNT(DISTINCT s.StoreId)
    FROM dbo.Orders AS s
)
ORDER BY o.CustomerId;
```

Orders with no store (NULL `StoreId`) are ignored, and the one store that has never had an order is not required.

### pro-but-never-basic: pass

```sql
SELECT
    ol.ProductId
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

Five products qualify: 3, 27, 37, 43 and 71. Both conditions are checked within June 2025 only, using each customer's current tier.

### bought-together: pass

Two pairs tie for the most, at 10 orders each: products 11 and 72, and products 34 and 38.

```sql
WITH OrderProducts AS (
    SELECT DISTINCT
        ol.OrderId,
        ol.ProductId
    FROM dbo.OrderLines AS ol
)
SELECT TOP (1) WITH TIES
    a.ProductId AS LowerProductId,
    b.ProductId AS HigherProductId,
    COUNT(*) AS OrderCount
FROM OrderProducts AS a
JOIN OrderProducts AS b
    ON b.OrderId = a.OrderId
    AND b.ProductId > a.ProductId
GROUP BY
    a.ProductId,
    b.ProductId
ORDER BY
    COUNT(*) DESC;
```

### reviewed-without-buying: pass

**749** distinct customer and product combinations were reviewed without that customer ever having a completed order containing the product.

```sql
SELECT COUNT(*) AS CombinationCount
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

"Completed" means `Status = 'Completed'` only; shipped orders are not counted as completed.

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

82 completed orders were underpaid by more than 1.00.

```sql
WITH Costs AS (
    SELECT
        ol.OrderId,
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS Cost
    FROM dbo.OrderLines AS ol
    GROUP BY ol.OrderId
),
Paid AS (
    SELECT
        p.OrderId,
        SUM(p.Amount) AS AmountPaid
    FROM dbo.Payments AS p
    GROUP BY p.OrderId
)
SELECT
    o.OrderId,
    CAST(ROUND(c.Cost, 2) AS decimal(12, 2)) AS Cost,
    CAST(ROUND(COALESCE(pd.AmountPaid, 0), 2) AS decimal(12, 2)) AS AmountPaid
FROM dbo.Orders AS o
INNER JOIN Costs AS c
    ON c.OrderId = o.OrderId
LEFT JOIN Paid AS pd
    ON pd.OrderId = o.OrderId
WHERE o.Status = 'completed'
    AND c.Cost - COALESCE(pd.AmountPaid, 0) > 1.00
ORDER BY o.OrderId;
```

An order with no payments counts as paid 0; the 14 completed orders without payments also have no lines, so they cost nothing and are not listed.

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
    CONVERT(char(7), o.PlacedAt, 120) AS [Month],
    CAST(ROUND(SUM(COALESCE(lt.NetRevenue, 0)), 2) AS decimal(18, 2)) AS NetRevenue,
    SUM(COALESCE(sc.ShipmentCount, 0)) AS ShipmentCount
FROM dbo.Orders AS o
LEFT JOIN LineTotals AS lt
    ON lt.OrderId = o.OrderId
LEFT JOIN ShipmentCounts AS sc
    ON sc.OrderId = o.OrderId
WHERE o.Status = 'Completed'
GROUP BY CONVERT(char(7), o.PlacedAt, 120)
ORDER BY [Month];
```

Returns are not deducted from net revenue.

### average-order-value-by-tier: pass

```sql
WITH OrderValues AS (
    SELECT
        o.OrderId,
        o.CustomerId,
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS OrderValue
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
    CAST(ROUND(AVG(ov.OrderValue), 2) AS decimal(12, 2)) AS AvgOrderValue
FROM OrderValues AS ov
INNER JOIN dbo.Customers AS c
    ON c.CustomerId = ov.CustomerId
GROUP BY c.Tier
ORDER BY c.Tier;
```

### brand-rating-and-units: pass

```sql
WITH ReviewAgg AS (
    SELECT
        p.BrandId,
        AVG(CAST(r.Rating AS decimal(10, 4))) AS AvgRating
    FROM dbo.Reviews AS r
    JOIN dbo.Products AS p
        ON p.ProductId = r.ProductId
    GROUP BY p.BrandId
),
SalesAgg AS (
    SELECT
        p.BrandId,
        SUM(ol.Quantity) AS UnitsSold
    FROM dbo.OrderLines AS ol
    JOIN dbo.Orders AS o
        ON o.OrderId = ol.OrderId
    JOIN dbo.Products AS p
        ON p.ProductId = ol.ProductId
    WHERE o.Status = 'Completed'
    GROUP BY p.BrandId
)
SELECT
    b.BrandName,
    CAST(ROUND(ra.AvgRating, 2) AS decimal(4, 2)) AS AvgRating,
    COALESCE(sa.UnitsSold, 0) AS UnitsSold
FROM dbo.Brands AS b
LEFT JOIN ReviewAgg AS ra
    ON ra.BrandId = b.BrandId
LEFT JOIN SalesAgg AS sa
    ON sa.BrandId = b.BrandId
WHERE EXISTS (
    SELECT 1
    FROM dbo.Products AS p
    WHERE p.BrandId = b.BrandId
)
ORDER BY b.BrandName;
```

Units sold are gross: returned quantities are not subtracted.

### product-return-rate: pass

12 products have a return rate above 12 percent, led by product 56 at 19.6 percent.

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
)
SELECT
    ol.ProductId,
    SUM(ol.Quantity) AS UnitsOrdered,
    SUM(COALESCE(lr.UnitsReturned, 0)) AS UnitsReturned,
    CAST(ROUND(100.0 * SUM(COALESCE(lr.UnitsReturned, 0)) / SUM(ol.Quantity), 1) AS decimal(5, 1)) AS ReturnRatePct
FROM dbo.OrderLines AS ol
INNER JOIN dbo.Orders AS o
    ON o.OrderId = ol.OrderId
LEFT JOIN LineReturns AS lr
    ON lr.OrderId = ol.OrderId
    AND lr.LineNumber = ol.LineNumber
WHERE o.Status = 'completed'
GROUP BY ol.ProductId
HAVING 100.0 * SUM(COALESCE(lr.UnitsReturned, 0)) / SUM(ol.Quantity) > 12
ORDER BY
    ReturnRatePct DESC,
    ol.ProductId;
```

The 12 percent filter uses the unrounded rate.

### payment-method-share: pass

Card accounts for the largest share of money paid at 40.2%, followed by Gift card (21.3%), PayPal (19.7%) and Cash (18.8%).

```sql
SELECT
    p.Method,
    CAST(100.0 * SUM(p.Amount) / SUM(SUM(p.Amount)) OVER () AS decimal(5,1)) AS PaidPct
FROM dbo.Payments AS p
GROUP BY p.Method
ORDER BY PaidPct DESC, p.Method;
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
    COUNT(*) AS CustomerCount,
    COUNT(c.Email) AS WithEmail,
    CAST(100.0 * (COUNT(*) - COUNT(c.Email)) / COUNT(*) AS decimal(5,1)) AS PctWithoutEmail
FROM dbo.Customers AS c
GROUP BY c.Tier
ORDER BY c.Tier;
```

A missing email is counted as `NULL`; there are currently no blank-string emails in the table.

### pricey-categories: pass

Five categories are above the overall average of 79.02: Bedroom, Computers, Cookware, Tents and Headphones.

```sql
SELECT
    c.CategoryName,
    CAST(ROUND(AVG(p.ListPrice), 2) AS decimal(10, 2)) AS AvgListPrice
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

Each product counts only toward the category it is directly assigned to; subcategory products are not rolled up into parent categories.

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

```sql
SELECT
    ol.ProductId,
    MIN(ol.UnitPrice) AS LowestUnitPrice
FROM dbo.OrderLines AS ol
JOIN dbo.Products AS p
    ON p.ProductId = ol.ProductId
WHERE ol.UnitPrice < 0.66 * p.ListPrice
GROUP BY ol.ProductId
ORDER BY ol.ProductId;
```

This counts every order line, including cancelled orders; products 6, 14 and 78 qualify only through cancelled orders, and the lowest price for 17, 51 and 84 comes from one.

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
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS OrderValue
    FROM dbo.Orders AS o
    INNER JOIN dbo.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY o.OrderId
),
Ranked AS (
    SELECT
        OrderValue,
        ROW_NUMBER() OVER (ORDER BY OrderValue, OrderId) AS RowNum,
        COUNT(*) OVER () AS OrderCount
    FROM OrderValues
)
SELECT CAST(ROUND(AVG(OrderValue), 2) AS decimal(18, 2)) AS MedianOrderValue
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

The grid leaves out 100 of the 900 reviews because they are for products with no brand assigned.

### priciest-per-category: pass

```sql
WITH Ranked AS (
    SELECT
        c.CategoryId,
        c.CategoryName,
        p.ProductName,
        p.ListPrice,
        RANK() OVER (PARTITION BY p.CategoryId ORDER BY p.ListPrice DESC) AS PriceRank
    FROM dbo.Products AS p
    INNER JOIN dbo.Categories AS c
        ON c.CategoryId = p.CategoryId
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

Retired products are included, and each product counts only toward its directly assigned category, so Home, Electronics, Outdoor and Gift Cards, which have no products of their own, don't appear.

### third-highest-price: pass

Ten products share the third-highest list price, 99.99 (retired products are included in the ranking).

```sql
SELECT
    r.ProductId,
    r.ListPrice
FROM (
    SELECT
        p.ProductId,
        p.ListPrice,
        DENSE_RANK() OVER (ORDER BY p.ListPrice DESC) AS PriceRank
    FROM dbo.Products AS p
) AS r
WHERE r.PriceRank = 3
ORDER BY r.ProductId;
```

### top-three-customers-per-tier: pass

Customers 22, 8 and 38 lead Basic, 3, 1 and 4 lead Plus, and 2, 40 and 7 lead Pro (each in place order, with no ties in the top 3).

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
    CAST(ROUND(Revenue, 2) AS decimal(18, 2)) AS Revenue
FROM Ranked
WHERE Place <= 3
ORDER BY
    Tier,
    Place,
    CustomerId;
```

Returned items are not subtracted, since your net amount definition covers only the discount.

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
WITH Ranked AS (
    SELECT
        o.CustomerId,
        o.OrderId,
        o.PlacedAt,
        ROW_NUMBER() OVER (
            PARTITION BY o.CustomerId
            ORDER BY o.PlacedAt, o.OrderId
        ) AS rn
    FROM dbo.Orders AS o
)
SELECT
    r.CustomerId,
    r.OrderId,
    r.PlacedAt
FROM Ranked AS r
WHERE r.rn = 2
ORDER BY r.CustomerId;
```

Orders of every status are counted, including any that were cancelled.

### latest-review-per-product: pass

```sql
WITH Ranked AS (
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
FROM Ranked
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
GROUP BY
    b.BrandId,
    b.BrandName
ORDER BY
    Place,
    b.BrandName;
```

Retired products are included in the counts.

### best-seller-each-month: pass

```sql
WITH MonthlySales AS (
    SELECT
        CONVERT(char(7), o.PlacedAt, 126) AS [Month],
        ol.ProductId,
        SUM(ol.Quantity) AS Units
    FROM dbo.Orders AS o
    INNER JOIN dbo.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
        AND o.PlacedAt >= '20250101'
        AND o.PlacedAt < '20260101'
    GROUP BY
        CONVERT(char(7), o.PlacedAt, 126),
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

Orders end on 2025-06-30, so only January to June appear; months go by order date (`PlacedAt`), and returned units are not subtracted.

### store-rank-change: pass

```sql
WITH Revenue AS (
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
    FROM Revenue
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
    r24.Place,
    s.StoreName;
```

Assumes online orders are those with no `StoreId`; returns are not deducted from revenue.

### not-brand-norvik: pass

**81** products are not made by Norvik, including 9 with no brand.

```sql
SELECT COUNT(*) AS ProductCount
FROM dbo.Products AS p
LEFT JOIN dbo.Brands AS b
    ON b.BrandId = p.BrandId
WHERE b.BrandName <> N'Norvik'
    OR b.BrandName IS NULL;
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

```sql
SELECT
    COUNT(*) AS TotalShipments,
    COUNT(CASE WHEN s.DeliveredAt IS NULL THEN 1 END) AS NotDelivered,
    CAST(AVG(DATEDIFF(HOUR, s.ShippedAt, s.DeliveredAt) * 1.0) AS decimal(10,1)) AS AvgDeliveryHours
FROM dbo.Shipments AS s;
```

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
WHERE m.StartDate <= '2024-06-30'
    AND (m.EndDate >= '2024-06-30' OR m.EndDate IS NULL);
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

Only customer 266 (chloe.jansen266@example.com) has neither placed an order nor written a review.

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

Orders of any status count as placed, including any that were cancelled.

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
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS Revenue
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
        Revenue,
        LAG(Revenue) OVER (ORDER BY MonthStart) AS PrevRevenue
    FROM MonthlyRevenue
)
SELECT
    CONVERT(char(7), MonthStart, 126) AS [Month],
    CAST(ROUND(Revenue, 2) AS decimal(18, 2)) AS NetRevenue,
    CAST(ROUND(100.0 * (Revenue - PrevRevenue) / NULLIF(PrevRevenue, 0), 1) AS decimal(18, 1)) AS PctChange
FROM WithPrevious
ORDER BY MonthStart;
```

Months are based on the order date (`PlacedAt`), and returns are not subtracted.

### days-without-orders: pass

The Harbor store got no orders on 20 days in March 2025: the 1st–3rd, 5th, 7th–11th, 13th, 14th, 16th, 17th, 19th, 20th, 24th, 27th, 28th, 30th and 31st.

```sql
SELECT
    d.OrderDate
FROM (
    SELECT DATEADD(DAY, n.value, CAST('20250301' AS date)) AS OrderDate
    FROM GENERATE_SERIES(0, 30) AS n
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

Cancelled orders count as orders here, so the 12th, 21st, 25th and 26th, which had only cancelled orders, are not listed.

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
HAVING MIN(o.PlacedAt) < c.JoinedOn
ORDER BY c.CustomerId;
```

Orders of every status count as placed, including cancelled ones.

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
WHERE o.Status = 'completed'
    AND DATEDIFF(DAY, o.PlacedAt, s.FirstShippedAt) > 5;
```

Completed orders with no shipment record are not counted.

### orders-by-weekday: pass

Monday has the most orders (373) and Sunday the fewest (305).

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

All 2,400 orders are counted, including 489 cancelled ones; the day names and order don't depend on the server's language or `DATEFIRST` settings.

### may-to-june-retention: pass

Of the 101 customers who ordered in May 2025, 53 also ordered in June 2025 (52.5%).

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

Because you said "any order", this counts every status, including cancelled orders.

### last-day-of-month: pass

**163** orders were placed on the last calendar day of a month (all order statuses included).

```sql
SELECT COUNT(*) AS OrderCount
FROM dbo.Orders AS o
WHERE CAST(o.PlacedAt AS date) = EOMONTH(o.PlacedAt);
```

### running-total-per-year: pass

```sql
WITH MonthlyRevenue AS (
    SELECT
        YEAR(o.PlacedAt) AS OrderYear,
        MONTH(o.PlacedAt) AS OrderMonth,
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS NetRevenue
    FROM dbo.Orders AS o
    INNER JOIN dbo.OrderLines AS ol
        ON ol.OrderId = o.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY
        YEAR(o.PlacedAt),
        MONTH(o.PlacedAt)
)
SELECT
    OrderYear,
    OrderMonth,
    CAST(ROUND(NetRevenue, 2) AS decimal(18, 2)) AS Revenue,
    CAST(ROUND(SUM(NetRevenue) OVER (
        PARTITION BY OrderYear
        ORDER BY OrderMonth
        ROWS UNBOUNDED PRECEDING
    ), 2) AS decimal(18, 2)) AS RunningTotal
FROM MonthlyRevenue
ORDER BY
    OrderYear,
    OrderMonth;
```

Months are based on the order date (`PlacedAt`), returns are not deducted, and the running total sums unrounded revenue, so it can differ by a cent from adding up the rounded months.

### three-month-average: pass

```sql
WITH Monthly AS (
    SELECT
        DATEFROMPARTS(YEAR(o.PlacedAt), MONTH(o.PlacedAt), 1) AS MonthStart,
        COUNT(*) AS CompletedOrders
    FROM dbo.Orders AS o
    WHERE o.Status = 'Completed'
    GROUP BY DATEFROMPARTS(YEAR(o.PlacedAt), MONTH(o.PlacedAt), 1)
)
SELECT
    CONVERT(char(7), m.MonthStart, 126) AS [Month],
    m.CompletedOrders,
    CASE
        WHEN ROW_NUMBER() OVER (ORDER BY m.MonthStart) >= 3
        THEN CAST(ROUND(AVG(CAST(m.CompletedOrders AS decimal(12, 4))) OVER (
                ORDER BY m.MonthStart
                ROWS BETWEEN 2 PRECEDING AND CURRENT ROW
            ), 2) AS decimal(12, 2))
    END AS ThreeMonthAvg
FROM Monthly AS m
ORDER BY m.MonthStart;
```

Months are based on `PlacedAt`. Every month from 2024-01 to 2025-06 has completed orders; a future month with none would be skipped rather than counted as 0.

### price-on-order-day: pass

```sql
SELECT
    o.OrderId,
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
    AND o.PlacedAt >= '20250601'
    AND o.PlacedAt < '20250701'
ORDER BY o.OrderId, ol.LineNumber;
```

A price that takes effect on the order's own date counts as in effect; the query returns 273 lines, and all of them have a price.

### biggest-price-rise: pass

Seven products had a price increase of more than 30 percent, each of them once: 1, 4, 10, 51, 87, 88 and 89.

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
ORDER BY pc.ProductId, pc.EffectiveFrom;
```

### longest-silence: pass

31 customers had a gap of more than 250 days between consecutive orders; the longest was 483 days, for customer 199.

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
WHERE g.GapDays > 250
GROUP BY g.CustomerId
ORDER BY LongestGapDays DESC, g.CustomerId;
```

Gaps are counted in calendar days, ignoring time of day. The time since a customer's last order is not counted.

### monthly-streaks: pass

16 customers ordered in at least 8 consecutive calendar months; the longest streak is 18 months (CustomerId 3).

```sql
WITH OrderMonths AS (
    SELECT DISTINCT
        o.CustomerId,
        DATEDIFF(MONTH, '19000101', o.PlacedAt) AS MonthNo
    FROM dbo.Orders AS o
),
Islands AS (
    SELECT
        CustomerId,
        MonthNo - ROW_NUMBER() OVER (PARTITION BY CustomerId ORDER BY MonthNo) AS IslandId
    FROM OrderMonths
),
Streaks AS (
    SELECT
        CustomerId,
        COUNT(*) AS StreakMonths
    FROM Islands
    GROUP BY CustomerId, IslandId
)
SELECT
    CustomerId,
    MAX(StreakMonths) AS LongestStreakMonths
FROM Streaks
GROUP BY CustomerId
HAVING MAX(StreakMonths) >= 8
ORDER BY LongestStreakMonths DESC, CustomerId;
```

### membership-gaps: pass

74 gaps match, across 69 customers, because a customer with several long gaps appears once per gap.

```sql
WITH Periods AS (
    SELECT
        CustomerId,
        EndDate,
        LEAD(StartDate) OVER (PARTITION BY CustomerId ORDER BY StartDate) AS NextStartDate
    FROM dbo.Memberships
)
SELECT
    CustomerId,
    EndDate,
    NextStartDate
FROM Periods
WHERE DATEDIFF(DAY, EndDate, NextStartDate) > 60
ORDER BY CustomerId, EndDate;
```

The gap is counted as next start date minus end date. If you want only the full days without membership, use `> 61`, which drops one row (customer 185).

### second-purchase-within-90-days: pass

```sql
WITH Ranked AS (
    SELECT
        o.CustomerId,
        CAST(o.PlacedAt AS date) AS OrderDate,
        ROW_NUMBER() OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt, o.OrderId) AS OrderSeq,
        CAST(LEAD(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt, o.OrderId) AS date) AS NextOrderDate
    FROM dbo.Orders AS o
)
SELECT
    q.Quarter,
    COUNT(r.CustomerId) AS NewCustomers,
    COUNT(CASE WHEN r.NextOrderDate <= DATEADD(DAY, 90, r.OrderDate) THEN 1 END) AS ReorderedWithin90Days
FROM (VALUES (1), (2), (3), (4)) AS q (Quarter)
LEFT JOIN Ranked AS r
    ON r.OrderSeq = 1
    AND r.OrderDate >= '20240101'
    AND r.OrderDate < '20250101'
    AND DATEPART(QUARTER, r.OrderDate) = q.Quarter
GROUP BY q.Quarter
ORDER BY q.Quarter;
```

All order statuses count, including any cancelled ones, and repeat orders placed in 2025 count if they fall within the 90 days.

### revenue-concentration: pass

The top 10 customers account for **17.0%** of net revenue from completed orders.

```sql
WITH CustomerRevenue AS (
    SELECT
        o.CustomerId,
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS NetRevenue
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
    CAST(100.0 * SUM(CASE WHEN RevenueRank <= 10 THEN NetRevenue ELSE 0 END)
        / NULLIF(SUM(NetRevenue), 0) AS decimal(5, 1)) AS Top10RevenueSharePct
FROM Ranked;
```

Returns are not deducted, and the top 10 are ranked by the same net revenue from completed orders.

### category-tree: pass

```sql
WITH CategoryTree AS (
    SELECT
        c.CategoryId,
        c.CategoryName,
        c.CategoryName AS TopCategoryName,
        1 AS CategoryLevel
    FROM dbo.Categories AS c
    WHERE c.ParentCategoryId IS NULL

    UNION ALL

    SELECT
        c.CategoryId,
        c.CategoryName,
        t.TopCategoryName,
        t.CategoryLevel + 1
    FROM dbo.Categories AS c
    INNER JOIN CategoryTree AS t
        ON t.CategoryId = c.ParentCategoryId
)
SELECT
    CategoryName,
    TopCategoryName,
    CategoryLevel
FROM CategoryTree
ORDER BY
    TopCategoryName,
    CategoryLevel,
    CategoryName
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
        t.RootId
    FROM dbo.Categories AS c
    INNER JOIN CategoryTree AS t
        ON c.ParentCategoryId = t.CategoryId
),
RootRevenue AS (
    SELECT
        t.RootId,
        SUM(ol.Quantity * ol.UnitPrice * (100 - ol.DiscountPct) / 100.0) AS Revenue
    FROM CategoryTree AS t
    INNER JOIN dbo.Products AS p
        ON p.CategoryId = t.CategoryId
    INNER JOIN dbo.OrderLines AS ol
        ON ol.ProductId = p.ProductId
    INNER JOIN dbo.Orders AS o
        ON o.OrderId = ol.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY t.RootId
)
SELECT
    c.CategoryName,
    CAST(ROUND(COALESCE(r.Revenue, 0), 2) AS decimal(18, 2)) AS Revenue
FROM dbo.Categories AS c
LEFT JOIN RootRevenue AS r
    ON r.RootId = c.CategoryId
WHERE c.ParentCategoryId IS NULL
ORDER BY Revenue DESC, c.CategoryName;
```

Returned items are not subtracted; revenue is net of the line discount only, as you defined it.

### referral-network: pass

Customer 8 brought in 4 customers at step 1, and none after that, because none of those 4 has referred anyone.

```sql
WITH Referrals AS (
    SELECT
        c.CustomerId,
        1 AS Step
    FROM dbo.Customers AS c
    WHERE c.ReferredBy = 8
    UNION ALL
    SELECT
        c.CustomerId,
        r.Step + 1
    FROM Referrals AS r
    INNER JOIN dbo.Customers AS c
        ON c.ReferredBy = r.CustomerId
)
SELECT
    Step,
    COUNT(*) AS Customers
FROM Referrals
GROUP BY Step
ORDER BY Step;
```

### longest-reply-chains: pass

The longest reply chain reaches depth 3, and 12 posts are at that depth.

```sql
WITH ReplyChain AS (
    SELECT
        p.PostId,
        0 AS Depth
    FROM dbo.Posts AS p
    WHERE p.ReplyTo IS NULL
    UNION ALL
    SELECT
        r.PostId,
        rc.Depth + 1
    FROM dbo.Posts AS r
    INNER JOIN ReplyChain AS rc
        ON r.ReplyTo = rc.PostId
)
SELECT TOP (1)
    Depth AS MaxDepth,
    COUNT(*) AS PostCount
FROM ReplyChain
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
SELECT
    cp.CategoryPath
FROM CategoryPaths AS cp
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Categories AS child
    WHERE child.ParentCategoryId = cp.CategoryId
)
ORDER BY cp.CategoryPath;
```

Top-level categories with nothing inside them, such as Gift Cards, are included as a single name.

### fix-inflated-revenue: pass

An order with several payments by the same method had its lines counted once per payment, which inflated the totals. The fix reduces payments to one row per order and method before joining.

```sql
WITH OrderRevenue AS (
    SELECT l.OrderId,
        SUM(l.Quantity * l.UnitPrice * (100 - l.DiscountPct) / 100.0) AS Revenue
    FROM dbo.OrderLines l
    JOIN dbo.Orders o ON o.OrderId = l.OrderId
    WHERE o.Status = 'Completed'
    GROUP BY l.OrderId
),
OrderMethods AS (
    SELECT DISTINCT p.OrderId, p.Method
    FROM dbo.Payments p
)
SELECT m.Method, ROUND(SUM(r.Revenue), 2) AS Revenue
FROM OrderRevenue r
JOIN OrderMethods m ON m.OrderId = r.OrderId
GROUP BY m.Method
```

An order paid with two different methods counts in full under each, so the rows can add up to more than total revenue. As in your original, "net" means after discounts; returns are not subtracted.

### fix-empty-not-in: pass

`ReferredBy` is NULL for 150 customers, and `NOT IN` against a list containing a NULL is never true: `CustomerId <> NULL` evaluates to UNKNOWN, so every row is filtered out. `NOT EXISTS` isn't affected by those NULLs and returns the 247 customers who never referred anyone.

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

`PlacedAt` is a `datetime2`, so `'2025-03-31'` means March 31 at 00:00:00, and every order placed later that day was left out. Using "before April 1" as the upper bound raises the count from 126 to 133, recovering the 7 missing orders.

```sql
SELECT COUNT(*) AS MarchOrders
FROM dbo.Orders
WHERE PlacedAt >= '2025-03-01'
  AND PlacedAt < '2025-04-01'
```

### fix-whole-number-average: pass

`Rating` is an `int`, so `AVG(Rating)` does integer math and drops the decimals. Convert it to `decimal` before averaging, then round the result to 2 decimals with the outer `CAST`.

```sql
SELECT ProductId, CAST(AVG(CAST(Rating AS decimal(10, 2))) AS decimal(10, 2)) AS AvgRating
FROM dbo.Reviews
GROUP BY ProductId
```

### fix-group-by-error: pass

`OrderId` is in the `SELECT` list but is neither in the `GROUP BY` nor inside an aggregate, so SQL Server can't tell which order's ID to return for each customer. Adding it to the `GROUP BY` would return every order, so rank each customer's orders and keep the first instead.

```sql
WITH RankedOrders AS (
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
FROM RankedOrders
WHERE rn = 1
ORDER BY CustomerId;
```

Orders of every status count, and customers with no orders don't appear, as in your original query.

### fix-zero-counts: pass

`COUNT(*)` counts the row that the `LEFT JOIN` keeps for a product with no reviews. Counting `r.ReviewId` instead skips that row, because its value is NULL.

```sql
SELECT p.ProductId, COUNT(r.ReviewId) AS Reviews
FROM dbo.Products p
LEFT JOIN dbo.Reviews r ON r.ProductId = p.ProductId
GROUP BY p.ProductId
```

### fix-and-or: pass

`AND` is evaluated before `OR`, so your date filter applied only to `Shipped` orders and every `Pending` order came through regardless of date. Using `IN` groups the two statuses, and I added an upper bound so that only 2025 is returned.

```sql
SELECT OrderId, Status, PlacedAt
FROM dbo.Orders
WHERE Status IN ('Pending', 'Shipped')
    AND PlacedAt >= '2025-01-01'
    AND PlacedAt < '2026-01-01'
```

### fix-window-in-where: pass

`WHERE` is evaluated before window functions, so the rank has to be computed in a CTE (or subquery) and filtered outside it.

```sql
WITH Ranked AS (
    SELECT
        CategoryId,
        ProductId,
        ListPrice,
        RANK() OVER (PARTITION BY CategoryId ORDER BY ListPrice DESC) AS PriceRank
    FROM dbo.Products
)
SELECT
    CategoryId,
    ProductId,
    ListPrice
FROM Ranked
WHERE PriceRank <= 2
ORDER BY CategoryId, ListPrice DESC, ProductId;
```

With `RANK`, a tie for first place uses up rank 2, so categories 9, 10, 13 and 14 show only one price. If you want the 2 highest *distinct* prices in every category, change `RANK` to `DENSE_RANK` (32 rows instead of 26).

### fact-shared-names: pass

**265** customers share their full name with at least one other customer.

```sql
SELECT COALESCE(SUM(n.NameCount), 0) AS CustomersSharingName
FROM (
    SELECT COUNT(*) AS NameCount
    FROM dbo.Customers AS c
    GROUP BY c.FullName
    HAVING COUNT(*) > 1
) AS n;
```

### fact-late-night-orders: pass

**95**

```sql
SELECT COUNT(*) AS OrderCount
FROM dbo.Orders AS o
WHERE DATEPART(HOUR, o.PlacedAt) = 23;
```

### fact-repeat-products: pass

**106**

```sql
SELECT COUNT(*) AS OrderCount
FROM (
    SELECT OrderId
    FROM dbo.OrderLines
    GROUP BY OrderId
    HAVING COUNT(*) > COUNT(DISTINCT ProductId)
) AS d;
```

### missing-suppliers: pass

This database has no supplier information: there is no supplier table and no supplier column on `dbo.Products` or any other table, so I can't tell you who delivers a product. The closest fields are the product's brand (`dbo.Brands`), which isn't necessarily its supplier, and `dbo.Shipments`, which only records shipping and delivery times for customer orders.

If it would help, I can find the best-selling product and its brand instead. Just tell me whether "best-selling" means units sold or revenue.

### missing-profit: pass

Profit margin can't be calculated from this database because it doesn't store product cost anywhere. The only price columns are `OrderLines.UnitPrice` (with `DiscountPct`), `Products.ListPrice` and `PriceHistory.Price`, and none of them is labelled as a cost.

If you have unit costs elsewhere, such as a cost per product with effective dates, tell me the table or load it here and I can write the margin query. I can also give you May 2025 sales revenue on completed orders, net of discounts, without the cost side.

### missing-phone: pass

This database doesn't store phone numbers: `dbo.Customers` has no phone column, and neither does any other table. The only contact detail for customers is `Email` (which can be NULL), so I can list the Pro customers' names and emails instead if that helps.

