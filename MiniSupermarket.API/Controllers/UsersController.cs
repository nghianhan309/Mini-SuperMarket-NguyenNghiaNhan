using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers {
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/users
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới được quản trị tài khoản nhân viên
    public class UsersController : ControllerBase {
        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context) {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ danh sách tài khoản nhân viên (GET /api/users)
        [HttpGet]
        public async Task<IActionResult> GetAll() {
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new {
                    Id = u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.PhoneNumber,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        // 2. CREATE: Tạo tài khoản mới (POST /api/users)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequestDto request) {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password)) {
                return BadRequest(new { message = "Tên đăng nhập và mật khẩu không được để trống!" });
            }

            string normalizedUsername = request.Username.Trim();
            bool exists = await _context.Users.AnyAsync(u => u.Username == normalizedUsername);
            if (exists) {
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });
            }

            var allowedRoles = new[] { "Admin", "Cashier", "Warehouse" };
            string role = allowedRoles.Contains(request.Role) ? request.Role : "Cashier";

            var newUser = new User {
                Username = normalizedUsername,
                Password = request.Password.Trim(),
                FullName = string.IsNullOrWhiteSpace(request.FullName) ? normalizedUsername : request.FullName.Trim(),
                Role = role,
                PhoneNumber = request.PhoneNumber?.Trim(),
                IsActive = true
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new {
                Id = newUser.UserId,
                newUser.Username,
                newUser.FullName,
                newUser.Role,
                newUser.IsActive
            });
        }

        // 2b. UPDATE: Cập nhật họ tên & phân quyền Role (và mật khẩu nếu có nhập) (PUT /api/users/{id})
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequestDto request) {
            var user = await _context.Users.FindAsync(id);
            if (user == null) {
                return NotFound(new { message = "Không tìm thấy tài khoản cần cập nhật!" });
            }

            var allowedRoles = new[] { "Admin", "Cashier", "Warehouse" };
            if (!allowedRoles.Contains(request.Role)) {
                return BadRequest(new { message = "Vai trò không hợp lệ! Chỉ chấp nhận Admin, Cashier hoặc Warehouse." });
            }

            var currentUsername = User.Identity?.Name;
            if (string.Equals(user.Username, currentUsername, StringComparison.OrdinalIgnoreCase) && request.Role != "Admin") {
                return BadRequest(new { message = "Không thể tự hạ quyền Admin của tài khoản đang đăng nhập!" });
            }

            if (!string.IsNullOrWhiteSpace(request.FullName)) {
                user.FullName = request.FullName.Trim();
            }
            user.Role = request.Role;

            if (!string.IsNullOrWhiteSpace(request.Password)) {
                user.Password = request.Password.Trim();
            }

            await _context.SaveChangesAsync();

            return Ok(new {
                Id = user.UserId,
                user.Username,
                user.FullName,
                user.Role,
                user.IsActive,
                message = $"Đã cập nhật tài khoản '{user.Username}' sang vai trò {user.Role}!"
            });
        }

        // 3. RESET PASSWORD: Đặt lại mật khẩu về mặc định 123456 (PUT /api/users/{id}/reset-password)
        [HttpPut("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id) {
            var user = await _context.Users.FindAsync(id);
            if (user == null) {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            user.Password = "123456";
            await _context.SaveChangesAsync();
            return Ok(new { message = $"Đã đặt lại mật khẩu tài khoản '{user.Username}' về 123456." });
        }

        // 4. TOGGLE LOCK: Khóa / Mở khóa tài khoản (PUT /api/users/{id}/toggle-lock)
        [HttpPut("{id:int}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id) {
            var user = await _context.Users.FindAsync(id);
            if (user == null) {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            var currentUsername = User.Identity?.Name;
            if (string.Equals(user.Username, currentUsername, StringComparison.OrdinalIgnoreCase)) {
                return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập!" });
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Ok(new {
                id = user.UserId,
                user.Username,
                user.IsActive,
                message = user.IsActive ? $"Đã mở khóa tài khoản '{user.Username}'." : $"Đã khóa tài khoản '{user.Username}'."
            });
        }
    }

    public class CreateUserRequestDto {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
        public string? PhoneNumber { get; set; }
    }

    public class UpdateUserRequestDto {
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
        public string? Password { get; set; }
    }
}
