USE NguyenVietLocBeautyMartDb;
GO
CREATE OR ALTER PROCEDURE sp_GetRevenueByCashier AS
BEGIN
    SET NOCOUNT ON;
    SELECT CashierUsername, COUNT(*) AS TotalOrders, SUM(FinalAmount) AS TotalRevenue, SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders GROUP BY CashierUsername ORDER BY TotalRevenue DESC;
END
GO
CREATE OR ALTER PROCEDURE sp_GetRevenueByDateRange @FromDate DATETIME, @ToDate DATETIME AS
BEGIN
    SET NOCOUNT ON;
    SELECT CashierUsername, COUNT(*) AS TotalOrders, SUM(FinalAmount) AS TotalRevenue
    FROM Orders WHERE CreatedDate >= @FromDate AND CreatedDate < DATEADD(DAY, 1, @ToDate)
    GROUP BY CashierUsername ORDER BY TotalRevenue DESC;
END
GO
CREATE OR ALTER PROCEDURE sp_GetTop5SellingProducts AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 5 p.ProductId, p.ProductName, SUM(d.Quantity) AS TotalSold
    FROM OrderDetails d JOIN Products p ON p.ProductId = d.ProductId
    GROUP BY p.ProductId, p.ProductName ORDER BY TotalSold DESC;
END
GO
