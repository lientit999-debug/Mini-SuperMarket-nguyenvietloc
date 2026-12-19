-- BUỔI 4: Nạp 15 tài khoản kiểm thử phân quyền theo bảng trong bài giảng
-- Chạy trong SSMS: chọn database NguyenVietLocBeautyMartDb rồi bấm Execute (chạy nhiều lần vẫn an toàn)
-- Mật khẩu của tất cả tài khoản: 123456  (SHA-256 dạng chữ thường, khớp PasswordHelper trong API)
USE NguyenVietLocBeautyMartDb;
GO

DECLARE @Hash NVARCHAR(MAX) = N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92';

MERGE dbo.Users AS target
USING (VALUES
    (N'admin01',      N'Nguyễn Quản Trị',   N'Admin'),
    (N'admin02',      N'Trần Giám Đốc',     N'Admin'),
    (N'cashier01',    N'Lê Thu Ngân',       N'Cashier'),
    (N'cashier02',    N'Phạm Bán Hàng',     N'Cashier'),
    (N'cashier03',    N'Hoàng Thu Ngân',    N'Cashier'),
    (N'cashier04',    N'Vũ Thị Quầy',       N'Cashier'),
    (N'cashier05',    N'Đỗ Bán Lẻ',         N'Cashier'),
    (N'ware01',       N'Ngô Quản Kho',      N'Warehouse'),
    (N'ware02',       N'Bùi Kiểm Kê',       N'Warehouse'),
    (N'ware03',       N'Dương Thủ Kho',     N'Warehouse'),
    (N'ware04',       N'Lý Nhập Hàng',      N'Warehouse'),
    (N'admin_backup', N'Đặng Hỗ Trợ',       N'Admin'),
    (N'cashier06',    N'Hồ Ca Chiều',       N'Cashier'),
    (N'ware05',       N'Trương Vận Chuyển', N'Warehouse'),
    (N'supervisor',   N'Mai Giám Sát',      N'Admin')
) AS source (Username, FullName, Role)
ON target.Username = source.Username
WHEN MATCHED THEN
    UPDATE SET FullName = source.FullName, Role = source.Role, IsActive = 1, PasswordHash = @Hash
WHEN NOT MATCHED THEN
    INSERT (Username, PasswordHash, FullName, Role, IsActive)
    VALUES (source.Username, @Hash, source.FullName, source.Role, 1);
GO

-- Kiểm tra: phải thấy đủ 15 tài khoản của bài giảng (cùng các tài khoản cũ như admin, cashier, manager01...)
SELECT UserId, Username, FullName, Role, IsActive FROM dbo.Users ORDER BY UserId;
GO
