namespace MiniSupermarket.WinForms
{
    // Dòng hàng trong giỏ POS
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    // Sản phẩm (nhận từ GET /api/products và /api/products/barcode/{barcode})
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    // Tài khoản nhân viên (nhận từ GET /api/users)
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    // Kết quả thanh toán (nhận từ POST /api/orders/checkout)
    public class CheckoutResultDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }

    // Báo cáo nhanh theo ngày (nhận từ GET /api/orders/quick-report)
    public class QuickReportDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSellerName { get; set; } = string.Empty;
        public int BestSellerQuantity { get; set; }
    }

    // [BUỔI 5] GET /api/reports/revenue-by-cashier (cả mọi thời gian)
    public class CashierRevenueDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPointsAwarded { get; set; }
    }
    public class CashierReportDto { public List<CashierRevenueDto> Data { get; set; } = new(); }
}
