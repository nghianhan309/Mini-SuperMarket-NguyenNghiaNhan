using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers {
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/products
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context) {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ danh sách sản phẩm kèm tên nhóm hàng (GET /api/products)
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? keyword = null, [FromQuery] int? categoryId = null) {
            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword)) {
                query = query.Where(p => p.Barcode.Contains(keyword) || p.ProductName.Contains(keyword));
            }

            if (categoryId.HasValue && categoryId.Value > 0) {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var list = await query
                .OrderBy(p => p.ProductId)
                .Select(p => new {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .ToListAsync();

            return Ok(list);
        }

        // 2. READ: Lấy chi tiết sản phẩm theo ID (GET /api/products/{id})
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id) {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.ProductId == id)
                .Select(p => new {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .FirstOrDefaultAsync();

            if (product == null) {
                return NotFound(new { message = "Không tìm thấy sản phẩm trong CSDL!" });
            }
            return Ok(product);
        }

        // 3. BARCODE: Tra cứu sản phẩm theo mã vạch cho quầy POS (GET /api/products/barcode/{barcode})
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode) {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.Barcode == barcode)
                .Select(p => new {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .FirstOrDefaultAsync();

            if (product == null) {
                return NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" });
            }
            return Ok(product);
        }

        // 4. CREATE: Thêm mới sản phẩm (Admin & Warehouse)
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product newProduct) {
            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }

            bool barcodeExists = await _context.Products.AnyAsync(p => p.Barcode == newProduct.Barcode);
            if (barcodeExists) {
                return Conflict(new { message = "Mã vạch sản phẩm này đã tồn tại!" });
            }

            bool categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == newProduct.CategoryId);
            if (!categoryExists) {
                return BadRequest(new { message = "Nhóm hàng không hợp lệ!" });
            }

            newProduct.ProductId = 0;
            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
        }

        // 5. UPDATE: Cập nhật sản phẩm (Admin & Warehouse)
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updateProduct) {
            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null) {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần cập nhật!" });
            }

            bool barcodeUsed = await _context.Products.AnyAsync(p => p.Barcode == updateProduct.Barcode && p.ProductId != id);
            if (barcodeUsed) {
                return Conflict(new { message = "Mã vạch này đã thuộc về sản phẩm khác!" });
            }

            product.Barcode = updateProduct.Barcode;
            product.ProductName = updateProduct.ProductName;
            product.Price = updateProduct.Price;
            product.StockQuantity = updateProduct.StockQuantity;
            product.CategoryId = updateProduct.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Xóa sản phẩm (Admin & Warehouse)
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id) {
            var product = await _context.Products.FindAsync(id);
            if (product == null) {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            bool hasOrderDetails = await _context.OrderDetails.AnyAsync(od => od.ProductId == id);
            if (hasOrderDetails) {
                return BadRequest(new { message = "Không thể xóa sản phẩm đã có trong lịch sử hóa đơn!" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
