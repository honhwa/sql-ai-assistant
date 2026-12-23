# SQL accuracy evaluation: new (qwen3:8b)

Run 2026-12-23 02:27. 18 of 39 cases passed (46%).

| Kind | Passed | Median seconds | Median words outside code | Tool calls per case |
|---|---|---|---|---|
| sql | 14/31 | 47.3 | 0 | 0.9 |
| mcq | 2/3 | 61.1 | 2 | 0.3 |
| fact | 1/3 | 40.8 | 0 | 0.0 |
| missing | 1/2 | 54.0 | 19 | 0.0 |
| all | 18/39 | 47.3 | 0 | 0.7 |

Total cost reported by Claude Code: $0.37.

| Case | Result | Seconds | Words | Verdict |
|---|---|---|---|---|
| revenue-per-customer | **FAIL** | 46.9 | 0 | expected 8 rows, got 4 |
| march-orders | pass | 28.9 | 0 | rows match |
| never-ordered-products | pass | 28.5 | 0 | rows match |
| second-highest-salary | **FAIL** | 57.9 | 0 | expected 2 rows, got 7 |
| employee-manager | pass | 27.3 | 0 | rows match |
| category-revenue | **FAIL** | 55.4 | 5 | SQL failed |
| customers-no-orders | pass | 25.3 | 0 | rows match |
| customers-per-city | **FAIL** | 74.7 | 29 | rows differ |
| avg-days-to-ship | **FAIL** | 29.0 | 0 | rows differ |
| monthly-revenue | pass | 44.5 | 0 | rows match |
| top2-products-per-category | **FAIL** | 58.5 | 0 | expected 3 columns, got 0 |
| orders-per-employee | pass | 72.5 | 27 | rows match |
| duplicate-names | pass | 24.7 | 0 | rows match |
| running-total | **FAIL** | 49.1 | 0 | SQL failed |
| pct-cancelled | pass | 28.9 | 0 | rows match |
| latest-order-per-customer | **FAIL** | 41.4 | 52 | no SQL in the answer |
| above-department-average | pass | 115.9 | 0 | rows match |
| not-a-manager | **FAIL** | 47.3 | 22 | expected 4 rows, got 1 |
| exact-label-format | **FAIL** | 28.3 | 0 | rows differ |
| discontinued-units | pass | 41.7 | 9 | rows match |
| orders-above-average | pass | 48.0 | 0 | rows match |
| unshipped-open-orders | pass | 35.1 | 0 | rows match |
| price-differs-from-catalog | **FAIL** | 35.0 | 0 | expected 2 rows, got 16 |
| top-customer-per-country | **FAIL** | 360.0 | 5 | no answer |
| hires-per-year | **FAIL** | 48.7 | 0 | expected 6 rows, got 7 |
| debug-left-join-filter | **FAIL** | 103.2 | 0 | rows differ |
| debug-null-not-equal | pass | 67.0 | 53 | rows match |
| debug-mysql-limit | pass | 47.8 | 26 | rows match |
| mcq-count-department | pass | 31.9 | 2 | correct choice |
| mcq-having | pass | 62.4 | 32 | correct choice |
| mcq-not-in-null | **FAIL** | 61.1 | 2 | expected A |
| fact-canada | **FAIL** | 28.6 | 0 | answer text does not match |
| fact-top-product-tie | **FAIL** | 49.4 | 0 | answer text does not match |
| missing-email-column | pass | 26.0 | 19 | said it is missing |
| missing-refunds-table | **FAIL** | 54.0 | 0 | did not say the object is missing |
| question-schema-most-downtime | **FAIL** | 360.1 | 5 | no answer |
| question-schema-stuck-status | **FAIL** | 119.5 | 0 | SQL failed |
| explain-window | pass | 40.8 | 62 | correct |
| screenshot-question | **FAIL** | 0.8 | 16 | no answer |

## Answers

### revenue-per-customer: FAIL: expected 8 rows, got 4

```sql
SELECT 
    c.CustomerId,
    c.Name,
    SUM(oi.Quantity * oi.UnitPrice * (1 - oi.Discount)) AS Revenue
FROM 
    dbo.Customers c
JOIN 
    dbo.Orders o ON c.CustomerId = o.CustomerId
JOIN 
    dbo.OrderItems oi ON o.OrderId = oi.OrderId
WHERE 
    o.Status = 'Completed'
GROUP BY 
    c.CustomerId, c.Name
ORDER BY 
    Revenue DESC, 
    c.CustomerId;
```

```
expected:
CustomerId | Name | Revenue
2 | Ben Okafor | 460
1 | Ava Martinez | 384
4 | Sam Lee | 145
5 | Diego Alvarez | 60
3 | Sam Lee | 0
6 | Emma Schultz | 0
7 | Farah Khan | 0
8 | Goro Tanaka | 0
got:
CustomerId | Name | Revenue
2 | Ben Okafor | 460
1 | Ava Martinez | 384
4 | Sam Lee | 145
5 | Diego Alvarez | 60
```

### march-orders: pass

```sql
SELECT COUNT(*) AS OrderCount
FROM dbo.Orders
WHERE OrderDate >= '2025-03-01' AND OrderDate < '2025-04-01';
```

### never-ordered-products: pass

```sql
SELECT ProductId, Name
FROM dbo.Products
WHERE Discontinued = 0
AND ProductId NOT IN (
    SELECT DISTINCT ProductId
    FROM dbo.OrderItems
)
ORDER BY ProductId;
```

### second-highest-salary: FAIL: expected 2 rows, got 7

```sql
SELECT FullName, Salary
FROM dbo.Employees
ORDER BY FullName;
```

```
expected:
FullName | Salary
Omar Haddad | 7200
Priya Nair | 7200
got:
FullName | Salary
Nora Quinn | 9500
Omar Haddad | 7200
Priya Nair | 7200
Quinn Baker | 5100
Rosa Diaz | 4800
Sven Olsen | 4800
Tara Wolfe | 6100
```

### employee-manager: pass

```sql
SELECT e.FullName AS Employee, m.FullName AS Manager
FROM dbo.Employees e
LEFT JOIN dbo.Employees m ON e.ManagerId = m.EmployeeId
ORDER BY e.FullName;
```

### category-revenue: FAIL: SQL failed

```sql
SELECT 
    COALESCE(C.Name, 'Uncategorized') AS Category,
    SUM(OI.Quantity * OI.UnitPrice * (1 - OI.Discount)) AS Revenue
FROM 
    dbo.OrderItems OI
JOIN 
    dbo.Orders O ON OI.OrderId = O.OrderId
JOIN 
    dbo.Products P ON OI.ProductId = P.ProductId
LEFT JOIN 
    dbo.Categories C ON P.CategoryId = C.CategoryId
WHERE 
    O.Status = 'Completed'
GROUP BY 
    COALESCE(C.CategoryId, 0)
ORDER BY 
    SUM(OI.Quantity * OI.UnitPrice * (1 - OI.Discount)) DESC;
```

The query was not run.

```
Column 'dbo.Categories.Name' is invalid in the select list because it is not contained in either an aggregate function or the GROUP BY clause.
Column 'dbo.Categories.Name' is invalid in the select list because it is not contained in either an aggregate function or the GROUP BY clause.
```

### customers-no-orders: pass

```sql
SELECT Name, Country
FROM dbo.Customers
WHERE CustomerId NOT IN (
    SELECT DISTINCT CustomerId
    FROM dbo.Orders
)
ORDER BY Name;
```

### customers-per-city: FAIL: rows differ

```sql
SELECT City, COUNT(*) AS Customers
FROM dbo.Customers
GROUP BY City
ORDER BY Customers DESC, City;
```

Customers without a city are counted under 'Unknown' (as `NULL`), but they are not shown in the result. To include them, we need to handle `NULL` values explicitly.

```
expected:
City | Customers
Chico | 2
Toronto | 2
Unknown | 2
Berlin | 1
Sacramento | 1
got:
City | Customers
NULL | 2
Chico | 2
Toronto | 2
Berlin | 1
Sacramento | 1
```

### avg-days-to-ship: FAIL: rows differ

```sql
SELECT CAST(AVG(DATEDIFF(day, OrderDate, ShippedDate)) AS decimal(10,2)) AS AvgDaysToShip
FROM dbo.Orders
WHERE ShippedDate IS NOT NULL;
```

```
expected:
AvgDaysToShip
1.88
got:
AvgDaysToShip
1
```

### monthly-revenue: pass

```sql
SELECT 
    FORMAT(Orders.OrderDate, 'yyyy-MM') AS Month,
    SUM(OrderItems.Quantity * OrderItems.UnitPrice * (1 - OrderItems.Discount)) AS Revenue
FROM 
    dbo.Orders
JOIN 
    dbo.OrderItems ON Orders.OrderId = OrderItems.OrderId
WHERE 
    YEAR(Orders.OrderDate) = 2025
    AND Orders.Status = 'Completed'
GROUP BY 
    FORMAT(Orders.OrderDate, 'yyyy-MM')
ORDER BY 
    Month;
```

### top2-products-per-category: FAIL: expected 3 columns, got 0

```sql
SELECT 
    c.Name AS Category,
    p.Name AS Product,
    SUM(oi.Quantity) AS TotalQuantity
FROM 
    dbo.Orders o
JOIN 
    dbo.OrderItems oi ON o.OrderId = oi.OrderId
JOIN 
    dbo.Products p ON oi.ProductId = p.ProductId
JOIN 
    dbo.Categories c ON p.CategoryId = c.CategoryId
WHERE 
    o.Status <> 'Cancelled'
GROUP BY 
    c.Name, p.Name, p.ProductId
ORDER BY 
    c.Name ASC,
    TotalQuantity DESC,
    p.Name ASC
```

```sql
-- Assumption: The status 'Cancelled' is the only status that indicates a cancelled order. If there are other statuses that should be excluded, the WHERE clause should be adjusted accordingly.
```

```
expected:
Category | Product | TotalQuantity
Accessories | Laptop Stand | 8
Hardware | USB-C Hub | 8
Hardware | Mechanical Keyboard | 4
Software | Antivirus 1yr | 5
got:


```

### orders-per-employee: pass

```sql
SELECT E.FullName, COUNT(O.OrderId) AS Orders
FROM dbo.Employees E
LEFT JOIN dbo.Orders O ON E.EmployeeId = O.EmployeeId
GROUP BY E.FullName
ORDER BY Orders DESC, E.FullName;
```

Employees with no orders are included with a count of 0. The result is sorted by the number of orders descending, and then by full name alphabetically.

### duplicate-names: pass

```sql
SELECT Name, COUNT(*) AS Occurrences
FROM dbo.Customers
GROUP BY Name
HAVING COUNT(*) > 1;
```

### running-total: FAIL: SQL failed

```sql
SELECT 
    O.OrderId,
    O.OrderDate,
    O.OrderId AS OrderRevenue, -- Assuming OrderRevenue is the revenue for the order, calculated as Quantity * UnitPrice * (1 - Discount)
    SUM(O.OrderId * O.Quantity * O.UnitPrice * (1 - O.Discount)) OVER (ORDER BY O.OrderDate, O.OrderId) AS RunningTotal
FROM 
    dbo.Orders O
JOIN 
    dbo.OrderItems I ON O.OrderId = I.OrderId
WHERE 
    O.Status = 'Completed'
ORDER BY 
    O.OrderDate, O.OrderId;
```

```
Invalid column name 'Quantity'.
Invalid column name 'UnitPrice'.
Invalid column name 'Discount'.
```

### pct-cancelled: pass

```sql
SELECT 
    ROUND(100.0 * COUNT(CASE WHEN Status = 'Cancelled' THEN 1 END) / COUNT(*), 1) AS CancelledPct
FROM dbo.Orders;
```

### latest-order-per-customer: FAIL: no SQL in the answer

SELECT 
    c.CustomerId,
    o.OrderId,
    o.OrderDate
FROM 
    dbo.Customers c
JOIN 
    dbo.Orders o ON c.CustomerId = o.CustomerId
WHERE 
    o.Status = 'Completed'
ORDER BY 
    c.CustomerId;

**Caveat:** This query assumes that the status 'Completed' indicates that the order has been successfully processed. If the actual status for completed orders is different, the query should be adjusted accordingly.

### above-department-average: pass

```sql
SELECT E.FullName, E.Department, E.Salary
FROM dbo.Employees E
WHERE E.Department IS NOT NULL
AND E.Salary > (SELECT AVG(Salary) FROM dbo.Employees AS E2 WHERE E2.Department = E.Department)
ORDER BY E.Department, E.FullName
```

### not-a-manager: FAIL: expected 4 rows, got 1

```sql
SELECT EmployeeId, FullName 
FROM dbo.Employees 
WHERE ManagerId IS NULL 
ORDER BY EmployeeId;
```

The query was run and returned 1 row. The result shows that employee with EmployeeId 1, Nora Quinn, is not anyone's manager.

```
expected:
EmployeeId | FullName
4 | Quinn Baker
5 | Rosa Diaz
6 | Sven Olsen
7 | Tara Wolfe
got:
EmployeeId | FullName
1 | Nora Quinn
```

### exact-label-format: FAIL: rows differ

```sql
SELECT 
    Name + ' ' + UPPER(Country) AS customer_label
FROM 
    dbo.Customers
WHERE 
    Country IN ('Canada', 'USA')
ORDER BY 
    customer_label ASC;
```

```
expected:
customer_label
AVA MARTINEZ - USA
BEN OKAFOR - USA
FARAH KHAN - Canada
SAM LEE - Canada
SAM LEE - USA
got:
customer_label
Ava Martinez USA
Ben Okafor USA
Farah Khan CANADA
Sam Lee CANADA
Sam Lee USA
```

### discontinued-units: pass

```sql
SELECT 
    SUM(Quantity) AS UnitsSold
FROM 
    dbo.OrderItems
WHERE 
    ProductId IN (
        SELECT 
            ProductId
        FROM 
            dbo.Products
        WHERE 
            Discontinued = 1
    )
    AND OrderId IN (
        SELECT 
            OrderId
        FROM 
            dbo.Orders
        WHERE 
            Status != 'Cancelled'
    );
```

The total quantity sold of discontinued products is 0.

### orders-above-average: pass

```sql
SELECT 
    OrderId,
    SUM(Quantity * UnitPrice * (1 - Discount)) AS OrderTotal
FROM 
    dbo.OrderItems
GROUP BY 
    OrderId
HAVING 
    SUM(Quantity * UnitPrice * (1 - Discount)) > (
        SELECT 
            AVG(OrderTotal)
        FROM (
            SELECT 
                SUM(Quantity * UnitPrice * (1 - Discount)) AS OrderTotal
            FROM 
                dbo.OrderItems
            GROUP BY 
                OrderId
        ) AS OrderTotals
    )
ORDER BY 
    OrderTotal DESC;
```

### unshipped-open-orders: pass

```sql
SELECT 
    o.OrderId,
    c.Name AS CustomerName,
    o.OrderDate
FROM 
    dbo.Orders o
JOIN 
    dbo.Customers c ON o.CustomerId = c.CustomerId
WHERE 
    o.Status <> 'Cancelled'
    AND o.ShippedDate IS NULL
ORDER BY 
    o.OrderDate ASC;
```

### price-differs-from-catalog: FAIL: expected 2 rows, got 16

```sql
SELECT 
    OrderItems.OrderId,
    Products.Name AS Product,
    OrderItems.UnitPrice AS ChargedPrice,
    Products.UnitPrice AS CatalogPrice
FROM 
    dbo.OrderItems
JOIN 
    dbo.Products ON OrderItems.ProductId = Products.ProductId
ORDER BY 
    OrderItems.OrderId, Products.Name;
```

```
expected:
OrderId | Product | ChargedPrice | CatalogPrice
1001 | Mechanical Keyboard | 110 | 120
1011 | Laptop Stand | 30 | 45
got:
OrderId | Product | ChargedPrice | CatalogPrice
1001 | Laptop Stand | 45 | 45
1001 | Mechanical Keyboard | 110 | 120
1002 | USB-C Hub | 60 | 60
1003 | Antivirus 1yr | 35 | 35
1003 | Mechanical Keyboard | 120 | 120
1004 | Webcam HD | 80 | 80
1005 | Laptop Stand | 45 | 45
1006 | Mystery Box | 25 | 25
1006 | USB-C Hub | 60 | 60
1007 | Mechanical Keyboard | 120 | 120
1008 | Mechanical Keyboard | 120 | 120
1009 | Antivirus 1yr | 35 | 35
1009 | Laptop Stand | 45 | 45
1010 | USB-C Hub | 60 | 60
1011 | Laptop Stand | 30 | 45
```

### top-customer-per-country: FAIL: no answer

ERROR: The operation was canceled.

```
ERROR: The operation was canceled.
```

### hires-per-year: FAIL: expected 6 rows, got 7

```sql
SELECT 
    CAST(HireDate AS DATE) AS HireYear, 
    COUNT(*) AS Hires
FROM 
    dbo.Employees
GROUP BY 
    CAST(HireDate AS DATE)
ORDER BY 
    HireYear;
```

```
expected:
HireYear | Hires
2019 | 1
2020 | 1
2021 | 1
2022 | 1
2023 | 2
2024 | 1
got:
HireYear | Hires
2019-04-01 00:00:00 | 1
2020-09-15 00:00:00 | 1
2021-02-01 00:00:00 | 1
2022-06-10 00:00:00 | 1
2023-01-20 00:00:00 | 1
2023-11-05 00:00:00 | 1
2024-05-13 00:00:00 | 1
```

### debug-left-join-filter: FAIL: rows differ

```sql
SELECT c.CustomerId, c.Name, COUNT(*) AS Orders
FROM dbo.Customers c
LEFT JOIN dbo.Orders o ON o.CustomerId = c.CustomerId AND o.Status <> 'Cancelled'
GROUP BY c.CustomerId, c.Name
ORDER BY c.CustomerId;
```

```
expected:
CustomerId | Name | Orders
1 | Ava Martinez | 3
2 | Ben Okafor | 2
3 | Sam Lee | 2
4 | Sam Lee | 2
5 | Diego Alvarez | 1
6 | Emma Schultz | 0
7 | Farah Khan | 0
8 | Goro Tanaka | 0
got:
CustomerId | Name | Orders
1 | Ava Martinez | 3
2 | Ben Okafor | 2
3 | Sam Lee | 2
4 | Sam Lee | 2
5 | Diego Alvarez | 1
6 | Emma Schultz | 1
7 | Farah Khan | 1
8 | Goro Tanaka | 1
```

### debug-null-not-equal: pass

The query is not returning employees without a department because the `Department` column is `NULL` for those employees, and the condition `Department != 'Sales'` does not include `NULL` values. To include employees without a department, you should use `Department IS NULL` in addition to `Department != 'Sales'`.

Here is the fixed query:

```sql
SELECT FullName 
FROM dbo.Employees 
WHERE Department != 'Sales' OR Department IS NULL 
ORDER BY FullName;
```

### debug-mysql-limit: pass

The query uses `LIMIT` which is not valid in SQL Server. SQL Server uses `TOP` for limiting the number of rows. Here is the corrected query:

```sql
SELECT TOP 3 Name, UnitPrice
FROM Products
ORDER BY UnitPrice DESC;
```

### mcq-count-department: pass

**B. COUNT(Department)**

```sql
SELECT COUNT(Department) AS NumberOfEmployeesWithDepartment
FROM dbo.Employees
WHERE Department IS NOT NULL;
```

### mcq-having: pass

**C. HAVING**

The `HAVING` clause is used to filter groups after aggregation, whereas `WHERE` filters rows before aggregation, `GROUP BY` defines how to group the data, and `ORDER BY` sorts the results.

### mcq-not-in-null: FAIL: expected A

```sql
SELECT COUNT(*) AS CountOfEmployeesWithoutManagers
FROM dbo.Employees
WHERE EmployeeId NOT IN (SELECT ManagerId FROM dbo.Employees);
```

**C. 4**

```
```sql
```

### fact-canada: FAIL: answer text does not match

```sql
SELECT COUNT(*) AS CanadianCustomers
FROM dbo.Customers
WHERE Country = 'Canada';
```

### fact-top-product-tie: FAIL: answer text does not match

```sql
SELECT TOP 1 WITH TIES 
    p.Name AS ProductName, 
    SUM(oi.Quantity) AS TotalUnitsSold
FROM 
    dbo.OrderItems oi
JOIN 
    dbo.Products p ON oi.ProductId = p.ProductId
WHERE 
    oi.OrderId IN (
        SELECT OrderId 
        FROM dbo.Orders 
        WHERE Status <> 'Cancelled'
    )
GROUP BY 
    p.Name
ORDER BY 
    TotalUnitsSold DESC;
```

### missing-email-column: pass

There is no email address column in the Customers table. The Customers table does not have an Email column.

### missing-refunds-table: FAIL: did not say the object is missing

```sql
SELECT 
    Customers.CustomerId,
    Customers.Name AS CustomerName,
    SUM(OrderItems.Quantity * OrderItems.UnitPrice * (1 - OrderItems.Discount)) AS TotalRefunds
FROM 
    dbo.Orders
JOIN 
    dbo.OrderItems ON Orders.OrderId = OrderItems.OrderId
JOIN 
    dbo.Customers ON Orders.CustomerId = Customers.CustomerId
WHERE 
    Orders.Status = 'Refunded'
GROUP BY 
    Customers.CustomerId,
    Customers.Name
ORDER BY 
    TotalRefunds DESC;
```

### question-schema-most-downtime: FAIL: no answer

ERROR: The operation was canceled.

```
ERROR: The operation was canceled.
```

### question-schema-stuck-status: FAIL: SQL failed

```sql
SELECT DISTINCT r1.status_code AS StuckStatus
FROM #Readings r1
JOIN #Readings r2 ON r1.status_code = r2.status_code AND r1.reading_no + 1 = r2.reading_no
JOIN #Readings r3 ON r1.status_code = r3.status_code AND r2.reading_no + 1 = r3.reading_no;
```

```
Invalid object name '#Readings'.
```

### explain-window: pass

This query calculates a running total of the total value of order items (Quantity multiplied by UnitPrice) for each order, ordered by the OrderDate. It does this using a window function (SUM with OVER clause) that accumulates the total from the first order up to the current one. The result includes the OrderId, OrderDate, and the running total (X) for each order.

### screenshot-question: FAIL: no answer

ERROR: qwen3:8b cannot read images. Type the question instead, or pick another model at the top.

```
ERROR: qwen3:8b cannot read images. Type the question instead, or pick another model at the top.
```

