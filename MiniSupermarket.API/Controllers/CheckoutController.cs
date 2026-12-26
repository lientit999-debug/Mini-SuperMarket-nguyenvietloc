// Họ tên: Nguyễn Viết Lộc - MSSV: 2124110205
// Buổi 5 - Tiết 5: thanh toán POS và hủy đơn bằng SqlTransaction (ACID)
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers
{
    public class CartItemCheckoutDto { public int ProductId { get; set; } public int Quantity { get; set; } }

    public class CheckoutRequestDto
    {
        public string? CashierUsername { get; set; }
        public int CustomerId { get; set; }           // 0 = tìm theo SĐT / khách vãng lai
        public string? CustomerPhone { get; set; }
        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }

    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CheckoutController : ControllerBase
    {
        private const string WalkInPhone = "0000000000";
        private readonly string _cs;
        public CheckoutController(IConfiguration config) => _cs = config.GetConnectionString("DefaultConnection")!;

        [HttpPost]
        public IActionResult Checkout(CheckoutRequestDto req)
        {
            if (req.Items.Count == 0 || req.Items.Any(i => i.Quantity <= 0))
                return BadRequest(new { message = "Giỏ hàng rỗng hoặc số lượng không hợp lệ!" });

            using var con = new SqlConnection(_cs);
            con.Open();
            using var tx = con.BeginTransaction();
            SqlCommand Cmd(string sql, params (string, object)[] ps)
            {
                var c = new SqlCommand(sql, con, tx);
                foreach (var (n, v) in ps) c.Parameters.AddWithValue(n, v);
                return c;
            }
            try
            {
                var phone = string.IsNullOrWhiteSpace(req.CustomerPhone) ? WalkInPhone : req.CustomerPhone.Trim();
                var found = req.CustomerId > 0
                    ? Cmd("SELECT CustomerId FROM Customers WHERE CustomerId=@v AND PhoneNumber<>@w", ("@v", req.CustomerId), ("@w", WalkInPhone)).ExecuteScalar()
                    : Cmd("SELECT CustomerId FROM Customers WHERE PhoneNumber=@v", ("@v", phone)).ExecuteScalar();
                var isWalkIn = req.CustomerId <= 0 && phone == WalkInPhone;
                if (found == null && !isWalkIn) throw new InvalidOperationException("Không tìm thấy khách hàng!");
                int customerId = found != null ? (int)found : (int)Cmd(
                    "INSERT INTO Customers (CustomerName, PhoneNumber, RewardPoints, MembershipRank) OUTPUT INSERTED.CustomerId VALUES (N'Khách vãng lai', @p, 0, N'Chuẩn')",
                    ("@p", WalkInPhone)).ExecuteScalar();

                var code = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
                int orderId = (int)Cmd(@"INSERT INTO Orders (OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints)
                    OUTPUT INSERTED.OrderId VALUES (@c, GETDATE(), @u, @k, 0, 0, 0)",
                    ("@c", code), ("@u", User.Identity?.Name ?? req.CashierUsername ?? "unknown"), ("@k", customerId)).ExecuteScalar();

                decimal total = 0; int count = 0;
                foreach (var g in req.Items.GroupBy(i => i.ProductId))
                {
                    int qty = g.Sum(i => i.Quantity);
                    // Kiểm tra và trừ kho trong 1 lệnh để 2 quầy không bán trùng; giá lấy từ CSDL
                    var price = Cmd("UPDATE Products SET StockQuantity -= @q OUTPUT INSERTED.Price WHERE ProductId=@p AND StockQuantity >= @q",
                        ("@q", qty), ("@p", g.Key)).ExecuteScalar()
                        ?? throw new InvalidOperationException($"Sản phẩm ID {g.Key} không tồn tại hoặc không đủ tồn kho!");
                    var line = (decimal)price * qty;
                    Cmd("INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal) VALUES (@o,@p,@q,@u,@l)",
                        ("@o", orderId), ("@p", g.Key), ("@q", qty), ("@u", price), ("@l", line)).ExecuteNonQuery();
                    total += line; count += qty;
                }

                int points = isWalkIn ? 0 : (int)(total / 10000);
                Cmd("UPDATE Orders SET TotalItems=@n, FinalAmount=@t, RewardPoints=@r WHERE OrderId=@o",
                    ("@n", count), ("@t", total), ("@r", points), ("@o", orderId)).ExecuteNonQuery();
                Cmd("UPDATE Customers SET RewardPoints += @r WHERE CustomerId=@k", ("@r", points), ("@k", customerId)).ExecuteNonQuery();
                tx.Commit();
                return Ok(new { success = true, orderId, orderCode = code, totalItems = count, finalAmount = total, rewardPoints = points });
            }
            catch (Exception ex)
            {
                tx.Rollback();
                return BadRequest(new { success = false, message = "Giao dịch đã Rollback: " + ex.Message });
            }
        }

        // Bài tập mở rộng: hủy đơn và hoàn kho (chỉ Admin)
        [HttpDelete("cancel/{orderId:int}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Cancel(int orderId)
        {
            using var con = new SqlConnection(_cs);
            con.Open();
            using var tx = con.BeginTransaction();
            try
            {
                using var cmd = new SqlCommand(@"
                    UPDATE p SET p.StockQuantity += d.Qty FROM Products p
                      JOIN (SELECT ProductId, SUM(Quantity) Qty FROM OrderDetails WHERE OrderId=@id GROUP BY ProductId) d ON p.ProductId=d.ProductId;
                    UPDATE c SET c.RewardPoints = CASE WHEN c.RewardPoints >= o.RewardPoints THEN c.RewardPoints - o.RewardPoints ELSE 0 END
                      FROM Customers c JOIN Orders o ON o.CustomerId=c.CustomerId WHERE o.OrderId=@id;
                    DELETE FROM OrderDetails WHERE OrderId=@id;", con, tx);
                cmd.Parameters.AddWithValue("@id", orderId);
                // Khóa hóa đơn trước, tránh 2 lần hủy cùng lúc cộng kho 2 lần
                using var check = new SqlCommand("SELECT OrderId FROM Orders WITH (UPDLOCK) WHERE OrderId=@id", con, tx);
                check.Parameters.AddWithValue("@id", orderId);
                if (check.ExecuteScalar() == null) return NotFound(new { message = "Không tìm thấy hóa đơn!" });
                cmd.ExecuteNonQuery();
                cmd.CommandText = "DELETE FROM Orders WHERE OrderId=@id";
                cmd.ExecuteNonQuery();
                tx.Commit();
                return Ok(new { success = true, message = $"Đã hủy hóa đơn #{orderId} và hoàn kho." });
            }
            catch (Exception ex)
            {
                tx.Rollback();
                return BadRequest(new { success = false, message = "Hủy thất bại, đã Rollback: " + ex.Message });
            }
        }
    }
}
