// Họ tên: Nguyễn Viết Lộc - MSSV: 2124110205
using Microsoft.Data.SqlClient;
namespace Lab05_Tiet1_AdoNet.Exercises;
public static class Bai1_DemSanPham_Scalar
{
    public static void Run(string cs)
    {
        using var con = new SqlConnection(cs);
        con.Open();
        using var cmd = new SqlCommand("SELECT COUNT(*) FROM Products", con);
        Console.WriteLine($"Tổng số sản phẩm: {Convert.ToInt32(cmd.ExecuteScalar())}");
    }
}
