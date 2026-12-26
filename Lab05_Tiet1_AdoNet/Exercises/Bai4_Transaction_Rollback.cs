// Họ tên: Nguyễn Viết Lộc - MSSV: 2124110205
using Microsoft.Data.SqlClient;
namespace Lab05_Tiet1_AdoNet.Exercises;
public static class Bai4_Transaction_Rollback
{
    public static void Run(string cs)
    {
        using var con = new SqlConnection(cs);
        con.Open();
        int Stock() => (int)new SqlCommand("SELECT StockQuantity FROM Products WHERE ProductId = 1", con).ExecuteScalar();
        Console.WriteLine($"Tồn SP 1 trước: {Stock()}");
        using (var tx = con.BeginTransaction())
        {
            try
            {
                new SqlCommand("UPDATE Products SET StockQuantity -= 1 WHERE ProductId = 1", con, tx).ExecuteNonQuery();
                // Lỗi cố ý ở bước 2
                new SqlCommand("UPDATE Products SET StockQuantity = 1/0 WHERE ProductId = 2", con, tx).ExecuteNonQuery();
                tx.Commit();
            }
            catch (Exception ex) { tx.Rollback(); Console.WriteLine("Đã Rollback: " + ex.Message); }
        }
        Console.WriteLine($"Tồn SP 1 sau: {Stock()}");
    }
}
