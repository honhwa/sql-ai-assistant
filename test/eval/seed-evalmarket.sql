-- EvalMarket: the larger database behind test/eval/cases-hard.json. MarketData.cs fills it with generated rows.
-- It is created twice with different rows. The assistant only sees the first copy; answers are graded on both.
CREATE TABLE dbo.Stores (
    StoreId int NOT NULL PRIMARY KEY,
    StoreName nvarchar(50) NOT NULL,
    City nvarchar(50) NULL,
    OpenedOn date NOT NULL
);
CREATE TABLE dbo.Brands (
    BrandId int NOT NULL PRIMARY KEY,
    BrandName nvarchar(50) NOT NULL
);
CREATE TABLE dbo.Categories (
    CategoryId int NOT NULL PRIMARY KEY,
    CategoryName nvarchar(50) NOT NULL,
    ParentCategoryId int NULL REFERENCES dbo.Categories(CategoryId)
);
CREATE TABLE dbo.Products (
    ProductId int NOT NULL PRIMARY KEY,
    ProductName nvarchar(80) NOT NULL,
    BrandId int NULL REFERENCES dbo.Brands(BrandId),
    CategoryId int NOT NULL REFERENCES dbo.Categories(CategoryId),
    ListPrice decimal(10,2) NOT NULL,
    RetiredOn date NULL
);
CREATE TABLE dbo.PriceHistory (
    ProductId int NOT NULL REFERENCES dbo.Products(ProductId),
    EffectiveFrom date NOT NULL,
    Price decimal(10,2) NOT NULL,
    PRIMARY KEY (ProductId, EffectiveFrom)
);
CREATE TABLE dbo.Customers (
    CustomerId int NOT NULL PRIMARY KEY,
    FullName nvarchar(80) NOT NULL,
    Email nvarchar(120) NULL,
    Tier varchar(10) NOT NULL CHECK (Tier IN ('Basic', 'Plus', 'Pro')),
    ReferredBy int NULL REFERENCES dbo.Customers(CustomerId),
    JoinedOn date NOT NULL
);
CREATE TABLE dbo.Memberships (
    CustomerId int NOT NULL REFERENCES dbo.Customers(CustomerId),
    StartDate date NOT NULL,
    EndDate date NULL,
    PRIMARY KEY (CustomerId, StartDate)
);
CREATE TABLE dbo.Orders (
    OrderId int NOT NULL PRIMARY KEY,
    CustomerId int NOT NULL REFERENCES dbo.Customers(CustomerId),
    StoreId int NULL REFERENCES dbo.Stores(StoreId),
    PlacedAt datetime2(0) NOT NULL,
    Status varchar(12) NOT NULL CHECK (Status IN ('Completed', 'Shipped', 'Pending', 'Cancelled'))
);
CREATE TABLE dbo.OrderLines (
    OrderId int NOT NULL REFERENCES dbo.Orders(OrderId),
    LineNumber int NOT NULL,
    ProductId int NOT NULL REFERENCES dbo.Products(ProductId),
    Quantity int NOT NULL,
    UnitPrice decimal(10,2) NOT NULL,
    DiscountPct int NOT NULL,
    PRIMARY KEY (OrderId, LineNumber)
);
CREATE TABLE dbo.Payments (
    PaymentId int NOT NULL PRIMARY KEY,
    OrderId int NOT NULL REFERENCES dbo.Orders(OrderId),
    PaidAt datetime2(0) NOT NULL,
    Amount decimal(12,2) NOT NULL,
    Method varchar(12) NOT NULL
);
CREATE TABLE dbo.Shipments (
    ShipmentId int NOT NULL PRIMARY KEY,
    OrderId int NOT NULL REFERENCES dbo.Orders(OrderId),
    ShippedAt datetime2(0) NOT NULL,
    DeliveredAt datetime2(0) NULL
);
CREATE TABLE dbo.Returns (
    ReturnId int NOT NULL PRIMARY KEY,
    OrderId int NOT NULL,
    LineNumber int NOT NULL,
    ReturnedOn date NOT NULL,
    Quantity int NOT NULL,
    Reason varchar(20) NOT NULL,
    FOREIGN KEY (OrderId, LineNumber) REFERENCES dbo.OrderLines(OrderId, LineNumber)
);
CREATE TABLE dbo.Reviews (
    ReviewId int NOT NULL PRIMARY KEY,
    ProductId int NOT NULL REFERENCES dbo.Products(ProductId),
    CustomerId int NOT NULL REFERENCES dbo.Customers(CustomerId),
    Rating int NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    PostedAt datetime2(0) NOT NULL
);
CREATE TABLE dbo.Posts (
    PostId int NOT NULL PRIMARY KEY,
    CustomerId int NOT NULL REFERENCES dbo.Customers(CustomerId),
    PostedAt datetime2(0) NOT NULL,
    ReplyTo int NULL REFERENCES dbo.Posts(PostId),
    RepostOf int NULL REFERENCES dbo.Posts(PostId)
);
