-- EvalShop: the database behind the SQL accuracy suite (test/eval/cases.json).
-- Small on purpose, and full of the traps that make plausible SQL return wrong rows:
-- two customers with the same name, NULL cities and departments, customers without orders, an order without lines,
-- order times late on a month's last day, line prices that differ from catalog prices, salary ties, a self-referencing manager.
IF DB_ID('EvalShop') IS NOT NULL
BEGIN
    ALTER DATABASE EvalShop SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE EvalShop;
END
GO
CREATE DATABASE EvalShop;
GO
IF DB_ID('EvalScratch') IS NULL CREATE DATABASE EvalScratch; -- empty; holds the throwaway tables of "schema in the question" cases
GO
USE EvalShop;
GO
CREATE TABLE dbo.Categories (
    CategoryId int NOT NULL PRIMARY KEY,
    Name nvarchar(50) NOT NULL
);
CREATE TABLE dbo.Products (
    ProductId int NOT NULL PRIMARY KEY,
    Name nvarchar(100) NOT NULL,
    CategoryId int NULL REFERENCES dbo.Categories(CategoryId),
    UnitPrice decimal(10,2) NOT NULL,
    Discontinued bit NOT NULL DEFAULT 0
);
CREATE TABLE dbo.Employees (
    EmployeeId int NOT NULL PRIMARY KEY,
    FullName nvarchar(100) NOT NULL,
    ManagerId int NULL REFERENCES dbo.Employees(EmployeeId),
    HireDate date NOT NULL,
    Salary decimal(10,2) NOT NULL,
    Department nvarchar(50) NULL
);
CREATE TABLE dbo.Customers (
    CustomerId int NOT NULL PRIMARY KEY,
    Name nvarchar(100) NOT NULL,
    City nvarchar(60) NULL,
    Country nvarchar(60) NOT NULL,
    SignupDate date NOT NULL
);
CREATE TABLE dbo.Orders (
    OrderId int NOT NULL PRIMARY KEY,
    CustomerId int NOT NULL REFERENCES dbo.Customers(CustomerId),
    EmployeeId int NULL REFERENCES dbo.Employees(EmployeeId),
    OrderDate datetime2(0) NOT NULL,
    ShippedDate datetime2(0) NULL,
    Status varchar(20) NOT NULL -- Completed, Shipped, Pending, Cancelled
);
CREATE TABLE dbo.OrderItems (
    OrderId int NOT NULL REFERENCES dbo.Orders(OrderId),
    ProductId int NOT NULL REFERENCES dbo.Products(ProductId),
    Quantity int NOT NULL,
    UnitPrice decimal(10,2) NOT NULL, -- price charged on this line; can differ from Products.UnitPrice
    Discount decimal(4,2) NOT NULL DEFAULT 0, -- fraction, 0.10 = 10% off
    PRIMARY KEY (OrderId, ProductId)
);
GO
INSERT dbo.Categories VALUES (1, N'Hardware'), (2, N'Software'), (3, N'Accessories'), (4, N'Services');

INSERT dbo.Products VALUES
    (1, N'Laptop Stand', 3, 45.00, 0),
    (2, N'Mechanical Keyboard', 1, 120.00, 0),
    (3, N'USB-C Hub', 1, 60.00, 0),
    (4, N'Antivirus 1yr', 2, 35.00, 0),
    (5, N'Webcam HD', 1, 80.00, 1),
    (6, N'Mystery Box', NULL, 25.00, 0),
    (7, N'Monitor Arm', 3, 95.00, 0);

INSERT dbo.Employees VALUES
    (1, N'Nora Quinn', NULL, '2019-04-01', 9500.00, N'Management'),
    (2, N'Omar Haddad', 1, '2020-09-15', 7200.00, N'Sales'),
    (3, N'Priya Nair', 1, '2021-02-01', 7200.00, N'Sales'),
    (4, N'Quinn Baker', 2, '2022-06-10', 5100.00, N'Sales'),
    (5, N'Rosa Diaz', 2, '2023-01-20', 4800.00, N'Support'),
    (6, N'Sven Olsen', 3, '2023-11-05', 4800.00, NULL),
    (7, N'Tara Wolfe', 3, '2024-05-13', 6100.00, N'Support');

INSERT dbo.Customers VALUES
    (1, N'Ava Martinez', N'Chico', N'USA', '2024-01-15'),
    (2, N'Ben Okafor', N'Sacramento', N'USA', '2024-03-02'),
    (3, N'Sam Lee', N'Chico', N'USA', '2024-06-20'),
    (4, N'Sam Lee', N'Toronto', N'Canada', '2024-08-05'),
    (5, N'Diego Alvarez', NULL, N'Mexico', '2025-02-11'),
    (6, N'Emma Schultz', N'Berlin', N'Germany', '2025-07-30'),
    (7, N'Farah Khan', N'Toronto', N'Canada', '2025-01-09'),
    (8, N'Goro Tanaka', NULL, N'Japan', '2024-11-11');

INSERT dbo.Orders VALUES
    (1001, 1, 2, '2025-01-05 09:15:00', '2025-01-07 10:00:00', 'Completed'),
    (1002, 1, 2, '2025-03-31 18:30:00', '2025-04-02 09:00:00', 'Completed'),
    (1003, 2, 3, '2025-02-01 11:00:00', '2025-02-03 15:00:00', 'Completed'),
    (1004, 3, 4, '2025-03-10 14:20:00', NULL, 'Pending'),
    (1005, 3, 4, '2025-03-15 08:05:00', '2025-03-16 12:00:00', 'Shipped'),
    (1006, 4, 3, '2025-04-09 16:45:00', '2025-04-11 10:30:00', 'Completed'),
    (1007, 5, NULL, '2025-04-22 10:10:00', '2025-04-25 13:00:00', 'Completed'),
    (1008, 7, 2, '2025-05-02 12:00:00', NULL, 'Cancelled'),
    (1009, 2, 3, '2025-05-20 17:50:00', '2025-05-22 09:00:00', 'Completed'),
    (1010, 4, 4, '2025-06-30 23:59:00', NULL, 'Pending'),
    (1011, 1, 2, '2025-06-11 13:00:00', '2025-06-12 13:00:00', 'Completed'),
    (1012, 2, NULL, '2025-07-04 09:00:00', NULL, 'Cancelled');

INSERT dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice, Discount) VALUES
    (1001, 2, 1, 110.00, 0), (1001, 1, 2, 45.00, 0),
    (1002, 3, 1, 60.00, 0.10),
    (1003, 2, 2, 120.00, 0), (1003, 4, 3, 35.00, 0),
    (1004, 5, 1, 80.00, 0),
    (1005, 1, 4, 45.00, 0.25),
    (1006, 3, 2, 60.00, 0), (1006, 6, 1, 25.00, 0),
    (1007, 2, 1, 120.00, 0.50),
    (1008, 2, 3, 120.00, 0),
    (1009, 4, 2, 35.00, 0), (1009, 1, 1, 45.00, 0),
    (1010, 3, 5, 60.00, 0),
    (1011, 6, 4, 25.00, 0), (1011, 1, 1, 30.00, 0);
GO
