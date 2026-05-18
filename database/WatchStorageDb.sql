-- ============================================================================
-- WatchStorageDb - Production Database Script
-- Watch Storage Inventory Management System
-- Target: SQL Server | .NET 9 + EF Core + WinForms
-- ============================================================================
-- Usage: Run this script in SSMS or sqlcmd against the target SQL Server.
-- Safe to re-run: uses DROP IF EXISTS for all objects.
-- ============================================================================

-- ============================================================================
-- 1. CREATE DATABASE
-- ============================================================================
IF DB_ID('WatchStorageDb') IS NULL
BEGIN
    CREATE DATABASE [WatchStorageDb];
    PRINT 'Database [WatchStorageDb] created.';
END
ELSE
    PRINT 'Database [WatchStorageDb] already exists.';
GO

USE [WatchStorageDb];
GO

-- ============================================================================
-- 2. DROP EXISTING OBJECTS (rerunnable safety)
-- ============================================================================
DECLARE @sql NVARCHAR(MAX) = N'';

-- Drop triggers
SELECT @sql = @sql + N'DROP TRIGGER IF EXISTS [' + SCHEMA_NAME(schema_id) + '].[' + name + '];' + CHAR(13)
FROM sys.objects WHERE type = 'TR' AND SCHEMA_NAME(schema_id) = 'dbo';
EXEC sp_executesql @sql;

SET @sql = N'';
-- Drop foreign keys
SELECT @sql = @sql + N'ALTER TABLE [' + SCHEMA_NAME(fk.schema_id) + '].[' + OBJECT_NAME(fk.parent_object_id) + '] DROP CONSTRAINT [' + fk.name + '];' + CHAR(13)
FROM sys.foreign_keys fk WHERE SCHEMA_NAME(fk.schema_id) = 'dbo';
EXEC sp_executesql @sql;

SET @sql = N'';
-- Drop tables (order matters: children first)
SELECT @sql = @sql + N'DROP TABLE IF EXISTS [' + SCHEMA_NAME(schema_id) + '].[' + name + '];' + CHAR(13)
FROM sys.objects
WHERE type = 'U' AND SCHEMA_NAME(schema_id) = 'dbo'
ORDER BY CASE name
    WHEN 'StockTransactions' THEN 1
    WHEN 'OrderItems'        THEN 2
    WHEN 'Orders'            THEN 3
    WHEN 'Products'          THEN 4
    WHEN 'Suppliers'         THEN 5
    WHEN 'Categories'        THEN 6
    WHEN 'Customers'         THEN 7
END;
EXEC sp_executesql @sql;

PRINT 'Existing objects dropped.';
GO

-- ============================================================================
-- 3. CREATE TABLES
-- ============================================================================

-- 3a. Categories
CREATE TABLE [dbo].[Categories]
(
    [CategoryId]   INT            IDENTITY(1,1) NOT NULL,
    [CategoryCode] NVARCHAR(50)   NOT NULL,
    [CategoryName] NVARCHAR(200)  NOT NULL,
    [Description]  NVARCHAR(500)  NULL,
    [IsActive]     BIT            NOT NULL CONSTRAINT [DF_Categories_IsActive] DEFAULT 1,
    [CreatedAt]    DATETIME2(7)   NOT NULL CONSTRAINT [DF_Categories_CreatedAt] DEFAULT SYSUTCDATETIME(),
    [UpdatedAt]    DATETIME2(7)   NULL,

    CONSTRAINT [PK_Categories] PRIMARY KEY CLUSTERED ([CategoryId])
);
GO

-- 3b. Suppliers
CREATE TABLE [dbo].[Suppliers]
(
    [SupplierId]   INT            IDENTITY(1,1) NOT NULL,
    [SupplierCode] NVARCHAR(50)   NOT NULL,
    [SupplierName] NVARCHAR(200)  NOT NULL,
    [Phone]        NVARCHAR(20)   NULL,
    [Email]        NVARCHAR(200)  NULL,
    [AddressLine]  NVARCHAR(500)  NULL,
    [IsActive]     BIT            NOT NULL CONSTRAINT [DF_Suppliers_IsActive] DEFAULT 1,
    [CreatedAt]    DATETIME2(7)   NOT NULL CONSTRAINT [DF_Suppliers_CreatedAt] DEFAULT SYSUTCDATETIME(),
    [UpdatedAt]    DATETIME2(7)   NULL,

    CONSTRAINT [PK_Suppliers] PRIMARY KEY CLUSTERED ([SupplierId])
);
GO

-- 3c. Products
CREATE TABLE [dbo].[Products]
(
    [ProductId]        INT            IDENTITY(1,1) NOT NULL,
    [ProductCode]      NVARCHAR(50)   NOT NULL,
    [ProductName]      NVARCHAR(200)  NOT NULL,
    [CategoryId]       INT            NOT NULL,
    [SupplierId]       INT            NOT NULL,
    [Unit]             NVARCHAR(20)   NOT NULL CONSTRAINT [DF_Products_Unit] DEFAULT N'Piece',
    [UnitPrice]        DECIMAL(18,2)  NOT NULL,
    [StockQuantity]    INT            NOT NULL CONSTRAINT [DF_Products_StockQuantity] DEFAULT 0,
    [MinimumStockLevel] INT           NOT NULL CONSTRAINT [DF_Products_MinimumStockLevel] DEFAULT 10,
    [IsActive]         BIT            NOT NULL CONSTRAINT [DF_Products_IsActive] DEFAULT 1,
    [CreatedAt]        DATETIME2(7)   NOT NULL CONSTRAINT [DF_Products_CreatedAt] DEFAULT SYSUTCDATETIME(),
    [UpdatedAt]        DATETIME2(7)   NULL,

    CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED ([ProductId]),
    CONSTRAINT [FK_Products_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Categories]([CategoryId]),
    CONSTRAINT [FK_Products_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [dbo].[Suppliers]([SupplierId])
);
GO

-- 3d. Customers
CREATE TABLE [dbo].[Customers]
(
    [CustomerId]   INT            IDENTITY(1,1) NOT NULL,
    [CustomerCode] NVARCHAR(50)   NOT NULL,
    [FullName]     NVARCHAR(200)  NOT NULL,
    [Phone]        NVARCHAR(20)   NULL,
    [Email]        NVARCHAR(200)  NULL,
    [AddressLine]  NVARCHAR(500)  NULL,
    [IsActive]     BIT            NOT NULL CONSTRAINT [DF_Customers_IsActive] DEFAULT 1,
    [CreatedAt]    DATETIME2(7)   NOT NULL CONSTRAINT [DF_Customers_CreatedAt] DEFAULT SYSUTCDATETIME(),
    [UpdatedAt]    DATETIME2(7)   NULL,

    CONSTRAINT [PK_Customers] PRIMARY KEY CLUSTERED ([CustomerId])
);
GO

-- 3e. Orders
CREATE TABLE [dbo].[Orders]
(
    [OrderId]      INT            IDENTITY(1,1) NOT NULL,
    [OrderCode]    NVARCHAR(50)   NOT NULL,
    [CustomerId]   INT            NOT NULL,
    [OrderDate]    DATETIME2(7)   NOT NULL CONSTRAINT [DF_Orders_OrderDate] DEFAULT SYSUTCDATETIME(),
    [OrderStatus]  NVARCHAR(20)   NOT NULL CONSTRAINT [DF_Orders_OrderStatus] DEFAULT N'Pending',
    [Note]         NVARCHAR(500)  NULL,
    [TotalAmount]  DECIMAL(18,2)  NOT NULL CONSTRAINT [DF_Orders_TotalAmount] DEFAULT 0,
    [CreatedAt]    DATETIME2(7)   NOT NULL CONSTRAINT [DF_Orders_CreatedAt] DEFAULT SYSUTCDATETIME(),
    [UpdatedAt]    DATETIME2(7)   NULL,

    CONSTRAINT [PK_Orders] PRIMARY KEY CLUSTERED ([OrderId]),
    CONSTRAINT [FK_Orders_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers]([CustomerId])
);
GO

-- 3f. OrderItems
CREATE TABLE [dbo].[OrderItems]
(
    [OrderItemId] INT            IDENTITY(1,1) NOT NULL,
    [OrderId]     INT            NOT NULL,
    [ProductId]   INT            NOT NULL,
    [Quantity]    INT            NOT NULL,
    [UnitPrice]   DECIMAL(18,2)  NOT NULL,
    [LineTotal]   AS (Quantity * UnitPrice) PERSISTED,

    CONSTRAINT [PK_OrderItems] PRIMARY KEY CLUSTERED ([OrderItemId]),
    CONSTRAINT [FK_OrderItems_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders]([OrderId]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderItems_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId])
);
GO

-- 3g. StockTransactions
CREATE TABLE [dbo].[StockTransactions]
(
    [TransactionId]   INT            IDENTITY(1,1) NOT NULL,
    [ProductId]       INT            NOT NULL,
    [TransactionType] NVARCHAR(20)   NOT NULL,
    [QuantityChanged] INT            NOT NULL,
    [PreviousStock]   INT            NOT NULL,
    [NewStock]        INT            NOT NULL,
    [ReferenceCode]   NVARCHAR(50)   NULL,
    [Note]            NVARCHAR(500)  NULL,
    [CreatedAt]       DATETIME2(7)   NOT NULL CONSTRAINT [DF_StockTransactions_CreatedAt] DEFAULT SYSUTCDATETIME(),

    CONSTRAINT [PK_StockTransactions] PRIMARY KEY CLUSTERED ([TransactionId]),
    CONSTRAINT [FK_StockTransactions_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId])
);
GO

PRINT 'All tables created.';
GO

-- ============================================================================
-- 4. CONSTRAINTS
-- ============================================================================

-- 4a. Unique constraints
ALTER TABLE [dbo].[Categories] ADD CONSTRAINT [UQ_Categories_CategoryCode] UNIQUE ([CategoryCode]);
ALTER TABLE [dbo].[Suppliers]  ADD CONSTRAINT [UQ_Suppliers_SupplierCode]  UNIQUE ([SupplierCode]);
ALTER TABLE [dbo].[Products]   ADD CONSTRAINT [UQ_Products_ProductCode]    UNIQUE ([ProductCode]);
ALTER TABLE [dbo].[Customers]  ADD CONSTRAINT [UQ_Customers_CustomerCode]  UNIQUE ([CustomerCode]);
ALTER TABLE [dbo].[Orders]     ADD CONSTRAINT [UQ_Orders_OrderCode]        UNIQUE ([OrderCode]);
GO

-- 4b. CHECK constraints
ALTER TABLE [dbo].[Products] ADD CONSTRAINT [CK_Products_UnitPrice_Positive]       CHECK ([UnitPrice] >= 0);
ALTER TABLE [dbo].[Products] ADD CONSTRAINT [CK_Products_StockQuantity_NonNegative] CHECK ([StockQuantity] >= 0);
ALTER TABLE [dbo].[Products] ADD CONSTRAINT [CK_Products_MinimumStockLevel_Positive] CHECK ([MinimumStockLevel] >= 0);
GO

ALTER TABLE [dbo].[Orders] ADD CONSTRAINT [CK_Orders_OrderStatus_Valid] CHECK (
    [OrderStatus] IN (N'Pending', N'Completed', N'Cancelled')
);
ALTER TABLE [dbo].[Orders] ADD CONSTRAINT [CK_Orders_TotalAmount_NonNegative] CHECK ([TotalAmount] >= 0);
GO

ALTER TABLE [dbo].[OrderItems] ADD CONSTRAINT [CK_OrderItems_Quantity_Positive] CHECK ([Quantity] > 0);
ALTER TABLE [dbo].[OrderItems] ADD CONSTRAINT [CK_OrderItems_UnitPrice_Positive] CHECK ([UnitPrice] >= 0);
GO

ALTER TABLE [dbo].[StockTransactions] ADD CONSTRAINT [CK_StockTransactions_TransactionType_Valid] CHECK (
    [TransactionType] IN (N'Import', N'Order', N'Cancel', N'Adjustment')
);
ALTER TABLE [dbo].[StockTransactions] ADD CONSTRAINT [CK_StockTransactions_QuantityChanged_NotZero] CHECK ([QuantityChanged] <> 0);
GO

PRINT 'All constraints created.';
GO

-- ============================================================================
-- 5. INDEXES
-- ============================================================================
-- Lookup / search indexes for frequent query patterns

-- Categories
CREATE NONCLUSTERED INDEX [IX_Categories_IsActive] ON [dbo].[Categories] ([IsActive]) INCLUDE ([CategoryCode], [CategoryName]);

-- Suppliers
CREATE NONCLUSTERED INDEX [IX_Suppliers_IsActive] ON [dbo].[Suppliers] ([IsActive]) INCLUDE ([SupplierCode], [SupplierName]);

-- Products
CREATE NONCLUSTERED INDEX [IX_Products_ProductCode]       ON [dbo].[Products] ([ProductCode]);
CREATE NONCLUSTERED INDEX [IX_Products_CategoryId]        ON [dbo].[Products] ([CategoryId]) INCLUDE ([ProductCode], [ProductName], [StockQuantity], [UnitPrice]);
CREATE NONCLUSTERED INDEX [IX_Products_SupplierId]        ON [dbo].[Products] ([SupplierId]) INCLUDE ([ProductCode], [ProductName], [StockQuantity], [UnitPrice]);
CREATE NONCLUSTERED INDEX [IX_Products_StockQuantity]     ON [dbo].[Products] ([StockQuantity]) WHERE ([IsActive] = 1);
CREATE NONCLUSTERED INDEX [IX_Products_IsActive]          ON [dbo].[Products] ([IsActive]) INCLUDE ([ProductCode], [ProductName]);

-- Customers
CREATE NONCLUSTERED INDEX [IX_Customers_IsActive] ON [dbo].[Customers] ([IsActive]) INCLUDE ([CustomerCode], [FullName], [Phone]);

-- Orders
CREATE NONCLUSTERED INDEX [IX_Orders_OrderCode]   ON [dbo].[Orders] ([OrderCode]);
CREATE NONCLUSTERED INDEX [IX_Orders_CustomerId]  ON [dbo].[Orders] ([CustomerId]) INCLUDE ([OrderCode], [OrderDate], [OrderStatus], [TotalAmount]);
CREATE NONCLUSTERED INDEX [IX_Orders_OrderDate]   ON [dbo].[Orders] ([OrderDate] DESC);
CREATE NONCLUSTERED INDEX [IX_Orders_OrderStatus] ON [dbo].[Orders] ([OrderStatus]) INCLUDE ([OrderCode], [OrderDate], [TotalAmount]);

-- OrderItems
CREATE NONCLUSTERED INDEX [IX_OrderItems_OrderId]   ON [dbo].[OrderItems] ([OrderId]) INCLUDE ([ProductId], [Quantity], [UnitPrice], [LineTotal]);
CREATE NONCLUSTERED INDEX [IX_OrderItems_ProductId] ON [dbo].[OrderItems] ([ProductId]) INCLUDE ([OrderId], [Quantity]);

-- StockTransactions
CREATE NONCLUSTERED INDEX [IX_StockTransactions_ProductId]      ON [dbo].[StockTransactions] ([ProductId], [CreatedAt] DESC);
CREATE NONCLUSTERED INDEX [IX_StockTransactions_TransactionType] ON [dbo].[StockTransactions] ([TransactionType]) INCLUDE ([ProductId], [QuantityChanged], [CreatedAt]);
CREATE NONCLUSTERED INDEX [IX_StockTransactions_CreatedAt]      ON [dbo].[StockTransactions] ([CreatedAt] DESC);

PRINT 'All indexes created.';
GO

-- ============================================================================
-- 6. TRIGGERS
-- ============================================================================

-- 6a. Auto-recalculate Orders.TotalAmount when OrderItems change
-- Fires on INSERT, UPDATE, DELETE of OrderItems.
-- Updates the TotalAmount on the parent Order by summing LineTotal.
CREATE OR ALTER TRIGGER [dbo].[TR_OrderItems_RecalcOrderTotal]
ON [dbo].[OrderItems]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted)
        RETURN;

    DECLARE @OrderIds TABLE ([OrderId] INT NOT NULL PRIMARY KEY);

    INSERT INTO @OrderIds ([OrderId])
    SELECT [OrderId] FROM inserted
    UNION
    SELECT [OrderId] FROM deleted;

    UPDATE [o]
    SET
        [TotalAmount] = ISNULL((
            SELECT SUM(oi.[LineTotal])
            FROM [dbo].[OrderItems] oi
            WHERE oi.[OrderId] = o.[OrderId]
        ), 0),
        [UpdatedAt] = SYSUTCDATETIME()
    FROM [dbo].[Orders] o
    INNER JOIN @OrderIds oids ON o.[OrderId] = oids.[OrderId];
END;
GO

-- 6b. Prevent negative stock and auto-log StockTransactions when StockQuantity changes
-- Fires on UPDATE of Products.StockQuantity (direct updates from admin/adjustment)
-- and on INSERT/DELETE of OrderItems (order placement / order deletion).
-- Negative stock check: INSTEAD OF UPDATE on Products won't work cleanly with EF;
-- use AFTER UPDATE with ROLLBACK for safety.
CREATE OR ALTER TRIGGER [dbo].[TR_Products_StockChange]
ON [dbo].[Products]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- === NEGATIVE STOCK CHECK ===
    IF EXISTS (
        SELECT 1 FROM inserted i WHERE i.[StockQuantity] < 0
    )
    BEGIN
        DECLARE @NegativeProductCode NVARCHAR(50);
        SELECT TOP 1 @NegativeProductCode = i.[ProductCode]
        FROM inserted i
        WHERE i.[StockQuantity] < 0;

        ROLLBACK TRANSACTION;
        DECLARE @NegMsg NVARCHAR(2048) = N'Stock quantity cannot be negative. Product: ' + @NegativeProductCode;
        THROW 50001, @NegMsg, 1;
        RETURN;
    END;

    -- === AUTO-LOG STOCK TRANSACTIONS ===
    -- Only log when StockQuantity actually changed
    INSERT INTO [dbo].[StockTransactions] (
        [ProductId],
        [TransactionType],
        [QuantityChanged],
        [PreviousStock],
        [NewStock],
        [ReferenceCode],
        [Note]
    )
    SELECT
        i.[ProductId],
        N'Adjustment',
        i.[StockQuantity] - d.[StockQuantity],
        d.[StockQuantity],
        i.[StockQuantity],
        NULL,
        N'Auto-logged from Products update'
    FROM inserted i
    INNER JOIN deleted d ON i.[ProductId] = d.[ProductId]
    WHERE i.[StockQuantity] <> d.[StockQuantity];
END;
GO

-- 6c. Auto-log StockTransactions and deduct/restore stock when OrderItems change
CREATE OR ALTER TRIGGER [dbo].[TR_OrderItems_StockManagement]
ON [dbo].[OrderItems]
AFTER INSERT, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- === INSERT: Deduct stock ===
    IF EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted)
    BEGIN
        DECLARE @AffectedProducts TABLE (
            [ProductId]    INT           NOT NULL,
            [Quantity]     INT           NOT NULL,
            [OrderCode]    NVARCHAR(50)  NULL
        );

        INSERT INTO @AffectedProducts ([ProductId], [Quantity], [OrderCode])
        SELECT
            i.[ProductId],
            i.[Quantity],
            o.[OrderCode]
        FROM inserted i
        INNER JOIN [dbo].[Orders] o ON i.[OrderId] = o.[OrderId];

        -- Check stock BEFORE deducting
        IF EXISTS (
            SELECT 1
            FROM @AffectedProducts ap
            INNER JOIN [dbo].[Products] p ON ap.[ProductId] = p.[ProductId]
            WHERE p.[StockQuantity] < ap.[Quantity]
        )
        BEGIN
            DECLARE @ShortProduct NVARCHAR(50), @ShortQty INT, @AvailQty INT;
            SELECT TOP 1
                @ShortProduct = p.[ProductCode],
                @ShortQty = ap.[Quantity],
                @AvailQty = p.[StockQuantity]
            FROM @AffectedProducts ap
            INNER JOIN [dbo].[Products] p ON ap.[ProductId] = p.[ProductId]
            WHERE p.[StockQuantity] < ap.[Quantity];

            ROLLBACK TRANSACTION;
            DECLARE @StockMsg NVARCHAR(2048) =
                N'Insufficient stock for product [' + @ShortProduct +
                N']: requested ' + CAST(@ShortQty AS NVARCHAR(10)) +
                N', available ' + CAST(@AvailQty AS NVARCHAR(10));
            THROW 50002, @StockMsg, 1;
            RETURN;
        END;

        -- Deduct stock
        UPDATE [p]
        SET
            [p].[StockQuantity] = [p].[StockQuantity] - ap.[Quantity],
            [p].[UpdatedAt] = SYSUTCDATETIME()
        FROM [dbo].[Products] p
        INNER JOIN @AffectedProducts ap ON p.[ProductId] = ap.[ProductId];

        -- Log stock transactions
        INSERT INTO [dbo].[StockTransactions] (
            [ProductId],
            [TransactionType],
            [QuantityChanged],
            [PreviousStock],
            [NewStock],
            [ReferenceCode],
            [Note]
        )
        SELECT
            ap.[ProductId],
            N'Order',
            -ap.[Quantity],
            p.[StockQuantity] + ap.[Quantity],
            p.[StockQuantity],
            ap.[OrderCode],
            N'Stock deducted for order ' + ap.[OrderCode]
        FROM @AffectedProducts ap
        INNER JOIN [dbo].[Products] p ON ap.[ProductId] = p.[ProductId];
    END;

    -- === DELETE: Restore stock ===
    IF EXISTS (SELECT 1 FROM deleted) AND NOT EXISTS (SELECT 1 FROM inserted)
    BEGIN
        DECLARE @DeletedProducts TABLE (
            [ProductId]    INT           NOT NULL,
            [Quantity]     INT           NOT NULL,
            [OrderCode]    NVARCHAR(50)  NULL
        );

        INSERT INTO @DeletedProducts ([ProductId], [Quantity], [OrderCode])
        SELECT
            d.[ProductId],
            d.[Quantity],
            o.[OrderCode]
        FROM deleted d
        INNER JOIN [dbo].[Orders] o ON d.[OrderId] = o.[OrderId];

        -- Restore stock
        UPDATE [p]
        SET
            [p].[StockQuantity] = [p].[StockQuantity] + dp.[Quantity],
            [p].[UpdatedAt] = SYSUTCDATETIME()
        FROM [dbo].[Products] p
        INNER JOIN @DeletedProducts dp ON p.[ProductId] = dp.[ProductId];

        -- Log stock transactions
        INSERT INTO [dbo].[StockTransactions] (
            [ProductId],
            [TransactionType],
            [QuantityChanged],
            [PreviousStock],
            [NewStock],
            [ReferenceCode],
            [Note]
        )
        SELECT
            dp.[ProductId],
            N'Cancel',
            dp.[Quantity],
            p.[StockQuantity] - dp.[Quantity],
            p.[StockQuantity],
            dp.[OrderCode],
            N'Stock restored from removed order ' + dp.[OrderCode]
        FROM @DeletedProducts dp
        INNER JOIN [dbo].[Products] p ON dp.[ProductId] = p.[ProductId];
    END;
END;
GO

PRINT 'All triggers created.';
GO

-- ============================================================================
-- 7. SEED DATA
-- ============================================================================

-- 7a. Categories
SET IDENTITY_INSERT [dbo].[Categories] ON;
MERGE INTO [dbo].[Categories] AS [target]
USING (VALUES
    (1, N'CAT-LUX',     N'Luxury',     N'High-end luxury watches from premium brands'),
    (2, N'CAT-SPORT',   N'Sports',     N'Durable sports and diver watches'),
    (3, N'CAT-CASUAL',  N'Casual',     N'Everyday casual and fashion watches'),
    (4, N'CAT-SMART',   N'Smart',      N'Smartwatches with digital features'),
    (5, N'CAT-CLASSIC', N'Classic',    N'Timeless classic dress watches')
) AS [source] ([CategoryId], [CategoryCode], [CategoryName], [Description])
ON [target].[CategoryCode] = [source].[CategoryCode]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([CategoryId], [CategoryCode], [CategoryName], [Description], [IsActive], [CreatedAt])
    VALUES ([source].[CategoryId], [source].[CategoryCode], [source].[CategoryName], [source].[Description], 1, SYSUTCDATETIME());
SET IDENTITY_INSERT [dbo].[Categories] OFF;
GO

-- 7b. Suppliers
SET IDENTITY_INSERT [dbo].[Suppliers] ON;
MERGE INTO [dbo].[Suppliers] AS [target]
USING (VALUES
    (1, N'SUP-SWISS',   N'SwissTime Imports',     N'+41-22-555-0101', N'orders@swisstime.ch',       N'1 Rue du Rhône, Geneva, Switzerland'),
    (2, N'SUP-JAPAN',   N'Japan Precision Co.',   N'+81-3-5555-0202', N'sales@japanprecision.jp',   N'2-1-1 Nishi-Shinjuku, Tokyo, Japan'),
    (3, N'SUP-GERMAN',  N'German Craft GmbH',     N'+49-89-5555-0303', N'info@germancraft.de',       N'Marienplatz 15, Munich, Germany'),
    (4, N'SUP-USA',     N'America Watch Supply',  N'+1-212-555-0404', N'contact@awatch.com',        N'350 Fifth Ave, New York, NY 10118, USA'),
    (5, N'SUP-CHINA',   N'Shenzhen Electronics',  N'+86-755-5555-0505', N'export@szelc.com',         N'1 Huaqiang North Rd, Shenzhen, China')
) AS [source] ([SupplierId], [SupplierCode], [SupplierName], [Phone], [Email], [AddressLine])
ON [target].[SupplierCode] = [source].[SupplierCode]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([SupplierId], [SupplierCode], [SupplierName], [Phone], [Email], [AddressLine], [IsActive], [CreatedAt])
    VALUES ([source].[SupplierId], [source].[SupplierCode], [source].[SupplierName], [source].[Phone], [source].[Email], [source].[AddressLine], 1, SYSUTCDATETIME());
SET IDENTITY_INSERT [dbo].[Suppliers] OFF;
GO

-- 7c. Products
SET IDENTITY_INSERT [dbo].[Products] ON;
MERGE INTO [dbo].[Products] AS [target]
USING (VALUES
    (1, N'PRO-LUX-001', N'SwissMaster Gold Edition',   1, 1, N'Piece', 12500.00, 25,  5),
    (2, N'PRO-LUX-002', N'Sapphire Chronograph',        1, 1, N'Piece',  8500.00, 15,  5),
    (3, N'PRO-SPT-001', N'Deep Diver 3000M',            2, 2, N'Piece',   450.00, 80, 10),
    (4, N'PRO-SPT-002', N'Rally Pro Carbon',            2, 2, N'Piece',   320.00, 60, 10),
    (5, N'PRO-CAS-001', N'Slimline Daily',              3, 3, N'Piece',   120.00,200, 20),
    (6, N'PRO-CAS-002', N'Fashion Quartz Blue',         3, 4, N'Piece',    85.00,150, 20),
    (7, N'PRO-SMT-001', N'Digital Pro X1',              4, 5, N'Piece',   250.00,100, 15),
    (8, N'PRO-SMT-002', N'Fitness Tracker Air',         4, 5, N'Piece',   180.00,200, 20),
    (9, N'PRO-CLS-001', N'Vintage Mechanical',          5, 3, N'Piece',  2200.00, 30,  5),
    (10, N'PRO-CLS-002', N'Dress Watch Silver Dial',    5, 1, N'Piece',  1800.00, 20,  5)
) AS [source] ([ProductId], [ProductCode], [ProductName], [CategoryId], [SupplierId], [Unit], [UnitPrice], [StockQuantity], [MinimumStockLevel])
ON [target].[ProductCode] = [source].[ProductCode]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([ProductId], [ProductCode], [ProductName], [CategoryId], [SupplierId], [Unit], [UnitPrice], [StockQuantity], [MinimumStockLevel], [IsActive], [CreatedAt])
    VALUES ([source].[ProductId], [source].[ProductCode], [source].[ProductName], [source].[CategoryId], [source].[SupplierId], [source].[Unit], [source].[UnitPrice], [source].[StockQuantity], [source].[MinimumStockLevel], 1, SYSUTCDATETIME());
SET IDENTITY_INSERT [dbo].[Products] OFF;
GO

-- 7d. Customers
SET IDENTITY_INSERT [dbo].[Customers] ON;
MERGE INTO [dbo].[Customers] AS [target]
USING (VALUES
    (1, N'CUS-001', N'Alice Johnson',    N'+1-555-0101', N'alice.johnson@email.com',    N'123 Maple St, Springfield, IL 62701'),
    (2, N'CUS-002', N'Bob Williams',     N'+1-555-0102', N'bob.williams@email.com',     N'456 Oak Ave, Portland, OR 97201'),
    (3, N'CUS-003', N'Carol Martinez',   N'+1-555-0103', N'carol.m@email.com',          N'789 Pine Dr, Austin, TX 73301'),
    (4, N'CUS-004', N'David Brown',      N'+1-555-0104', N'david.brown@email.com',      N'321 Elm St, Denver, CO 80201'),
    (5, N'CUS-005', N'Eva Chen',         N'+1-555-0105', N'eva.chen@email.com',         N'654 Cedar Ln, Seattle, WA 98101')
) AS [source] ([CustomerId], [CustomerCode], [FullName], [Phone], [Email], [AddressLine])
ON [target].[CustomerCode] = [source].[CustomerCode]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([CustomerId], [CustomerCode], [FullName], [Phone], [Email], [AddressLine], [IsActive], [CreatedAt])
    VALUES ([source].[CustomerId], [source].[CustomerCode], [source].[FullName], [source].[Phone], [source].[Email], [source].[AddressLine], 1, SYSUTCDATETIME());
SET IDENTITY_INSERT [dbo].[Customers] OFF;
GO

PRINT 'Seed data inserted.';
GO

-- ============================================================================
-- 8. VERIFICATION QUERIES
-- ============================================================================
PRINT '=== VERIFICATION ===';
SELECT 'Categories' AS [Table], COUNT(*) AS [Rows] FROM [dbo].[Categories]
UNION ALL
SELECT 'Suppliers', COUNT(*) FROM [dbo].[Suppliers]
UNION ALL
SELECT 'Products', COUNT(*) FROM [dbo].[Products]
UNION ALL
SELECT 'Customers', COUNT(*) FROM [dbo].[Customers]
UNION ALL
SELECT 'Orders', COUNT(*) FROM [dbo].[Orders]
UNION ALL
SELECT 'OrderItems', COUNT(*) FROM [dbo].[OrderItems]
UNION ALL
SELECT 'StockTransactions', COUNT(*) FROM [dbo].[StockTransactions]
ORDER BY [Table];

PRINT '=== CONSTRAINT CHECK ===';
SELECT
    tc.TABLE_NAME,
    tc.CONSTRAINT_TYPE,
    tc.CONSTRAINT_NAME
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
WHERE tc.TABLE_SCHEMA = 'dbo'
ORDER BY tc.TABLE_NAME, tc.CONSTRAINT_TYPE;

PRINT '=== INDEX CHECK ===';
SELECT
    t.name AS [Table],
    i.name AS [Index],
    i.type_desc AS [Type]
FROM sys.indexes i
INNER JOIN sys.tables t ON i.object_id = t.object_id
WHERE i.name IS NOT NULL AND t.schema_id = SCHEMA_ID('dbo')
ORDER BY t.name, i.name;

PRINT '=== TRIGGER CHECK ===';
SELECT
    OBJECT_NAME(parent_object_id) AS [Table],
    name AS [Trigger],
    OBJECTPROPERTY(object_id, 'ExecIsAfterTrigger') AS [IsAfterTrigger]
FROM sys.objects
WHERE type = 'TR' AND schema_id = SCHEMA_ID('dbo')
ORDER BY [Table], name;

PRINT 'Database creation and verification complete.';
GO
