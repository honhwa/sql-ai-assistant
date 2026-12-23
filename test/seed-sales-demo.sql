-- Small sample database for testing the assistant against the Docker test server.
IF DB_ID('SalesDemo') IS NOT NULL DROP DATABASE SalesDemo;
GO
CREATE DATABASE SalesDemo;
GO
USE SalesDemo;
GO
CREATE TABLE dbo.Customers (
    CustomerId int IDENTITY PRIMARY KEY,
    Name nvarchar(100) NOT NULL,
    City nvarchar(60) NOT NULL,
    JoinedOn date NOT NULL
);
CREATE TABLE dbo.Orders (
    OrderId int IDENTITY PRIMARY KEY,
    CustomerId int NOT NULL REFERENCES dbo.Customers(CustomerId),
    OrderDate date NOT NULL,
    Amount decimal(10,2) NOT NULL
);
INSERT dbo.Customers (Name, City, JoinedOn) VALUES
    (N'Ava Martinez', N'Chico', '2024-01-15'),
    (N'Ben Okafor', N'Sacramento', '2024-03-02'),
    (N'Chloe Nguyen', N'Chico', '2024-06-20'),
    (N'Diego Alvarez', N'Redding', '2025-02-11'),
    (N'Emma Schultz', N'Sacramento', '2025-07-30');
INSERT dbo.Orders (CustomerId, OrderDate, Amount) VALUES
    (1, '2025-01-05', 120.00), (1, '2025-03-17', 75.50), (2, '2025-02-01', 310.25),
    (3, '2025-04-09', 42.00), (3, '2025-05-22', 89.99), (3, '2025-08-14', 150.00),
    (4, '2025-06-30', 500.00), (5, '2025-09-03', 18.75), (2, '2025-10-01', 64.10);
GO
