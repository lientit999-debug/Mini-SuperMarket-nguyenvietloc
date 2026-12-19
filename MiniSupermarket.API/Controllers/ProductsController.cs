using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/products
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")] // Cần đăng nhập bằng quyền Admin hoặc Cashier
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ sản phẩm (GET /api/products)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Products.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        // 2. BÀI TẬP 1 - Eager Loading: Lấy sản phẩm kèm tên nhóm hàng (GET /api/products/with-category)
        [HttpGet("with-category")]
        public async Task<IActionResult> GetWithCategory()
        {
            var result = await _context.Products
                .Include(p => p.Category)   // Nạp kèm bảng Categories (JOIN)
                .AsNoTracking()             // Chỉ đọc dữ liệu nên tắt theo dõi thay đổi để nhanh hơn
                .Select(p => new            // Chỉ chọn các trường cần thiết, tránh trả dữ liệu dư thừa
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category!.CategoryName,
                    IsLowStock = p.StockQuantity <= 20
                })
                .ToListAsync();

            return Ok(result);
        }

        // 3. BÀI TẬP 2 - Cảnh báo tồn kho: Lấy sản phẩm sắp hết hàng (GET /api/products/low-stock)
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock()
        {
            var result = await _context.Products
                .AsNoTracking()
                .Where(p => p.StockQuantity <= 20)
                .OrderBy(p => p.StockQuantity)
                .ToListAsync();

            return Ok(result);
        }
    }
}
