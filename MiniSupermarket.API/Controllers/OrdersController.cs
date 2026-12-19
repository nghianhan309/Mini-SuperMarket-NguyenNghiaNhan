using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers {
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/orders
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context) {
            _context = context;
        }

        // 1. CHECKOUT: Thanh toán hóa đơn tại quầy POS (Admin & Cashier)
        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request) {
            if (request.Items == null || request.Items.Count == 0) {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }

            var cashierUsername = !string.IsNullOrWhiteSpace(request.CashierUsername)
                ? request.CashierUsername
                : User.Identity?.Name ?? "admin01";

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == cashierUsername);
            if (user == null) {
                return BadRequest(new { message = "Không tìm thấy tài khoản nhân viên thu ngân!" });
            }

            Customer? customer = null;
            if (!string.IsNullOrWhiteSpace(request.CustomerPhone)) {
                customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.PhoneNumber == request.CustomerPhone.Trim());
            }

            decimal totalAmount = 0;
            var orderDetails = new List<OrderDetail>();

            foreach (var item in request.Items) {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null) {
                    return BadRequest(new { message = $"Không tìm thấy sản phẩm ID = {item.ProductId}!" });
                }
                if (item.Quantity <= 0) {
                    return BadRequest(new { message = $"Số lượng sản phẩm '{product.ProductName}' không hợp lệ!" });
                }
                if (product.StockQuantity < item.Quantity) {
                    return BadRequest(new { message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!" });
                }

                decimal unitPrice = item.UnitPrice > 0 ? item.UnitPrice : product.Price;
                totalAmount += unitPrice * item.Quantity;

                // Trừ tồn kho thực tế trong SQL Server
                product.StockQuantity -= item.Quantity;

                orderDetails.Add(new OrderDetail {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice
                });
            }

            var order = new Order {
                OrderDate = DateTime.Now,
                TotalAmount = totalAmount,
                PaymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "Tiền mặt" : request.PaymentMethod,
                Status = "Hoàn thành",
                UserId = user.UserId,
                CustomerId = customer?.CustomerId,
                OrderDetails = orderDetails
            };

            // Cộng điểm tích lũy cho khách hàng thân thiết (1 điểm / 10.000đ)
            if (customer != null) {
                int addedPoints = (int)(totalAmount / 10000m);
                customer.RewardPoints += addedPoints;
                customer.MembershipRank = customer.RewardPoints switch {
                    >= 500 => "Bạch Kim",
                    >= 150 => "Vàng",
                    >= 50 => "Bạc",
                    _ => "Chuẩn"
                };
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new {
                success = true,
                orderId = order.OrderId,
                totalAmount = order.TotalAmount,
                customerName = customer?.CustomerName ?? "Khách vãng lai",
                message = "Thanh toán thành công và đã lưu hóa đơn vào SQL Server!"
            });
        }

        // 2. QUICK REPORT: Báo cáo Doanh thu nhanh (Chỉ Admin)
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date = null) {
            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails!)
                    .ThenInclude(od => od.Product)
                .AsQueryable();

            if (date.HasValue) {
                var targetDate = date.Value.Date;
                var nextDate = targetDate.AddDays(1);
                query = query.Where(o => o.OrderDate >= targetDate && o.OrderDate < nextDate);
            }

            var orders = await query.OrderByDescending(o => o.OrderDate).ToListAsync();

            int totalOrders = orders.Count;
            decimal totalRevenue = orders.Sum(o => o.TotalAmount);

            var bestSellerGroup = orders
                .SelectMany(o => o.OrderDetails ?? Enumerable.Empty<OrderDetail>())
                .GroupBy(od => od.Product != null ? od.Product.ProductName : $"SP #{od.ProductId}")
                .Select(g => new {
                    ProductName = g.Key,
                    TotalQty = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalQty)
                .FirstOrDefault();

            string bestSeller = bestSellerGroup != null
                ? $"{bestSellerGroup.ProductName} ({bestSellerGroup.TotalQty} SP)"
                : "Chưa có dữ liệu bán hàng";

            var orderSummaries = orders.Select(o => new {
                o.OrderId,
                o.OrderDate,
                Cashier = o.User != null ? o.User.FullName : string.Empty,
                Customer = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                o.PaymentMethod,
                o.TotalAmount,
                o.Status
            }).ToList();

            return Ok(new {
                totalOrders,
                totalRevenue,
                bestSeller,
                orders = orderSummaries
            });
        }
    }

    public class CheckoutRequestDto {
        public string CashierUsername { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public string? PaymentMethod { get; set; }
        public List<CheckoutItemDto> Items { get; set; } = new();
    }

    public class CheckoutItemDto {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
