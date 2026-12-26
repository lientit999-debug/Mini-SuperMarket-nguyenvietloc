// Họ tên: Nguyễn Viết Lộc - MSSV: 2124110205
// Buổi 5 - Tiết 2: ADO.NET thuần (SqlDataReader, DataTable)
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/ado-products")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public class AdoProductController : ControllerBase
    {
        private const string Select = "SELECT ProductId, Barcode, ProductName, Price, StockQuantity FROM Products";
        private readonly string _cs;
        public AdoProductController(IConfiguration config) => _cs = config.GetConnectionString("DefaultConnection")!;

        [HttpGet("barcode/{barcode}")]
        public IActionResult ByBarcode(string barcode)
        {
            var list = Read(Select + " WHERE Barcode = @Barcode", new SqlParameter("@Barcode", barcode.Trim()));
            return list.Count > 0 ? Ok(list[0]) : NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
        }

        // Bài tập 2.1: cảnh báo hàng sắp hết
        [HttpGet("filter-stock")]
        public IActionResult FilterStock(int minStock = 50) =>
            Ok(Read(Select + " WHERE StockQuantity <= @MinStock ORDER BY StockQuantity", new SqlParameter("@MinStock", minStock)));

        [HttpGet("disconnected-cache")]
        public IActionResult DisconnectedCache()
        {
            var table = Fill(Select + " ORDER BY ProductId");
            return Ok(new { totalLoaded = table.Rows.Count, cachedAt = DateTime.Now, data = table.Rows.Cast<DataRow>().Select(r => new {
                productId = (int)r["ProductId"], barcode = (string)r["Barcode"], productName = (string)r["ProductName"],
                price = (decimal)r["Price"], stockQuantity = (int)r["StockQuantity"] }) });
        }

        // Bài tập 2.2: đếm sản phẩm theo danh mục
        [HttpGet("count-by-category")]
        public IActionResult CountByCategory() =>
            Ok(Fill("SELECT CategoryId, COUNT(*) AS Total FROM Products GROUP BY CategoryId").Rows.Cast<DataRow>()
                .Select(r => new { categoryId = (int)r["CategoryId"], total = (int)r["Total"] }));

        private DataTable Fill(string sql)
        {
            var table = new DataTable();
            using var con = new SqlConnection(_cs);
            using var adapter = new SqlDataAdapter(sql, con);
            adapter.Fill(table); // tự mở và đóng kết nối
            return table;
        }

        private List<object> Read(string sql, SqlParameter p)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.Add(p);
            con.Open();
            using var r = cmd.ExecuteReader();
            var list = new List<object>();
            while (r.Read())
                list.Add(new { productId = r.GetInt32(0), barcode = r.GetString(1), productName = r.GetString(2), price = r.GetDecimal(3), stockQuantity = r.GetInt32(4) });
            return list;
        }
    }
}
