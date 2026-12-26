// Họ tên: Nguyễn Viết Lộc - MSSV: 2124110205
using Lab05_Tiet1_AdoNet.Exercises;
Console.OutputEncoding = System.Text.Encoding.UTF8;
// Đổi Server cho đúng máy của bạn
var cs = @"Server=D20814\MISASME2026;Database=NguyenVietLocBeautyMartDb;Trusted_Connection=True;TrustServerCertificate=True;";
Console.Write("Chọn bài (1-3; 4 = Transaction Tiết 4): ");
switch (Console.ReadLine())
{
    case "1": Bai1_DemSanPham_Scalar.Run(cs); break;
    case "2": Bai2_CapNhatTonKho_NonQuery.Run(cs); break;
    case "3": Bai3_DocDanhSach_DataReader.Run(cs); break;
    case "4": Bai4_Transaction_Rollback.Run(cs); break;
}
