using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Helpers;
using MiniSupermarket.API.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/users
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin được quản trị tài khoản
    public class UsersController : ControllerBase
    {
        private static readonly string[] ValidRoles = { "Admin", "Cashier", "Warehouse" };
        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // GET /api/users: danh sách tài khoản (không trả về mật khẩu băm)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Users.AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new { id = u.UserId, username = u.Username, fullName = u.FullName, role = u.Role, isActive = u.IsActive })
                .ToListAsync();
            return Ok(list);
        }

        // POST /api/users: tạo tài khoản mới
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
        {
            var username = request.Username.Trim();

            if (!ValidRoles.Contains(request.Role))
                return BadRequest(new { message = "Vai trò không hợp lệ (chỉ Admin, Cashier, Warehouse)!" });

            if (await _context.Users.AnyAsync(u => u.Username == username))
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });

            var user = new User
            {
                Username = username,
                PasswordHash = PasswordHelper.Hash(request.Password),
                FullName = request.FullName.Trim(),
                Role = request.Role,
                IsActive = true
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return StatusCode(201, new { id = user.UserId, username = user.Username });
        }

        // PUT /api/users/{id}/reset-password: đặt lại mật khẩu (mặc định 123456 nếu không truyền)
        [HttpPut("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequest request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản!" });

            var newPassword = string.IsNullOrWhiteSpace(request.NewPassword) ? "123456" : request.NewPassword.Trim();
            user.PasswordHash = PasswordHelper.Hash(newPassword);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // PUT /api/users/{id}/toggle-lock: khóa / mở khóa tài khoản
        [HttpPut("{id}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản!" });

            // Không cho Admin tự khóa chính tài khoản đang đăng nhập
            if (string.Equals(user.Username, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Bạn không thể tự khóa tài khoản đang đăng nhập!" });

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Ok(new { isActive = user.IsActive });
        }
    }

    public class CreateUserRequest
    {
        [Required(ErrorMessage = "Tên đăng nhập không được để trống!")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập không vượt quá 50 ký tự!")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự!")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự!")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vai trò không được để trống!")]
        public string Role { get; set; } = string.Empty;
    }

    public class ResetPasswordRequest
    {
        public string? NewPassword { get; set; }
    }
}
