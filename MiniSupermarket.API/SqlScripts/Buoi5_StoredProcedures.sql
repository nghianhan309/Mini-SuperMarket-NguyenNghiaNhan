-- =========================================================================
-- Ho ten sinh vien: Nguyen Nghia Nhan
-- Ma sinh vien: 2123110146
-- Lop: CCQ2411G
-- Mo ta: Script tao 3 Stored Procedures cho Buoi 5 - Tiet 3 (Kitchen Express)
-- =========================================================================
USE [NguyenNghiaNhan_KitchenExpressDb];
GO

-- 1. Stored Procedure chinh (Tiet 3): Thong ke doanh thu theo thu ngan
IF OBJECT_ID('sp_GetRevenueByCashier', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetRevenueByCashier;
GO

CREATE PROCEDURE sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    WHERE CashierUsername IS NOT NULL AND CashierUsername <> ''
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- 2. Bai tap 3.1: Bao cao doanh thu theo khoang ngay (@FromDate, @ToDate)
IF OBJECT_ID('sp_GetRevenueByDateRange', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetRevenueByDateRange;
GO

CREATE PROCEDURE sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
      AND CashierUsername IS NOT NULL AND CashierUsername <> ''
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- 3. Bai tap 3.2: Top 5 san pham ban chay nhat
IF OBJECT_ID('sp_GetTop5SellingProducts', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetTop5SellingProducts;
GO

CREATE PROCEDURE sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 5
        p.ProductId,
        p.Barcode,
        p.ProductName,
        SUM(od.Quantity) AS TotalSold,
        SUM(od.LineTotal) AS TotalRevenue
    FROM OrderDetails od
    INNER JOIN Products p ON od.ProductId = p.ProductId
    GROUP BY p.ProductId, p.Barcode, p.ProductName
    ORDER BY TotalSold DESC, TotalRevenue DESC;
END
GO
