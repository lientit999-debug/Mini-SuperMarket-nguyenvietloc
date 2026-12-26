// Họ tên: Nguyễn Viết Lộc - MSSV: 2124110205
using Microsoft.Data.SqlClient;
namespace Lab05_Tiet1_AdoNet.Exercises;
public static class Bai3_DocDanhSach_DataReader
{
    public static void Run(string cs)
    {
        using var con = new SqlConnection(cs);
        con.Open();
        using var cmd = new SqlCommand("SELECT Barcode, ProductName, Price, StockQuantity FROM Products ORDER BY ProductId", con);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            Console.WriteLine($"{r.GetString(0)} | {r.GetString(1)} | {r.GetDecimal(2):N0} đ | tồn {r.GetInt32(3)}");
    }
}
