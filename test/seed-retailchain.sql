-- RetailChain: a generated national retail chain, for showing the assistant on a large database.
-- 44 tables in 8 schemas, 250,000 customers, 1.5 million orders. All rows are made up. The same script always gives the same rows.
-- Data covers December 1, 2024 to November 30, 2026. Building it takes a few minutes and about 1 GB.
IF DB_ID('RetailChain') IS NOT NULL BEGIN ALTER DATABASE RetailChain SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE RetailChain; END
GO
CREATE DATABASE RetailChain;
GO
ALTER DATABASE RetailChain SET RECOVERY SIMPLE;
GO
USE RetailChain;
GO
CREATE SCHEMA Geo;
GO
CREATE SCHEMA Crm;
GO
CREATE SCHEMA Catalog;
GO
CREATE SCHEMA Sales;
GO
CREATE SCHEMA Stock;
GO
CREATE SCHEMA Support;
GO
CREATE SCHEMA Marketing;
GO
CREATE SCHEMA Hr;
GO
-- Repeatable random numbers: five values from 0 to 16,777,215 for each row.
CREATE FUNCTION dbo.Rnd(@salt int, @n bigint) RETURNS TABLE AS RETURN
    SELECT CAST(SUBSTRING(h, 1, 3) AS int) a, CAST(SUBSTRING(h, 4, 3) AS int) b, CAST(SUBSTRING(h, 7, 3) AS int) c, CAST(SUBSTRING(h, 10, 3) AS int) d, CAST(SUBSTRING(h, 13, 3) AS int) e
    FROM (SELECT HASHBYTES('MD5', CONCAT(@salt, '-', @n)) h) x;
GO
CREATE TABLE Geo.Regions (RegionId int PRIMARY KEY, RegionName nvarchar(40) NOT NULL);
CREATE TABLE Geo.States (StateId int PRIMARY KEY, StateCode char(2) NOT NULL, StateName nvarchar(40) NOT NULL, RegionId int NOT NULL REFERENCES Geo.Regions);
CREATE TABLE Geo.Cities (CityId int PRIMARY KEY, CityName nvarchar(60) NOT NULL, StateId int NOT NULL REFERENCES Geo.States, Population int NULL);
CREATE TABLE Geo.TaxRates (StateId int NOT NULL REFERENCES Geo.States, EffectiveFrom date NOT NULL, RatePct decimal(5,2) NOT NULL, PRIMARY KEY (StateId, EffectiveFrom));

CREATE TABLE Hr.Departments (DepartmentId int PRIMARY KEY, DepartmentName nvarchar(60) NOT NULL, ParentDepartmentId int NULL REFERENCES Hr.Departments);
CREATE TABLE Hr.Positions (PositionId int PRIMARY KEY, Title nvarchar(60) NOT NULL, MinHourlyRate decimal(8,2) NOT NULL, MaxHourlyRate decimal(8,2) NOT NULL);
CREATE TABLE Sales.Stores (StoreId int PRIMARY KEY, StoreName nvarchar(80) NOT NULL, CityId int NOT NULL REFERENCES Geo.Cities, OpenedOn date NOT NULL, ClosedOn date NULL, FloorAreaSqFt int NOT NULL, Format varchar(20) NOT NULL, Phone varchar(20) NULL);
CREATE TABLE Hr.Employees (EmployeeId int PRIMARY KEY, FirstName nvarchar(40) NOT NULL, LastName nvarchar(40) NOT NULL, DepartmentId int NOT NULL REFERENCES Hr.Departments, PositionId int NOT NULL REFERENCES Hr.Positions, StoreId int NULL REFERENCES Sales.Stores, ManagerId int NULL REFERENCES Hr.Employees, HiredOn date NOT NULL, LeftOn date NULL, HourlyRate decimal(8,2) NOT NULL);
CREATE TABLE Hr.Shifts (ShiftId int PRIMARY KEY, EmployeeId int NOT NULL REFERENCES Hr.Employees, StoreId int NOT NULL REFERENCES Sales.Stores, StartsAt datetime2(0) NOT NULL, EndsAt datetime2(0) NOT NULL);

CREATE TABLE Crm.Segments (SegmentId int PRIMARY KEY, SegmentName nvarchar(40) NOT NULL);
CREATE TABLE Crm.Customers (CustomerId int PRIMARY KEY, FirstName nvarchar(40) NOT NULL, LastName nvarchar(40) NOT NULL, Email nvarchar(120) NULL, Phone varchar(20) NULL, BirthDate date NULL, SegmentId int NOT NULL REFERENCES Crm.Segments, HomeStoreId int NULL REFERENCES Sales.Stores, CreatedAt datetime2(0) NOT NULL, ReferredByCustomerId int NULL REFERENCES Crm.Customers, PreferredLanguage char(2) NOT NULL, MarketingOptIn bit NOT NULL, IsActive bit NOT NULL);
CREATE TABLE Crm.Addresses (AddressId int PRIMARY KEY, CustomerId int NOT NULL REFERENCES Crm.Customers, CityId int NOT NULL REFERENCES Geo.Cities, Street nvarchar(80) NOT NULL, PostalCode char(5) NOT NULL, IsPrimary bit NOT NULL, ValidFrom date NOT NULL);
CREATE TABLE Crm.LoyaltyTiers (TierId int PRIMARY KEY, TierName nvarchar(20) NOT NULL, PointsRequired int NOT NULL, DiscountPct decimal(5,2) NOT NULL);
CREATE TABLE Crm.LoyaltyAccounts (CustomerId int PRIMARY KEY REFERENCES Crm.Customers, TierId int NOT NULL REFERENCES Crm.LoyaltyTiers, PointsBalance int NOT NULL, JoinedOn date NOT NULL);
CREATE TABLE Crm.Consents (CustomerId int NOT NULL REFERENCES Crm.Customers, Channel varchar(10) NOT NULL, GrantedAt datetime2(0) NOT NULL, RevokedAt datetime2(0) NULL, PRIMARY KEY (CustomerId, Channel));

CREATE TABLE Catalog.Categories (CategoryId int PRIMARY KEY, CategoryName nvarchar(60) NOT NULL, ParentCategoryId int NULL REFERENCES Catalog.Categories);
CREATE TABLE Catalog.Brands (BrandId int PRIMARY KEY, BrandName nvarchar(60) NOT NULL, IsOwnBrand bit NOT NULL);
CREATE TABLE Catalog.Suppliers (SupplierId int PRIMARY KEY, SupplierName nvarchar(80) NOT NULL, CityId int NULL REFERENCES Geo.Cities, LeadTimeDays int NOT NULL);
CREATE TABLE Catalog.Products (ProductId int PRIMARY KEY, Sku varchar(20) NOT NULL UNIQUE, ProductName nvarchar(100) NOT NULL, CategoryId int NOT NULL REFERENCES Catalog.Categories, BrandId int NULL REFERENCES Catalog.Brands, ListPrice decimal(10,2) NOT NULL, UnitCost decimal(10,2) NOT NULL, WeightGrams int NULL, LaunchedOn date NOT NULL, DiscontinuedOn date NULL, WarrantyMonths int NULL);
CREATE TABLE Catalog.ProductSuppliers (ProductId int NOT NULL REFERENCES Catalog.Products, SupplierId int NOT NULL REFERENCES Catalog.Suppliers, SupplierPrice decimal(10,2) NOT NULL, PRIMARY KEY (ProductId, SupplierId));
CREATE TABLE Catalog.PriceHistory (ProductId int NOT NULL REFERENCES Catalog.Products, EffectiveFrom date NOT NULL, Price decimal(10,2) NOT NULL, PRIMARY KEY (ProductId, EffectiveFrom));
CREATE TABLE Catalog.Reviews (ReviewId int PRIMARY KEY, ProductId int NOT NULL REFERENCES Catalog.Products, CustomerId int NOT NULL REFERENCES Crm.Customers, Rating tinyint NOT NULL, PostedAt datetime2(0) NOT NULL);

CREATE TABLE Marketing.Campaigns (CampaignId int PRIMARY KEY, CampaignName nvarchar(80) NOT NULL, Channel varchar(10) NOT NULL, StartsOn date NOT NULL, EndsOn date NOT NULL, Budget decimal(12,2) NOT NULL);
CREATE TABLE Marketing.Promotions (PromotionId int PRIMARY KEY, CampaignId int NULL REFERENCES Marketing.Campaigns, Code varchar(20) NOT NULL, DiscountPct int NOT NULL, StartsOn date NOT NULL, EndsOn date NOT NULL);
CREATE TABLE Marketing.EmailSends (SendId int PRIMARY KEY, CampaignId int NOT NULL REFERENCES Marketing.Campaigns, CustomerId int NOT NULL REFERENCES Crm.Customers, SentAt datetime2(0) NOT NULL, OpenedAt datetime2(0) NULL, ClickedAt datetime2(0) NULL);

CREATE TABLE Sales.Channels (ChannelId int PRIMARY KEY, ChannelName varchar(20) NOT NULL);
CREATE TABLE Sales.PaymentMethods (PaymentMethodId int PRIMARY KEY, MethodName varchar(20) NOT NULL);
CREATE TABLE Sales.Orders (OrderId int PRIMARY KEY, CustomerId int NOT NULL REFERENCES Crm.Customers, StoreId int NULL REFERENCES Sales.Stores, ChannelId int NOT NULL REFERENCES Sales.Channels, PlacedAt datetime2(0) NOT NULL, Status varchar(12) NOT NULL, PromotionId int NULL REFERENCES Marketing.Promotions, ShippingFee decimal(8,2) NOT NULL);
CREATE TABLE Sales.OrderLines (OrderId int NOT NULL REFERENCES Sales.Orders, LineNumber tinyint NOT NULL, ProductId int NOT NULL REFERENCES Catalog.Products, Quantity int NOT NULL, UnitPrice decimal(10,2) NOT NULL, DiscountPct int NOT NULL, PRIMARY KEY (OrderId, LineNumber));
CREATE TABLE Sales.Payments (PaymentId int PRIMARY KEY, OrderId int NOT NULL REFERENCES Sales.Orders, PaymentMethodId int NOT NULL REFERENCES Sales.PaymentMethods, PaidAt datetime2(0) NOT NULL, WasDeclined bit NOT NULL);
CREATE TABLE Sales.ReturnReasons (ReasonId int PRIMARY KEY, ReasonName nvarchar(40) NOT NULL);
CREATE TABLE Sales.Returns (ReturnId int PRIMARY KEY, OrderId int NOT NULL, LineNumber tinyint NOT NULL, ReasonId int NOT NULL REFERENCES Sales.ReturnReasons, ReturnedAt datetime2(0) NOT NULL, Quantity int NOT NULL, RefundAmount decimal(10,2) NOT NULL, FOREIGN KEY (OrderId, LineNumber) REFERENCES Sales.OrderLines);
CREATE TABLE Sales.GiftCards (GiftCardId int PRIMARY KEY, CustomerId int NULL REFERENCES Crm.Customers, IssuedOn date NOT NULL, Amount decimal(8,2) NOT NULL, Balance decimal(8,2) NOT NULL);

CREATE TABLE Stock.Warehouses (WarehouseId int PRIMARY KEY, WarehouseName nvarchar(60) NOT NULL, CityId int NOT NULL REFERENCES Geo.Cities);
CREATE TABLE Stock.StockLevels (WarehouseId int NOT NULL REFERENCES Stock.Warehouses, ProductId int NOT NULL REFERENCES Catalog.Products, OnHand int NOT NULL, ReorderPoint int NOT NULL, CountedAt datetime2(0) NOT NULL, PRIMARY KEY (WarehouseId, ProductId));
CREATE TABLE Stock.Carriers (CarrierId int PRIMARY KEY, CarrierName nvarchar(40) NOT NULL);
CREATE TABLE Stock.Shipments (ShipmentId int PRIMARY KEY, OrderId int NOT NULL REFERENCES Sales.Orders, WarehouseId int NOT NULL REFERENCES Stock.Warehouses, CarrierId int NOT NULL REFERENCES Stock.Carriers, ShippedAt datetime2(0) NOT NULL, PromisedOn date NOT NULL, DeliveredAt datetime2(0) NULL);
CREATE TABLE Stock.PurchaseOrders (PurchaseOrderId int PRIMARY KEY, SupplierId int NOT NULL REFERENCES Catalog.Suppliers, WarehouseId int NOT NULL REFERENCES Stock.Warehouses, OrderedOn date NOT NULL, ReceivedOn date NULL);
CREATE TABLE Stock.PurchaseOrderLines (PurchaseOrderId int NOT NULL REFERENCES Stock.PurchaseOrders, ProductId int NOT NULL REFERENCES Catalog.Products, Quantity int NOT NULL, UnitCost decimal(10,2) NOT NULL, PRIMARY KEY (PurchaseOrderId, ProductId));

CREATE TABLE Support.TicketCategories (TicketCategoryId int PRIMARY KEY, CategoryName nvarchar(40) NOT NULL);
CREATE TABLE Support.Agents (AgentId int PRIMARY KEY, EmployeeId int NOT NULL REFERENCES Hr.Employees, Team varchar(20) NOT NULL);
CREATE TABLE Support.Tickets (TicketId int PRIMARY KEY, CustomerId int NOT NULL REFERENCES Crm.Customers, OrderId int NULL REFERENCES Sales.Orders, TicketCategoryId int NOT NULL REFERENCES Support.TicketCategories, AgentId int NULL REFERENCES Support.Agents, OpenedAt datetime2(0) NOT NULL, ClosedAt datetime2(0) NULL, Priority tinyint NOT NULL);
CREATE TABLE Support.TicketMessages (TicketId int NOT NULL REFERENCES Support.Tickets, MessageNumber int NOT NULL, SentAt datetime2(0) NOT NULL, FromCustomer bit NOT NULL, PRIMARY KEY (TicketId, MessageNumber));
CREATE TABLE Support.SurveyResponses (TicketId int PRIMARY KEY REFERENCES Support.Tickets, Score tinyint NOT NULL, AnsweredAt datetime2(0) NOT NULL);
GO
INSERT Geo.Regions VALUES (1,N'West'),(2,N'Southwest'),(3,N'Midwest'),(4,N'South'),(5,N'Northeast');
INSERT Geo.States VALUES (1,'CA',N'California',1),(2,'OR',N'Oregon',1),(3,'WA',N'Washington',1),(4,'NV',N'Nevada',1),(5,'AZ',N'Arizona',2),(6,'NM',N'New Mexico',2),(7,'TX',N'Texas',2),(8,'OK',N'Oklahoma',2),(9,'IL',N'Illinois',3),(10,'OH',N'Ohio',3),(11,'MI',N'Michigan',3),(12,'MN',N'Minnesota',3),(13,'FL',N'Florida',4),(14,'GA',N'Georgia',4),(15,'NC',N'North Carolina',4),(16,'TN',N'Tennessee',4),(17,'NY',N'New York',5),(18,'PA',N'Pennsylvania',5),(19,'MA',N'Massachusetts',5),(20,'NJ',N'New Jersey',5);
INSERT Geo.Cities SELECT value, CONCAT(CHOOSE(a%12+1,N'Oak',N'Maple',N'River',N'Lake',N'Cedar',N'Spring',N'Fair',N'Mill',N'Stone',N'Green',N'Bright',N'Clear'), CHOOSE(b%8+1,N'ton',N'field',N'view',N'dale',N'port',N'wood',N'brook',N'ford')), c%20+1, 8000+d%900000 FROM GENERATE_SERIES(1,300) CROSS APPLY dbo.Rnd(1,value);
INSERT Geo.TaxRates SELECT StateId,'2024-01-01',4+StateId%5 FROM Geo.States;
INSERT Hr.Departments VALUES (1,N'Retail',NULL),(2,N'Store Operations',1),(3,N'Customer Care',NULL),(4,N'Supply Chain',NULL),(5,N'Marketing',NULL),(6,N'Finance',NULL);
INSERT Hr.Positions VALUES (1,N'Associate',16,24),(2,N'Shift Lead',22,30),(3,N'Store Manager',34,58),(4,N'Care Agent',19,31),(5,N'Analyst',36,70);
INSERT Sales.Stores SELECT value, CONCAT(N'Store ',1000+value), value%300+1, DATEADD(day,-(a%5000),'2024-10-01'), CASE WHEN b%25=0 THEN DATEADD(day,c%600,'2025-01-01') END, 4000+d%40000, CHOOSE(e%3+1,'Flagship','Standard','Express'), NULL FROM GENERATE_SERIES(1,420) CROSS APPLY dbo.Rnd(2,value);
SELECT * INTO #f FROM (VALUES (0,N'Ana'),(1,N'Ben'),(2,N'Chloe'),(3,N'Dev'),(4,N'Elif'),(5,N'Finn'),(6,N'Gia'),(7,N'Hugo'),(8,N'Ines'),(9,N'Jonas'),(10,N'Kira'),(11,N'Leo'),(12,N'Mina'),(13,N'Noah'),(14,N'Olga'),(15,N'Paul'),(16,N'Rosa'),(17,N'Sami'),(18,N'Tara'),(19,N'Yusuf')) v(i,n);
SELECT * INTO #l FROM (VALUES (0,N'Abbott'),(1,N'Bauer'),(2,N'Costa'),(3,N'Dahl'),(4,N'Evans'),(5,N'Fuentes'),(6,N'Grant'),(7,N'Haas'),(8,N'Ito'),(9,N'Jansen'),(10,N'Khan'),(11,N'Lund'),(12,N'Moreau'),(13,N'Novak'),(14,N'Ortiz'),(15,N'Park'),(16,N'Quinn'),(17,N'Reyes'),(18,N'Silva'),(19,N'Tran')) v(i,n);
INSERT Hr.Employees SELECT value,f.n,l.n,CASE WHEN value>5200 THEN 3 ELSE 2 END,CASE WHEN value>5200 THEN 4 WHEN value<=420 THEN 3 ELSE c%2+1 END,CASE WHEN value<=5200 THEN (value-1)%420+1 END,CASE WHEN value>420 THEN (value-1)%420+1 END,DATEADD(day,-(d%3000),'2026-09-01'),NULL,18+e%30 FROM GENERATE_SERIES(1,5600) CROSS APPLY dbo.Rnd(3,value) JOIN #f f ON f.i=a%20 JOIN #l l ON l.i=b%20;
INSERT Hr.Shifts SELECT value,(value-1)%5200+1,((value-1)%5200)%420+1,DATEADD(hour,8+a%6,DATEADD(day,b%60,'2026-10-01')),DATEADD(hour,16+a%6,DATEADD(day,b%60,'2026-10-01')) FROM GENERATE_SERIES(1,60000) CROSS APPLY dbo.Rnd(4,value);
INSERT Crm.Segments VALUES (1,N'Household'),(2,N'Small Business'),(3,N'Student'),(4,N'Senior');
INSERT Crm.Customers SELECT value,f.n,l.n,CASE WHEN d%9>0 THEN CONCAT(LOWER(f.n),N'.',LOWER(l.n),value,N'@example.com') END,CASE WHEN d%4>0 THEN CONCAT('555-01',RIGHT(CONCAT('0',d%100),2)) END,CASE WHEN e%5>0 THEN DATEADD(day,e%20000,'1950-01-01') END,CHOOSE(a%10+1,1,1,1,1,1,1,2,2,3,4),CASE WHEN b%3>0 THEN b%420+1 END,DATEADD(second,c%86400,DATEADD(day,-(c%1500),'2024-11-30')),CASE WHEN value>1000 AND e%6=0 THEN e%1000+1 END,CASE WHEN d%8=0 THEN 'es' ELSE 'en' END,d%2,1 FROM GENERATE_SERIES(1,250000) CROSS APPLY dbo.Rnd(5,value) JOIN #f f ON f.i=(a/16)%20 JOIN #l l ON l.i=(b/16)%20;
-- One primary address each. One in five also has an older address, often in another region.
INSERT Crm.Addresses SELECT value,value,a%300+1,CONCAT(b%9900+100,N' Main Street'),RIGHT(CONCAT('0000',c%100000),5),1,'2024-11-01' FROM GENERATE_SERIES(1,250000) CROSS APPLY dbo.Rnd(6,value);
INSERT Crm.Addresses SELECT 250000+value,value*5,a%300+1,CONCAT(b%9900+100,N' Old Road'),RIGHT(CONCAT('0000',c%100000),5),0,'2021-01-01' FROM GENERATE_SERIES(1,50000) CROSS APPLY dbo.Rnd(7,value);
INSERT Crm.LoyaltyTiers VALUES (1,N'Bronze',0,0),(2,N'Silver',2000,3),(3,N'Gold',8000,6);
INSERT Crm.LoyaltyAccounts SELECT value,CHOOSE(a%10+1,1,1,1,1,1,1,2,2,2,3),b%9000,'2024-11-15' FROM GENERATE_SERIES(1,250000) CROSS APPLY dbo.Rnd(8,value) WHERE c%10<7;
INSERT Crm.Consents SELECT value,'Email','2024-11-20',CASE WHEN a%12=0 THEN '2025-08-01' END FROM GENERATE_SERIES(1,250000) CROSS APPLY dbo.Rnd(9,value) WHERE b%2=0;
INSERT Catalog.Categories VALUES (1,N'Home',NULL),(2,N'Electronics',NULL),(3,N'Outdoor',NULL),(4,N'Kitchen',1),(5,N'Bedroom',1),(6,N'Audio',2),(7,N'Computers',2),(8,N'Camping',3),(9,N'Garden',3),(10,N'Coffee',4),(11,N'Cookware',4),(12,N'Bedding',5),(13,N'Headphones',6),(14,N'Speakers',6),(15,N'Laptops',7),(16,N'Monitors',7),(17,N'Tents',8),(18,N'Tools',9);
INSERT Catalog.Brands SELECT value,CONCAT(N'Brand ',value),CASE WHEN value<=6 THEN 1 ELSE 0 END FROM GENERATE_SERIES(1,120);
INSERT Catalog.Suppliers SELECT value,CONCAT(N'Supplier ',value),a%300+1,3+b%40 FROM GENERATE_SERIES(1,200) CROSS APPLY dbo.Rnd(10,value);
INSERT Catalog.Products SELECT value,CONCAT('SKU-',100000+value),CONCAT(c.CategoryName,N' item ',value),c.CategoryId,CASE WHEN r.b%15>0 THEN r.b%120+1 END,p.price,ROUND(p.price*(0.45+(r.d%25)/100.0),2),200+r.e%9000,DATEADD(day,-(r.e%2000),'2024-11-01'),CASE WHEN r.d%20=0 THEN DATEADD(day,r.e%300,'2026-01-01') END,CASE WHEN r.c%3=0 THEN 24 END FROM GENERATE_SERIES(1,6000) CROSS APPLY dbo.Rnd(11,value) r JOIN Catalog.Categories c ON c.CategoryId=r.a%9+10 CROSS APPLY (SELECT CAST(CHOOSE(r.c%8+1,12.99,18.50,24.99,39.00,54.99,89.00,149.99,279.00) AS decimal(10,2)) price) p;
INSERT Catalog.ProductSuppliers SELECT ProductId,ProductId%200+1,ROUND(UnitCost*0.97,2) FROM Catalog.Products;
INSERT Catalog.PriceHistory SELECT ProductId,'2024-11-01',ListPrice FROM Catalog.Products UNION ALL SELECT ProductId,'2025-11-01',ROUND(ListPrice*1.04,2) FROM Catalog.Products WHERE ProductId%3=0;
INSERT Marketing.Campaigns SELECT value,CONCAT(N'Campaign ',value),CHOOSE(value%3+1,'Email','Social','Search'),DATEADD(day,value*12,'2024-12-01'),DATEADD(day,value*12+14,'2024-12-01'),5000+a%90000 FROM GENERATE_SERIES(1,55) CROSS APPLY dbo.Rnd(12,value);
INSERT Marketing.Promotions SELECT value,(value-1)%55+1,CONCAT('SAVE',value),CHOOSE(value%4+1,5,10,15,20),DATEADD(day,value*6,'2024-12-01'),DATEADD(day,value*6+10,'2024-12-01') FROM GENERATE_SERIES(1,110);
INSERT Marketing.EmailSends SELECT value,a%55+1,b%250000+1,DATEADD(day,(a%55+1)*12,'2024-12-01'),CASE WHEN c%3=0 THEN DATEADD(hour,d%50,DATEADD(day,(a%55+1)*12,'2024-12-01')) END,NULL FROM GENERATE_SERIES(1,400000) CROSS APPLY dbo.Rnd(13,value);
INSERT Sales.Channels VALUES (1,'Store'),(2,'Web'),(3,'App');
INSERT Sales.PaymentMethods VALUES (1,'Card'),(2,'PayPal'),(3,'Cash'),(4,'Gift card');
INSERT Sales.ReturnReasons VALUES (1,N'Damaged'),(2,N'Wrong item'),(3,N'Changed mind'),(4,N'Arrived late');
GO
-- Some customers order often. One in eight stops ordering at some point in 2026.
INSERT Sales.Orders WITH (TABLOCK)
SELECT o.value, o.cust, CASE WHEN o.e%5<3 THEN o.e%420+1 END, CASE WHEN o.e%5<3 THEN 1 WHEN o.e%5=3 THEN 2 ELSE 3 END,
       DATEADD(second, 28800+(o.c%50400), DATEADD(day, CAST(o.b AS bigint)*(DATEDIFF(day,'2024-12-01',CASE WHEN s.a%8=0 THEN DATEADD(day,s.b%210,'2026-02-01') ELSE '2026-11-30' END)+1)/16777216, CAST('2024-12-01' AS datetime2(0)))),
       CASE WHEN o.d%100<90 THEN 'Completed' WHEN o.d%100<97 THEN 'Cancelled' ELSE 'Pending' END, CASE WHEN o.d%7=0 THEN o.d%110+1 END, CASE WHEN o.e%5<3 THEN 0 ELSE 5.99 END
FROM (SELECT value, CAST(CAST(249999*POWER(r.a/16777216.0,1.5) AS bigint)*7919%250000 AS int)+1 cust, r.b, r.c, r.d, r.e FROM GENERATE_SERIES(1,1500000) CROSS APPLY dbo.Rnd(14,value) r) o
CROSS APPLY dbo.Rnd(15,o.cust) s;
GO
INSERT Sales.OrderLines WITH (TABLOCK)
SELECT o.OrderId, n.value, p.ProductId, CHOOSE(r.b%8+1,1,1,1,1,2,2,3,4), ROUND(p.ListPrice*(0.85+(r.c%16)/100.0),2), CHOOSE(r.d%8+1,0,0,0,0,5,10,15,20)
FROM Sales.Orders o CROSS JOIN GENERATE_SERIES(1,5) n CROSS APPLY dbo.Rnd(100+n.value,o.OrderId) r JOIN Catalog.Products p ON p.ProductId=r.a%6000+1
WHERE n.value <= CHOOSE(o.OrderId%6+1,1,2,2,3,4,5);
GO
INSERT Sales.Returns SELECT ROW_NUMBER() OVER (ORDER BY l.OrderId,l.LineNumber),l.OrderId,l.LineNumber,r.b%4+1,DATEADD(day,2+r.c%25,o.PlacedAt),q.q,ROUND(q.q*l.UnitPrice*(100-l.DiscountPct)/100.0,2)
FROM Sales.OrderLines l JOIN Sales.Orders o ON o.OrderId=l.OrderId CROSS APPLY dbo.Rnd(200+l.LineNumber,l.OrderId) r CROSS APPLY (SELECT 1+r.d%l.Quantity q) q WHERE o.Status='Completed' AND r.a%100<6 AND o.PlacedAt<'2026-11-01';
INSERT Sales.Payments SELECT OrderId,OrderId,r.a%4+1,DATEADD(minute,r.b%30,PlacedAt),CASE WHEN r.c%50=0 THEN 1 ELSE 0 END FROM Sales.Orders CROSS APPLY dbo.Rnd(16,OrderId) r WHERE Status<>'Cancelled';
INSERT Sales.GiftCards SELECT value,a%250000+1,DATEADD(day,b%700,'2024-12-01'),CHOOSE(c%3+1,25,50,100),0 FROM GENERATE_SERIES(1,20000) CROSS APPLY dbo.Rnd(17,value);
INSERT Stock.Warehouses SELECT value,CONCAT(N'Warehouse ',value),value*24 FROM GENERATE_SERIES(1,12);
INSERT Stock.StockLevels SELECT w.WarehouseId,p.ProductId,r.a%400,20+r.b%60,'2026-11-30' FROM Stock.Warehouses w CROSS JOIN Catalog.Products p CROSS APPLY dbo.Rnd(300+w.WarehouseId,p.ProductId) r;
INSERT Stock.Carriers VALUES (1,N'NorthStar Freight'),(2,N'BlueLine Express'),(3,N'Parcel One');
INSERT Stock.Shipments SELECT ROW_NUMBER() OVER (ORDER BY OrderId),OrderId,r.a%12+1,r.b%3+1,DATEADD(hour,6+r.c%60,PlacedAt),CAST(DATEADD(day,7,PlacedAt) AS date),CASE WHEN r.e%60>0 THEN DATEADD(hour,60+r.c%60+r.d%90,PlacedAt) END FROM Sales.Orders CROSS APPLY dbo.Rnd(18,OrderId) r WHERE StoreId IS NULL AND Status='Completed';
INSERT Stock.PurchaseOrders SELECT value,a%200+1,b%12+1,DATEADD(day,c%700,'2024-12-01'),DATEADD(day,c%700+5+d%30,'2024-12-01') FROM GENERATE_SERIES(1,8000) CROSS APPLY dbo.Rnd(19,value);
INSERT Stock.PurchaseOrderLines SELECT o.PurchaseOrderId,p.ProductId,20+r.b%300,p.UnitCost FROM Stock.PurchaseOrders o CROSS JOIN GENERATE_SERIES(0,3) n CROSS APPLY dbo.Rnd(400,o.PurchaseOrderId) r JOIN Catalog.Products p ON p.ProductId=(r.a+n.value*1499)%6000+1;
INSERT Catalog.Reviews SELECT value,a%6000+1,b%250000+1,CHOOSE(c%8+1,1,2,3,4,4,5,5,5),DATEADD(second,d%62000000,'2024-12-01') FROM GENERATE_SERIES(1,120000) CROSS APPLY dbo.Rnd(20,value);
INSERT Support.TicketCategories VALUES (1,N'Late delivery'),(2,N'Damaged item'),(3,N'Billing'),(4,N'Product question'),(5,N'Account');
INSERT Support.Agents SELECT value,5200+value,CHOOSE(value%3+1,'Phone','Chat','Email') FROM GENERATE_SERIES(1,400);
INSERT Support.Tickets SELECT ROW_NUMBER() OVER (ORDER BY OrderId),CustomerId,OrderId,r.b%5+1,r.c%400+1,DATEADD(day,1+r.d%9,PlacedAt),CASE WHEN r.e%10<7 THEN DATEADD(hour,30+r.e%200,DATEADD(day,1+r.d%9,PlacedAt)) END,r.c%3+1 FROM Sales.Orders CROSS APPLY dbo.Rnd(21,OrderId) r WHERE r.a%12=0 AND PlacedAt<'2026-11-15';
INSERT Support.TicketMessages SELECT TicketId,n.value,DATEADD(hour,n.value*5,OpenedAt),n.value%2 FROM Support.Tickets CROSS JOIN GENERATE_SERIES(1,3) n;
INSERT Support.SurveyResponses SELECT TicketId,1+TicketId%5,DATEADD(day,1,ClosedAt) FROM Support.Tickets WHERE ClosedAt IS NOT NULL AND TicketId%4=0;
GO
DROP TABLE #f, #l;
DROP FUNCTION dbo.Rnd;
CREATE INDEX IX_Orders_Customer ON Sales.Orders (CustomerId, PlacedAt) INCLUDE (Status);
CREATE INDEX IX_Orders_PlacedAt ON Sales.Orders (PlacedAt) INCLUDE (CustomerId, Status);
CREATE INDEX IX_Tickets_Customer ON Support.Tickets (CustomerId) INCLUDE (ClosedAt);
CREATE INDEX IX_Addresses_Customer ON Crm.Addresses (CustomerId) INCLUDE (CityId, IsPrimary);
CREATE INDEX IX_Returns_Order ON Sales.Returns (OrderId) INCLUDE (RefundAmount);
GO
