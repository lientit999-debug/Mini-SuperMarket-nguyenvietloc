using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/orders
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")] // Thanh toán tại quầy: Admin và Cashier
    public class OrdersController : ControllerBase
    {
        private const string WalkInPhone = "0000000000"; // SĐT quy ước của "Khách vãng lai"
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // POST /api/orders/checkout: lập hóa đơn, trừ tồn kho, cộng điểm (10.000đ = 1 điểm) trong 1 giao dịch
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            if (request.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng đang trống!" });

            if (request.Items.Any(i => i.Quantity <= 0))
                return BadRequest(new { message = "Số lượng mỗi mặt hàng phải lớn hơn 0!" });

            // Gộp các dòng trùng sản phẩm
            var lines = request.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();
            var productIds = lines.Select(l => l.ProductId).ToList();

            // Toàn bộ thao tác nằm trong 1 transaction: lỗi ở bước nào thì hoàn tác tất cả
            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var products = await _context.Products
                    .Where(p => productIds.Contains(p.ProductId))
                    .ToListAsync();

                // 1. Kiểm tra sản phẩm tồn tại và đủ tồn kho
                foreach (var line in lines)
                {
                    var p = products.FirstOrDefault(x => x.ProductId == line.ProductId);
                    if (p == null)
                        return BadRequest(new { message = $"Sản phẩm mã {line.ProductId} không tồn tại!" });
                    if (p.StockQuantity < line.Quantity)
                        return BadRequest(new { message = $"Sản phẩm '{p.ProductName}' chỉ còn {p.StockQuantity} trong kho!" });
                }

                // 2. Xác định khách hàng (nhập SĐT -> khách thân thiết, bỏ trống -> khách vãng lai)
                Customer? customer;
                var isWalkIn = string.IsNullOrWhiteSpace(request.CustomerPhone);
                if (isWalkIn)
                {
                    customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == WalkInPhone);
                    if (customer == null)
                    {
                        customer = new Customer
                        {
                            CustomerName = "Khách vãng lai",
                            PhoneNumber = WalkInPhone,
                            Address = null,
                            RewardPoints = 0,
                            MembershipRank = "Chuẩn"
                        };
                        _context.Customers.Add(customer);
                        await _context.SaveChangesAsync();
                    }
                }
                else
                {
                    var phone = request.CustomerPhone!.Trim();
                    customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
                    if (customer == null)
                        return BadRequest(new { message = "Không tìm thấy khách hàng có SĐT này! Hãy để trống SĐT nếu là khách vãng lai." });
                }

                // 3. Tạo hóa đơn + chi tiết (đơn giá lấy từ CSDL, không tin giá do Client gửi lên)
                var details = new List<OrderDetail>();
                foreach (var line in lines)
                {
                    var p = products.First(x => x.ProductId == line.ProductId);
                    p.StockQuantity -= line.Quantity; // trừ tồn kho
                    details.Add(new OrderDetail
                    {
                        ProductId = p.ProductId,
                        Quantity = line.Quantity,
                        UnitPrice = p.Price,
                        LineTotal = p.Price * line.Quantity
                    });
                }

                var finalAmount = details.Sum(d => d.LineTotal);
                var totalItems = details.Sum(d => d.Quantity);
                var points = isWalkIn ? 0 : (int)(finalAmount / 10000m);

                // Mã hóa đơn dạng HD20261219-016 (số thứ tự tăng dần toàn hệ thống, không trùng)
                var seq = await _context.Orders.CountAsync() + 1;
                string orderCode;
                do
                {
                    orderCode = $"HD{DateTime.Now:yyyyMMdd}-{seq:000}";
                    seq++;
                } while (await _context.Orders.AnyAsync(o => o.OrderCode == orderCode));

                var order = new Order
                {
                    OrderCode = orderCode,
                    CreatedDate = DateTime.Now,
                    CustomerId = customer.CustomerId,
                    CashierUsername = User.Identity?.Name ?? request.CashierUsername ?? "unknown",
                    TotalItems = totalItems,
                    FinalAmount = finalAmount,
                    RewardPoints = points,
                    OrderDetails = details
                };
                _context.Orders.Add(order);

                // 4. Cộng điểm tích lũy cho khách thân thiết
                if (!isWalkIn) customer.RewardPoints += points;

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return Ok(new
                {
                    orderId = order.OrderId,
                    orderCode = order.OrderCode,
                    totalItems = order.TotalItems,
                    finalAmount = order.FinalAmount,
                    rewardPoints = order.RewardPoints
                });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return StatusCode(500, new { message = "Thanh toán thất bại: " + ex.Message });
            }
        }

        // GET /api/orders/quick-report?date=2026-12-01: báo cáo nhanh theo ngày (chỉ Admin)
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> QuickReport([FromQuery] DateTime? date)
        {
            var start = (date ?? DateTime.Today).Date;
            var end = start.AddDays(1);

            var orders = _context.Orders.AsNoTracking()
                .Where(o => o.CreatedDate >= start && o.CreatedDate < end);

            var totalOrders = await orders.CountAsync();
            var totalRevenue = await orders.SumAsync(o => (decimal?)o.FinalAmount) ?? 0m;

            var best = await _context.OrderDetails.AsNoTracking()
                .Where(d => d.Order!.CreatedDate >= start && d.Order.CreatedDate < end)
                .GroupBy(d => new { d.ProductId, d.Product!.ProductName })
                .Select(g => new { g.Key.ProductName, Quantity = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Quantity)
                .FirstOrDefaultAsync();

            return Ok(new
            {
                totalOrders,
                totalRevenue,
                bestSellerName = best?.ProductName ?? "Chưa có dữ liệu",
                bestSellerQuantity = best?.Quantity ?? 0
            });
        }
    }

    // DTO nhận dữ liệu thanh toán từ màn hình POS
    public class CheckoutRequest
    {
        public string? CashierUsername { get; set; }
        public string? CustomerPhone { get; set; }
        public List<CheckoutItem> Items { get; set; } = new();
    }

    public class CheckoutItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } // chỉ để tham khảo, Server dùng giá trong CSDL
    }
}
