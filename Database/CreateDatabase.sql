IF DB_ID('DyeHouseInventoryDB') IS NULL
    CREATE DATABASE DyeHouseInventoryDB;
GO
USE DyeHouseInventoryDB;
GO

CREATE TABLE Warehouses (
    WarehouseID INT IDENTITY(1,1) PRIMARY KEY,
    WarehouseName NVARCHAR(100) NOT NULL UNIQUE,
    IsActive BIT NOT NULL CONSTRAINT DF_Warehouses_IsActive DEFAULT 1
);

CREATE TABLE Items (
    ItemID INT IDENTITY(1,1) PRIMARY KEY,
    WarehouseID INT NOT NULL,
    ItemCode NVARCHAR(30) NOT NULL UNIQUE,
    ItemName NVARCHAR(150) NOT NULL,
    Unit NVARCHAR(10) NOT NULL CHECK (Unit IN ('KG','Meter')),
    IsActive BIT NOT NULL CONSTRAINT DF_Items_IsActive DEFAULT 1,
    CONSTRAINT FK_Items_Warehouses FOREIGN KEY (WarehouseID) REFERENCES Warehouses(WarehouseID)
);

CREATE TABLE Suppliers (
    SupplierID INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(150) NOT NULL,
    Phone NVARCHAR(30) NULL
);

CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(150) NOT NULL,
    Phone NVARCHAR(30) NULL
);

CREATE TABLE ReceiptHeaders (
    ReceiptID INT IDENTITY(1,1) PRIMARY KEY,
    ReceiptNumber NVARCHAR(30) NOT NULL UNIQUE,
    ReceiptDate DATE NOT NULL,
    WarehouseID INT NOT NULL,
    SupplierID INT NULL,
    Notes NVARCHAR(500) NULL,
    CONSTRAINT FK_Receipt_Warehouse FOREIGN KEY (WarehouseID) REFERENCES Warehouses(WarehouseID),
    CONSTRAINT FK_Receipt_Supplier FOREIGN KEY (SupplierID) REFERENCES Suppliers(SupplierID)
);

CREATE TABLE ReceiptDetails (
    ReceiptDetailID INT IDENTITY(1,1) PRIMARY KEY,
    ReceiptID INT NOT NULL,
    ItemID INT NOT NULL,
    Quantity DECIMAL(18,3) NOT NULL CHECK (Quantity > 0),
    CONSTRAINT FK_ReceiptDetails_Header FOREIGN KEY (ReceiptID) REFERENCES ReceiptHeaders(ReceiptID),
    CONSTRAINT FK_ReceiptDetails_Item FOREIGN KEY (ItemID) REFERENCES Items(ItemID)
);

CREATE TABLE IssueHeaders (
    IssueID INT IDENTITY(1,1) PRIMARY KEY,
    IssueNumber NVARCHAR(30) NOT NULL UNIQUE,
    IssueDate DATE NOT NULL,
    WarehouseID INT NOT NULL,
    CustomerID INT NULL,
    Notes NVARCHAR(500) NULL,
    CONSTRAINT FK_Issue_Warehouse FOREIGN KEY (WarehouseID) REFERENCES Warehouses(WarehouseID),
    CONSTRAINT FK_Issue_Customer FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);

CREATE TABLE IssueDetails (
    IssueDetailID INT IDENTITY(1,1) PRIMARY KEY,
    IssueID INT NOT NULL,
    ItemID INT NOT NULL,
    Quantity DECIMAL(18,3) NOT NULL CHECK (Quantity > 0),
    CONSTRAINT FK_IssueDetails_Header FOREIGN KEY (IssueID) REFERENCES IssueHeaders(IssueID),
    CONSTRAINT FK_IssueDetails_Item FOREIGN KEY (ItemID) REFERENCES Items(ItemID)
);
GO




CREATE VIEW vw_StockBalance AS
SELECT
    W.WarehouseID, W.WarehouseName,
    I.ItemID, I.ItemCode, I.ItemName, I.Unit,
    COALESCE(R.TotalReceived, 0) AS TotalReceived,
    COALESCE(S.TotalIssued, 0) AS TotalIssued,
    COALESCE(R.TotalReceived, 0) - COALESCE(S.TotalIssued, 0) AS CurrentBalance
FROM Warehouses W
INNER JOIN Items I ON I.WarehouseID = W.WarehouseID
LEFT JOIN (
    SELECT H.WarehouseID, D.ItemID, SUM(D.Quantity) AS TotalReceived
    FROM ReceiptHeaders H INNER JOIN ReceiptDetails D ON D.ReceiptID = H.ReceiptID
    GROUP BY H.WarehouseID, D.ItemID
) R ON R.WarehouseID = W.WarehouseID AND R.ItemID = I.ItemID
LEFT JOIN (
    SELECT H.WarehouseID, D.ItemID, SUM(D.Quantity) AS TotalIssued
    FROM IssueHeaders H INNER JOIN IssueDetails D ON D.IssueID = H.IssueID
    GROUP BY H.WarehouseID, D.ItemID
) S ON S.WarehouseID = W.WarehouseID AND S.ItemID = I.ItemID;
GO



-- الصرف
CREATE   VIEW [dbo].[vw_IssueReport] AS
SELECT H.IssueID, H.IssueNumber, H.IssueDate, H.Notes,
       W.WarehouseName, C.CustomerName,
       I.ItemCode, I.ItemName, I.Unit, D.Quantity
FROM dbo.IssueHeaders H
JOIN dbo.IssueDetails D ON D.IssueID = H.IssueID
JOIN dbo.Items I        ON I.ItemID = D.ItemID
JOIN dbo.Warehouses W   ON W.WarehouseID = H.WarehouseID
LEFT JOIN dbo.Customers C ON C.CustomerID = H.CustomerID;
GO




-- الوارد
CREATE   VIEW [dbo].[vw_ReceiptReport] AS
SELECT H.ReceiptID, H.ReceiptNumber, H.ReceiptDate, H.Notes,
       W.WarehouseName, S.SupplierName,
       I.ItemCode, I.ItemName, I.Unit, D.Quantity
FROM dbo.ReceiptHeaders H
JOIN dbo.ReceiptDetails D ON D.ReceiptID = H.ReceiptID
JOIN dbo.Items I          ON I.ItemID = D.ItemID
JOIN dbo.Warehouses W     ON W.WarehouseID = H.WarehouseID
LEFT JOIN dbo.Suppliers S ON S.SupplierID = H.SupplierID;
GO