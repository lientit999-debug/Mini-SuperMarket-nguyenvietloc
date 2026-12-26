using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class SalesController : ControllerBase
    {
        private readonly SupermarketDbContext _db;
        public SalesController(SupermarketDbContext db) => _db = db;

        // Danh sách hóa đơn, mới nhất trước
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Orders.AsNoTracking()
            .OrderByDescending(o => o.CreatedDate)
            .Select(o => new { o.OrderId, o.OrderCode, o.CreatedDate, o.CashierUsername,
                CustomerName = o.Customer!.CustomerName, o.TotalItems, o.FinalAmount })
            .ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDetails(int id) => Ok(await _db.OrderDetails.AsNoTracking()
            .Where(d => d.OrderId == id)
            .Select(d => new { d.ProductId, d.Product!.ProductName, d.Quantity, d.UnitPrice, d.LineTotal })
            .ToListAsync());
    }
}
