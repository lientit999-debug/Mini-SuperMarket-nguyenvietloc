// Họ tên: Nguyễn Viết Lộc - MSSV: 2124110205
// Buổi 5 - Tiết 3: gọi Stored Procedure
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly string _cs;
        public ReportsController(IConfiguration config) => _cs = config.GetConnectionString("DefaultConnection")!;

        [HttpGet("revenue-by-cashier")]
        public IActionResult RevenueByCashier()
        {
            try
            {
                var data = Run("sp_GetRevenueByCashier");
                return Ok(new
                {
                    success = true,
                    generatedAt = DateTime.Now,
                    totalCashiers = data.Count,
                    grandTotalRevenue = data.Sum(x => Convert.ToDecimal(x["totalRevenue"])),
                    data
                });
            }
            catch (SqlException ex) { return SqlError(ex); }
        }

        [HttpGet("revenue-by-date")]
        public IActionResult RevenueByDate(DateTime fromDate, DateTime toDate) =>
            fromDate > toDate ? BadRequest(new { message = "Từ ngày phải nhỏ hơn hoặc bằng đến ngày!" })
            : Safe("sp_GetRevenueByDateRange", new("@FromDate", fromDate.Date), new("@ToDate", toDate.Date));

        [HttpGet("top-products")]
        public IActionResult TopProducts() => Safe("sp_GetTop5SellingProducts");

        private IActionResult Safe(string proc, params SqlParameter[] ps)
        {
            try { return Ok(Run(proc, ps)); }
            catch (SqlException ex) { return SqlError(ex); }
        }

        private IActionResult SqlError(SqlException ex) =>
            StatusCode(500, new { success = false, message = "Lỗi SQL Server: " + ex.Message });

        private List<Dictionary<string, object>> Run(string proc, params SqlParameter[] ps)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand(proc, con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddRange(ps);
            con.Open();
            using var r = cmd.ExecuteReader();
            var rows = new List<Dictionary<string, object>>();
            while (r.Read())
                rows.Add(Enumerable.Range(0, r.FieldCount).ToDictionary(
                    i => char.ToLower(r.GetName(i)[0]) + r.GetName(i)[1..], i => r.GetValue(i)));
            return rows;
        }
    }
}