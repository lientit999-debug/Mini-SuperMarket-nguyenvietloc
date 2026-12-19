using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/products
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")] // Cả 3 vai trò được xem/tra cứu sản phẩm
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ sản phẩm kèm tên nhóm hàng (GET /api/products)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Products
                .AsNoTracking()
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category!.CategoryName
                })
                .ToListAsync();
            return Ok(list);
        }

        // 2. READ: Tra cứu sản phẩm theo mã vạch cho màn hình POS (GET /api/products/barcode/{barcode})
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Where(p => p.Barcode == barcode.Trim())
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category!.CategoryName
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" });
            }
            return Ok(product);
        }

        // 3. Eager Loading: Lấy sản phẩm kèm tên nhóm hàng (GET /api/products/with-category)
        [HttpGet("with-category")]
        public async Task<IActionResult> GetWithCategory()
        {
            var result = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Select(p => new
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

        // 4. Cảnh báo tồn kho: Lấy sản phẩm sắp hết hàng (GET /api/products/low-stock)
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

        // 5. CREATE: Thêm sản phẩm (chỉ Admin, Warehouse) - POST /api/products
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] ProductRequest request)
        {
            var barcode = request.Barcode.Trim();

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == request.CategoryId))
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });

            if (await _context.Products.AnyAsync(p => p.Barcode == barcode))
                return Conflict(new { message = "Mã vạch đã tồn tại trong hệ thống!" });

            var product = new Product
            {
                Barcode = barcode,
                ProductName = request.ProductName.Trim(),
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                CategoryId = request.CategoryId
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return StatusCode(201, new { productId = product.ProductId });
        }

        // 6. UPDATE: Cập nhật sản phẩm (chỉ Admin, Warehouse) - PUT /api/products/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductRequest request)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });

            var barcode = request.Barcode.Trim();

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == request.CategoryId))
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });

            if (await _context.Products.AnyAsync(p => p.Barcode == barcode && p.ProductId != id))
                return Conflict(new { message = "Mã vạch đã được dùng cho sản phẩm khác!" });

            product.Barcode = barcode;
            product.ProductName = request.ProductName.Trim();
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;
            product.CategoryId = request.CategoryId;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 7. DELETE: Xóa sản phẩm (chỉ Admin, Warehouse) - DELETE /api/products/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });

            // Sản phẩm đã có trong hóa đơn thì không được xóa (giữ toàn vẹn lịch sử bán hàng)
            if (await _context.OrderDetails.AnyAsync(d => d.ProductId == id))
                return BadRequest(new { message = "Sản phẩm đã phát sinh hóa đơn, không thể xóa!" });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    // DTO nhận dữ liệu thêm/sửa sản phẩm từ Client
    public class ProductRequest
    {
        [Required(ErrorMessage = "Mã vạch sản phẩm không được trống!")]
        [StringLength(50, ErrorMessage = "Mã vạch không vượt quá 50 ký tự!")]
        public string Barcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên sản phẩm không được để trống!")]
        [StringLength(150, ErrorMessage = "Tên sản phẩm không vượt quá 150 ký tự!")]
        public string ProductName { get; set; } = string.Empty;

        [Range(0, 1000000000, ErrorMessage = "Đơn giá phải là số không âm!")]
        public decimal Price { get; set; }

        [Range(0, 1000000, ErrorMessage = "Tồn kho phải là số nguyên không âm!")]
        public int StockQuantity { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhóm hàng!")]
        public int CategoryId { get; set; }
    }
}
