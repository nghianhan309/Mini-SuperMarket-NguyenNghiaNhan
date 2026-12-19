using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers {
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/categories
    [ApiController]
    [Authorize] // Bắt buộc phải có JWT Token hợp lệ
    public class CategoriesController : ControllerBase {
        private readonly SupermarketDbContext _context;

        // Tiêm DbContext thông qua Constructor Injection (EF Core + SQL Server)
        public CategoriesController(SupermarketDbContext context) {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ danh mục từ SQL Server (GET /api/categories)
        [HttpGet]
        public async Task<IActionResult> GetAll() {
            var list = await _context.Categories.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        // 2. READ: Lấy chi tiết 1 danh mục theo ID (GET /api/categories/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) {
                return NotFound(new { message = "Không tìm thấy nhóm hàng trong CSDL!" });
            }
            return Ok(category);
        }

        // 3. SEARCH: Tìm kiếm qua Query String trên SQL Server (GET /api/categories/search?keyword=...)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword) {
            if (string.IsNullOrWhiteSpace(keyword)) {
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
            }

            // EF Core dịch biểu thức LINQ thành câu lệnh SQL LIKE tương ứng
            var result = await _context.Categories
                .AsNoTracking()
                .Where(c => c.CategoryName.Contains(keyword))
                .ToListAsync();
            return Ok(result);
        }

        // 4. CREATE: Thêm mới nhóm hàng vào SQL Server (POST /api/categories - Admin & Warehouse)
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Category newCat) {
            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }

            newCat.CategoryId = 0; // Để SQL Server tự tăng Identity
            _context.Categories.Add(newCat);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newCat.CategoryId }, newCat);
        }

        // 5. UPDATE: Cập nhật nhóm hàng vào SQL Server (PUT /api/categories/{id} - Admin & Warehouse)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Category updateCat) {
            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }

            var cat = await _context.Categories.FindAsync(id);
            if (cat == null) {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
            }

            cat.CategoryName = updateCat.CategoryName;
            cat.Description = updateCat.Description;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Admin và Warehouse được xóa nhóm hàng khỏi SQL Server (DELETE /api/categories/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id) {
            var cat = await _context.Categories.FindAsync(id);
            if (cat == null) {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
            }

            bool hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == id);
            if (hasProducts) {
                return BadRequest(new { message = "Không thể xóa nhóm hàng đang có sản phẩm liên kết!" });
            }

            _context.Categories.Remove(cat);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 7. Kiểm tra quyền Admin (Chỉ tài khoản có Role = Admin mới được gọi)
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard() {
            return Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị cửa hàng Kitchen Express." });
        }

        // 8. Kiểm tra quyền chung cho nhân viên (Cả Admin và Cashier đều gọi được)
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos() {
            return Ok(new { message = "Màn hình POS Thu ngân Kitchen Express sẵn sàng phục vụ bán hàng." });
        }
    }
}
