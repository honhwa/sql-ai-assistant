-- MentionDemo: a small database with all four kinds of objects, for trying the @ reference list.
IF DB_ID('MentionDemo') IS NOT NULL
BEGIN
    ALTER DATABASE MentionDemo SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MentionDemo;
END
GO
CREATE DATABASE MentionDemo;
GO
USE MentionDemo;
GO
CREATE SCHEMA sales;
GO
CREATE TABLE dbo.Customers (CustomerId int PRIMARY KEY, Name nvarchar(100) NOT NULL, City nvarchar(60) NULL);
CREATE TABLE dbo.Orders (OrderId int PRIMARY KEY, CustomerId int NOT NULL REFERENCES dbo.Customers(CustomerId), OrderDate date NOT NULL, Total decimal(10,2) NOT NULL);
CREATE TABLE dbo.[Order Details] (OrderId int NOT NULL REFERENCES dbo.Orders(OrderId), Line int NOT NULL, Sku nvarchar(20) NOT NULL, Quantity int NOT NULL, PRIMARY KEY (OrderId, Line));
CREATE TABLE sales.Targets (Year int PRIMARY KEY, Amount decimal(12,2) NOT NULL);
GO
INSERT dbo.Customers VALUES (1, N'Ava Martinez', N'Chico'), (2, N'Ben Okafor', N'Sacramento'), (3, N'Chloe Nguyen', NULL);
INSERT dbo.Orders VALUES (1, 1, '2025-01-05', 120.00), (2, 1, '2025-03-17', 75.50), (3, 2, '2025-02-01', 310.25);
INSERT dbo.[Order Details] VALUES (1, 1, N'KB-100', 1), (1, 2, N'ST-200', 2), (3, 1, N'KB-100', 3);
INSERT sales.Targets VALUES (2025, 1000.00);
GO
CREATE VIEW dbo.vwCustomerSpend AS
    SELECT c.CustomerId, c.Name, COALESCE(SUM(o.Total), 0) AS Spend
    FROM dbo.Customers c LEFT JOIN dbo.Orders o ON o.CustomerId = c.CustomerId
    GROUP BY c.CustomerId, c.Name;
GO
CREATE FUNCTION dbo.fnOrderCount (@CustomerId int) RETURNS int AS
BEGIN
    RETURN (SELECT COUNT(*) FROM dbo.Orders WHERE CustomerId = @CustomerId);
END;
GO
CREATE PROCEDURE dbo.usp_TopCustomers @Top int = 3 AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Top) CustomerId, Name, Spend FROM dbo.vwCustomerSpend ORDER BY Spend DESC, CustomerId;
END;
GO
