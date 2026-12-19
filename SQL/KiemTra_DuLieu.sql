-- Kiểm tra dữ liệu mồi (Data Seeding) của cửa hàng Beauty Mart
-- Chạy trong SSMS: chọn database NguyenVietLocBeautyMartDb rồi bấm Execute
USE NguyenVietLocBeautyMartDb;
GO

-- 1. Đếm số dòng của 6 bảng (mong đợi: 15, 15, 52, 15, 15, 33)
SELECT 'Users'        AS TenBang, COUNT(*) AS SoDong FROM dbo.Users
UNION ALL SELECT 'Categories',   COUNT(*) FROM dbo.Categories
UNION ALL SELECT 'Products',     COUNT(*) FROM dbo.Products
UNION ALL SELECT 'Customers',    COUNT(*) FROM dbo.Customers
UNION ALL SELECT 'Orders',       COUNT(*) FROM dbo.Orders
UNION ALL SELECT 'OrderDetails', COUNT(*) FROM dbo.OrderDetails;

-- 2. Xem dữ liệu từng bảng (chụp ảnh đưa vào báo cáo)
SELECT * FROM dbo.Categories;
SELECT * FROM dbo.Products;
SELECT * FROM dbo.Customers;
SELECT * FROM dbo.Users;
SELECT * FROM dbo.Orders;
SELECT * FROM dbo.OrderDetails;

-- 3. Sản phẩm kèm tên nhóm hàng (JOIN)
SELECT p.ProductId, p.Barcode, p.ProductName, c.CategoryName, p.Price, p.StockQuantity
FROM dbo.Products p
JOIN dbo.Categories c ON c.CategoryId = p.CategoryId
ORDER BY c.CategoryId, p.ProductId;

-- 4. Kiểm tra tính toàn vẹn hóa đơn: tổng chi tiết phải khớp FinalAmount và TotalItems (không ra dòng nào là đúng)
SELECT o.OrderId, o.OrderCode, o.FinalAmount, SUM(d.LineTotal) AS TongChiTiet, o.TotalItems, SUM(d.Quantity) AS TongSoLuong
FROM dbo.Orders o
JOIN dbo.OrderDetails d ON d.OrderId = o.OrderId
GROUP BY o.OrderId, o.OrderCode, o.FinalAmount, o.TotalItems
HAVING o.FinalAmount <> SUM(d.LineTotal) OR o.TotalItems <> SUM(d.Quantity);

-- 5. Sản phẩm sắp hết hàng (tồn kho <= 20)
SELECT ProductId, ProductName, StockQuantity FROM dbo.Products WHERE StockQuantity <= 20 ORDER BY StockQuantity;
