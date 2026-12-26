// Họ tên: Nguyễn Viết Lộc - MSSV: 2124110205
using Microsoft.Data.SqlClient;
namespace Lab05_Tiet1_AdoNet.Exercises;
public static class Bai2_CapNhatTonKho_NonQuery
{
    public static void Run(string cs)
    {
        using var con = new SqlConnection(cs);
        con.Open();
        Console.Write("Mã vạch: "); var barcode = Console.ReadLine() ?? "";
        Console.Write("Số lượng nhập thêm: ");
        if (!int.TryParse(Console.ReadLine(), out var qty) || qty <= 0) { Console.WriteLine("Số lượng không hợp lệ!"); return; }
        using var cmd = new SqlCommand("UPDATE Products SET StockQuantity += @q WHERE Barcode = @b", con);
        cmd.Parameters.AddWithValue("@q", qty);
        cmd.Parameters.AddWithValue("@b", barcode.Trim());
        Console.WriteLine(cmd.ExecuteNonQuery() > 0 ? "Cập nhật thành công!" : "Không tìm thấy sản phẩm.");
    }
}
