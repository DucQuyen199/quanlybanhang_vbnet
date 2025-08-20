-- Tạo cơ sở dữ liệu quản lý bán hàng
CREATE DATABASE SalesManagement;
GO

USE SalesManagement;
GO

-- Bảng Danh mục sản phẩm
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255),
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Bảng Sản phẩm
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    CategoryID INT,
    Price DECIMAL(18,2) NOT NULL,
    StockQuantity INT DEFAULT 0,
    Description NVARCHAR(500),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);

-- Bảng Khách hàng
CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(15),
    Email NVARCHAR(100),
    Address NVARCHAR(255),
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Bảng Hóa đơn bán hàng
CREATE TABLE Sales (
    SaleID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT,
    SaleDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(18,2) DEFAULT 0,
    Status NVARCHAR(50) DEFAULT N'Completed',
    Notes NVARCHAR(255),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);

-- Bảng Chi tiết hóa đơn
CREATE TABLE SaleDetails (
    SaleDetailID INT IDENTITY(1,1) PRIMARY KEY,
    SaleID INT,
    ProductID INT,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    TotalPrice AS (Quantity * UnitPrice),
    FOREIGN KEY (SaleID) REFERENCES Sales(SaleID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);

-- Insert dữ liệu mẫu

-- Categories
INSERT INTO Categories (CategoryName, Description) VALUES
(N'Điện thoại', N'Các loại điện thoại thông minh'),
(N'Laptop', N'Máy tính xách tay'),
(N'Phụ kiện', N'Phụ kiện điện tử'),
(N'Tablet', N'Máy tính bảng');

-- Products
INSERT INTO Products (ProductName, CategoryID, Price, StockQuantity, Description) VALUES
(N'iPhone 15 Pro', 1, 25000000, 50, N'Điện thoại iPhone 15 Pro 128GB'),
(N'Samsung Galaxy S24', 1, 20000000, 30, N'Samsung Galaxy S24 256GB'),
(N'MacBook Air M2', 2, 28000000, 20, N'MacBook Air M2 13 inch'),
(N'Dell XPS 13', 2, 22000000, 15, N'Dell XPS 13 Intel i7'),
(N'AirPods Pro', 3, 5500000, 100, N'Tai nghe AirPods Pro'),
(N'iPad Air', 4, 15000000, 25, N'iPad Air 64GB WiFi');

-- Customers
INSERT INTO Customers (CustomerName, Phone, Email, Address) VALUES
(N'Nguyễn Văn An', '0901234567', 'an.nguyen@email.com', N'123 Nguyễn Trãi, Q1, TP.HCM'),
(N'Trần Thị Bình', '0912345678', 'binh.tran@email.com', N'456 Lê Lợi, Q3, TP.HCM'),
(N'Lê Văn Cường', '0923456789', 'cuong.le@email.com', N'789 Võ Văn Tần, Q3, TP.HCM'),
(N'Phạm Thị Dung', '0934567890', 'dung.pham@email.com', N'321 Pasteur, Q1, TP.HCM');

-- Sales
INSERT INTO Sales (CustomerID, SaleDate, TotalAmount, Status) VALUES
(1, GETDATE()-5, 25000000, N'Completed'),
(2, GETDATE()-3, 5500000, N'Completed'),
(3, GETDATE()-1, 43000000, N'Completed');

-- SaleDetails
INSERT INTO SaleDetails (SaleID, ProductID, Quantity, UnitPrice) VALUES
(1, 1, 1, 25000000),  -- iPhone 15 Pro
(2, 5, 1, 5500000),   -- AirPods Pro
(3, 3, 1, 28000000),  -- MacBook Air M2
(3, 4, 1, 15000000);  -- iPad Air

-- Stored Procedures
GO
CREATE PROCEDURE sp_GetProductsByCategory
    @CategoryID INT
AS
BEGIN
    SELECT p.ProductID, p.ProductName, p.Price, p.StockQuantity, c.CategoryName
    FROM Products p
    INNER JOIN Categories c ON p.CategoryID = c.CategoryID
    WHERE p.CategoryID = @CategoryID OR @CategoryID = 0
    ORDER BY p.ProductName
END
GO

CREATE PROCEDURE sp_CreateSale
    @CustomerID INT,
    @ProductID INT,
    @Quantity INT,
    @UnitPrice DECIMAL(18,2)
AS
BEGIN
    DECLARE @SaleID INT
    
    -- Tạo hóa đơn mới
    INSERT INTO Sales (CustomerID, TotalAmount) VALUES (@CustomerID, @Quantity * @UnitPrice)
    SET @SaleID = SCOPE_IDENTITY()
    
    -- Thêm chi tiết hóa đơn
    INSERT INTO SaleDetails (SaleID, ProductID, Quantity, UnitPrice) 
    VALUES (@SaleID, @ProductID, @Quantity, @UnitPrice)
    
    -- Cập nhật tồn kho
    UPDATE Products SET StockQuantity = StockQuantity - @Quantity WHERE ProductID = @ProductID
    
    SELECT @SaleID as SaleID
END
GO

CREATE PROCEDURE sp_GetSalesReport
    @FromDate DATETIME = NULL,
    @ToDate DATETIME = NULL
AS
BEGIN
    IF @FromDate IS NULL SET @FromDate = DATEADD(month, -1, GETDATE())
    IF @ToDate IS NULL SET @ToDate = GETDATE()
    
    SELECT 
        s.SaleID,
        c.CustomerName,
        s.SaleDate,
        s.TotalAmount,
        s.Status
    FROM Sales s
    INNER JOIN Customers c ON s.CustomerID = c.CustomerID
    WHERE s.SaleDate BETWEEN @FromDate AND @ToDate
    ORDER BY s.SaleDate DESC
END
GO
