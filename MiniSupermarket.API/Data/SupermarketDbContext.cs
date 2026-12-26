using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data {
    // DbContext đại diện cho phiên làm việc với CSDL SQL Server của hệ thống Kitchen Express
    public class SupermarketDbContext : DbContext {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo đủ 6 bảng cốt lõi của đồ án
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // Cấu hình quan hệ khóa ngoại và dữ liệu mẫu ban đầu (Data Seeding: 15 dòng/bảng)
        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            // Đảm bảo Username và PhoneNumber là duy nhất
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.PhoneNumber)
                .IsUnique();

            // Cấu hình DeleteBehavior tránh lỗi multiple cascade paths trên SQL Server
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Default constraints cho các cột phụ để câu lệnh INSERT thuần ADO.NET của Buổi 5 chạy mượt
            modelBuilder.Entity<Order>().Property(o => o.OrderDate).HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<Order>().Property(o => o.CreatedDate).HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasDefaultValue(0m);
            modelBuilder.Entity<Order>().Property(o => o.FinalAmount).HasDefaultValue(0m);
            modelBuilder.Entity<Order>().Property(o => o.TotalItems).HasDefaultValue(0);
            modelBuilder.Entity<Order>().Property(o => o.RewardPoints).HasDefaultValue(0);
            modelBuilder.Entity<Order>().Property(o => o.PaymentMethod).HasDefaultValue("Tiền mặt");
            modelBuilder.Entity<Order>().Property(o => o.Status).HasDefaultValue("Hoàn thành");
            modelBuilder.Entity<Order>().Property(o => o.OrderCode).HasDefaultValue("");
            modelBuilder.Entity<Order>().Property(o => o.CashierUsername).HasDefaultValue("");
            modelBuilder.Entity<OrderDetail>().Property(od => od.LineTotal).HasDefaultValue(0m);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================================================================
            // 1. BẢNG USERS (15 dòng mẫu phân quyền Admin / Cashier / Warehouse - Buổi 4)
            // =========================================================================
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin01", Password = "123456", FullName = "Nguyễn Quản Trị", Role = "Admin", PhoneNumber = "0901000001", IsActive = true },
                new User { UserId = 2, Username = "admin02", Password = "123456", FullName = "Trần Giám Đốc", Role = "Admin", PhoneNumber = "0901000002", IsActive = true },
                new User { UserId = 3, Username = "cashier01", Password = "123456", FullName = "Lê Thu Ngân", Role = "Cashier", PhoneNumber = "0901000003", IsActive = true },
                new User { UserId = 4, Username = "cashier02", Password = "123456", FullName = "Phạm Bán Hàng", Role = "Cashier", PhoneNumber = "0901000004", IsActive = true },
                new User { UserId = 5, Username = "cashier03", Password = "123456", FullName = "Hoàng Thu Ngân", Role = "Cashier", PhoneNumber = "0901000005", IsActive = true },
                new User { UserId = 6, Username = "cashier04", Password = "123456", FullName = "Vũ Thị Quầy", Role = "Cashier", PhoneNumber = "0901000006", IsActive = true },
                new User { UserId = 7, Username = "cashier05", Password = "123456", FullName = "Đỗ Bán Lẻ", Role = "Cashier", PhoneNumber = "0901000007", IsActive = true },
                new User { UserId = 8, Username = "ware01", Password = "123456", FullName = "Ngô Quản Kho", Role = "Warehouse", PhoneNumber = "0901000008", IsActive = true },
                new User { UserId = 9, Username = "ware02", Password = "123456", FullName = "Bùi Kiểm Kê", Role = "Warehouse", PhoneNumber = "0901000009", IsActive = true },
                new User { UserId = 10, Username = "ware03", Password = "123456", FullName = "Dương Thủ Kho", Role = "Warehouse", PhoneNumber = "0901000010", IsActive = true },
                new User { UserId = 11, Username = "ware04", Password = "123456", FullName = "Lý Nhập Hàng", Role = "Warehouse", PhoneNumber = "0901000011", IsActive = true },
                new User { UserId = 12, Username = "admin_backup", Password = "123456", FullName = "Đặng Hỗ Trợ", Role = "Admin", PhoneNumber = "0901000012", IsActive = true },
                new User { UserId = 13, Username = "cashier06", Password = "123456", FullName = "Hồ Ca Chiều", Role = "Cashier", PhoneNumber = "0901000013", IsActive = true },
                new User { UserId = 14, Username = "ware05", Password = "123456", FullName = "Trương Vận Chuyển", Role = "Warehouse", PhoneNumber = "0901000014", IsActive = true },
                new User { UserId = 15, Username = "supervisor", Password = "123456", FullName = "Mai Giám Sát", Role = "Admin", PhoneNumber = "0901000015", IsActive = true }
            );

            // =========================================================================
            // 2. BẢNG CATEGORIES (15 dòng mẫu - Nhóm Đồ gia dụng Nhà bếp Kitchen Express)
            // =========================================================================
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Nồi & Bộ nồi inox", Description = "Nồi inox 304, bộ nồi 3 đáy dùng cho bếp từ và bếp gas" },
                new Category { CategoryId = 2, CategoryName = "Chảo chống dính", Description = "Chảo đáy từ, chảo sâu lòng phủ đá hoa cương chống dính" },
                new Category { CategoryId = 3, CategoryName = "Dao kéo & Dụng cụ cắt", Description = "Dao thái, dao chặt, kéo cắt gà, dụng cụ bào gọt rau củ" },
                new Category { CategoryId = 4, CategoryName = "Nồi chiên không dầu", Description = "Nồi chiên không dầu cơ và điện tử dung tích 4L - 12L" },
                new Category { CategoryId = 5, CategoryName = "Máy xay & Máy ép", Description = "Máy xay sinh tố, máy xay thịt, máy ép chậm trái cây" },
                new Category { CategoryId = 6, CategoryName = "Nồi cơm & Nồi áp suất điện", Description = "Nồi cơm điện tử, nồi cơm cao tần, nồi áp suất đa năng" },
                new Category { CategoryId = 7, CategoryName = "Hộp đựng & Bảo quản thực phẩm", Description = "Hộp thủy tinh chịu nhiệt, hộp nhựa Lock&Lock, hũ gia vị" },
                new Category { CategoryId = 8, CategoryName = "Chén bát & Đĩa sứ", Description = "Bộ chén cơm, tô canh, đĩa sứ cao cấp Minh Long & gốm Nhật" },
                new Category { CategoryId = 9, CategoryName = "Ly tách & Bình giữ nhiệt", Description = "Bình giữ nhiệt inox 304, bộ ly thủy tinh, phin pha cà phê" },
                new Category { CategoryId = 10, CategoryName = "Dụng cụ làm bánh", Description = "Khuôn nướng silicon, cân tiểu ly, phới lồng, máy đánh trứng" },
                new Category { CategoryId = 11, CategoryName = "Thớt & Kệ úp chén", Description = "Thớt gỗ nghiến, thớt kháng khuẩn, kệ úp chén inox 2 tầng" },
                new Category { CategoryId = 12, CategoryName = "Bếp điện & Bếp từ", Description = "Bếp từ đơn, bếp hồng ngoại, bếp lẩu nướng điện gia đình" },
                new Category { CategoryId = 13, CategoryName = "Dụng cụ nấu ăn cầm tay", Description = "Vá canh, sạn gỗ, kẹp gắp thức ăn, rây lọc inox" },
                new Category { CategoryId = 14, CategoryName = "Ấm đun siêu tốc & Pha trà", Description = "Ấm siêu tốc 2 lớp giữ nhiệt, bình thủy điện, ấm pha trà thủy tinh" },
                new Category { CategoryId = 15, CategoryName = "Khăn bếp & Vệ sinh nhà bếp", Description = "Khăn lau bếp sợi microfiber, găng tay cách nhiệt, bàn chải cọ nồi" }
            );

            // =========================================================================
            // 3. BẢNG PRODUCTS (15 dòng mẫu - Sản phẩm Đồ gia dụng Kitchen Express)
            // =========================================================================
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8938501000001", ProductName = "Bộ 3 nồi inox 304 Sunhouse SHG2503", Price = 1250000m, StockQuantity = 25, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8938501000002", ProductName = "Chảo chống dính sâu lòng Elmich 28cm", Price = 420000m, StockQuantity = 40, CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "8938501000003", ProductName = "Bộ dao nhà bếp 6 món thép không gỉ Lock&Lock", Price = 690000m, StockQuantity = 30, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "8938501000004", ProductName = "Nồi chiên không dầu Philips HD9252 4.1L", Price = 2490000m, StockQuantity = 18, CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "8938501000005", ProductName = "Máy xay sinh tố đa năng Panasonic MX-EX1011", Price = 980000m, StockQuantity = 22, CategoryId = 5 },
                new Product { ProductId = 6, Barcode = "8938501000006", ProductName = "Nồi cơm điện tử Toshiba 1.8L RC-18NTFV", Price = 1890000m, StockQuantity = 20, CategoryId = 6 },
                new Product { ProductId = 7, Barcode = "8938501000007", ProductName = "Bộ 4 hộp thủy tinh chịu nhiệt Glasslock", Price = 360000m, StockQuantity = 55, CategoryId = 7 },
                new Product { ProductId = 8, Barcode = "8938501000008", ProductName = "Bộ 10 chén cơm sứ trắng Minh Long Daisy", Price = 320000m, StockQuantity = 45, CategoryId = 8 },
                new Product { ProductId = 9, Barcode = "8938501000009", ProductName = "Bình giữ nhiệt inox 304 Lock&Lock 500ml", Price = 285000m, StockQuantity = 60, CategoryId = 9 },
                new Product { ProductId = 10, Barcode = "8938501000010", ProductName = "Máy đánh trứng cầm tay Bluestone HMB-6333S", Price = 495000m, StockQuantity = 28, CategoryId = 10 },
                new Product { ProductId = 11, Barcode = "8938501000011", ProductName = "Thớt gỗ tre kháng khuẩn kèm rãnh thoát nước", Price = 165000m, StockQuantity = 70, CategoryId = 11 },
                new Product { ProductId = 12, Barcode = "8938501000012", ProductName = "Bếp từ đơn cảm ứng Kangaroo KG15IC1", Price = 890000m, StockQuantity = 24, CategoryId = 12 },
                new Product { ProductId = 13, Barcode = "8938501000013", ProductName = "Bộ 5 dụng cụ nấu ăn silicon chịu nhiệt cao cấp", Price = 240000m, StockQuantity = 50, CategoryId = 13 },
                new Product { ProductId = 14, Barcode = "8938501000014", ProductName = "Ấm đun siêu tốc 2 lớp Inox Sunhouse 1.8L", Price = 310000m, StockQuantity = 38, CategoryId = 14 },
                new Product { ProductId = 15, Barcode = "8938501000015", ProductName = "Bộ 5 khăn lau bếp Microfiber thấm hút nhanh", Price = 75000m, StockQuantity = 100, CategoryId = 15 }
            );

            // =========================================================================
            // 4. BẢNG CUSTOMERS (15 dòng mẫu - Khách hàng thân thiết Kitchen Express)
            // =========================================================================
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901122334", Address = "125 Lê Lợi, Phường Bến Thành, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị Bích", PhoneNumber = "0918877665", Address = "48 Võ Văn Tần, Phường Xuân Hòa, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn Cường", PhoneNumber = "0983344556", Address = "210 Quang Trung, Phường Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "89 Điện Biên Phủ, Phường Gia Định, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "156 Phan Xích Long, Phường Phú Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" },
                new Customer { CustomerId = 6, CustomerName = "Đặng Thị Mai", PhoneNumber = "0912345601", Address = "312 Cộng Hòa, Phường Tân Bình, TP. HCM", RewardPoints = 210, MembershipRank = "Vàng" },
                new Customer { CustomerId = 7, CustomerName = "Bùi Minh Đức", PhoneNumber = "0934567802", Address = "74 Võ Văn Ngân, Phường Thủ Đức, TP. HCM", RewardPoints = 35, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Hoàng Ngọc Lan", PhoneNumber = "0976543203", Address = "19 Nguyễn Thị Thập, Phường Tân Mỹ, TP. HCM", RewardPoints = 640, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 9, CustomerName = "Đỗ Quang Vinh", PhoneNumber = "0903456704", Address = "425 Đường 3 Tháng 2, Phường Hòa Hưng, TP. HCM", RewardPoints = 95, MembershipRank = "Bạc" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Bảo Châu", PhoneNumber = "0919876505", Address = "108 Nguyễn Trãi, Phường An Đông, TP. HCM", RewardPoints = 180, MembershipRank = "Vàng" },
                new Customer { CustomerId = 11, CustomerName = "Dương Khánh Linh", PhoneNumber = "0982345606", Address = "63 Hoàng Diệu, Phường Xóm Chiếu, TP. HCM", RewardPoints = 25, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 12, CustomerName = "Phan Gia Khang", PhoneNumber = "0908765407", Address = "278 Lũy Bán Bích, Phường Tân Phú, TP. HCM", RewardPoints = 130, MembershipRank = "Bạc" },
                new Customer { CustomerId = 13, CustomerName = "Huỳnh Thúy Hằng", PhoneNumber = "0938123408", Address = "514 Tên Lửa, Phường Bình Trị Đông, TP. HCM", RewardPoints = 310, MembershipRank = "Vàng" },
                new Customer { CustomerId = 14, CustomerName = "Trương Quốc Trung", PhoneNumber = "0977112209", Address = "92 Hậu Giang, Phường Bình Tiên, TP. HCM", RewardPoints = 45, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 15, CustomerName = "Lý Ngọc Quỳnh", PhoneNumber = "0905223310", Address = "184 Lạc Long Quân, Phường Hòa Bình, TP. HCM", RewardPoints = 720, MembershipRank = "Bạch Kim" }
            );

            // =========================================================================
            // 5. BẢNG ORDERS (15 dòng mẫu phân bổ cho đủ 5 nhân viên thu ngân cashier01..cashier05)
            // =========================================================================
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD-20261201-01", CreatedDate = new DateTime(2026, 12, 1, 9, 15, 0), OrderDate = new DateTime(2026, 12, 1, 9, 15, 0), CashierUsername = "cashier01", TotalItems = 1, FinalAmount = 1250000m, TotalAmount = 1250000m, RewardPoints = 125, PaymentMethod = "Chuyển khoản", Status = "Hoàn thành", UserId = 3, CustomerId = 1 },
                new Order { OrderId = 2, OrderCode = "HD-20261201-02", CreatedDate = new DateTime(2026, 12, 1, 14, 30, 0), OrderDate = new DateTime(2026, 12, 1, 14, 30, 0), CashierUsername = "cashier02", TotalItems = 2, FinalAmount = 840000m, TotalAmount = 840000m, RewardPoints = 84, PaymentMethod = "Tiền mặt", Status = "Hoàn thành", UserId = 4, CustomerId = 2 },
                new Order { OrderId = 3, OrderCode = "HD-20261202-01", CreatedDate = new DateTime(2026, 12, 2, 10, 0, 0), OrderDate = new DateTime(2026, 12, 2, 10, 0, 0), CashierUsername = "cashier03", TotalItems = 1, FinalAmount = 690000m, TotalAmount = 690000m, RewardPoints = 69, PaymentMethod = "Thẻ", Status = "Hoàn thành", UserId = 5, CustomerId = 3 },
                new Order { OrderId = 4, OrderCode = "HD-20261202-02", CreatedDate = new DateTime(2026, 12, 2, 16, 45, 0), OrderDate = new DateTime(2026, 12, 2, 16, 45, 0), CashierUsername = "cashier04", TotalItems = 1, FinalAmount = 2490000m, TotalAmount = 2490000m, RewardPoints = 249, PaymentMethod = "Chuyển khoản", Status = "Hoàn thành", UserId = 6, CustomerId = 4 },
                new Order { OrderId = 5, OrderCode = "HD-20261203-01", CreatedDate = new DateTime(2026, 12, 3, 11, 20, 0), OrderDate = new DateTime(2026, 12, 3, 11, 20, 0), CashierUsername = "cashier05", TotalItems = 1, FinalAmount = 980000m, TotalAmount = 980000m, RewardPoints = 98, PaymentMethod = "Tiền mặt", Status = "Hoàn thành", UserId = 7, CustomerId = 5 },
                new Order { OrderId = 6, OrderCode = "HD-20261204-01", CreatedDate = new DateTime(2026, 12, 4, 9, 50, 0), OrderDate = new DateTime(2026, 12, 4, 9, 50, 0), CashierUsername = "cashier01", TotalItems = 1, FinalAmount = 1890000m, TotalAmount = 1890000m, RewardPoints = 189, PaymentMethod = "Thẻ", Status = "Hoàn thành", UserId = 3, CustomerId = 6 },
                new Order { OrderId = 7, OrderCode = "HD-20261204-02", CreatedDate = new DateTime(2026, 12, 4, 15, 10, 0), OrderDate = new DateTime(2026, 12, 4, 15, 10, 0), CashierUsername = "cashier02", TotalItems = 2, FinalAmount = 720000m, TotalAmount = 720000m, RewardPoints = 72, PaymentMethod = "Tiền mặt", Status = "Hoàn thành", UserId = 4, CustomerId = 7 },
                new Order { OrderId = 8, OrderCode = "HD-20261205-01", CreatedDate = new DateTime(2026, 12, 5, 10, 40, 0), OrderDate = new DateTime(2026, 12, 5, 10, 40, 0), CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 640000m, TotalAmount = 640000m, RewardPoints = 64, PaymentMethod = "Chuyển khoản", Status = "Hoàn thành", UserId = 5, CustomerId = 8 },
                new Order { OrderId = 9, OrderCode = "HD-20261206-01", CreatedDate = new DateTime(2026, 12, 6, 13, 25, 0), OrderDate = new DateTime(2026, 12, 6, 13, 25, 0), CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 570000m, TotalAmount = 570000m, RewardPoints = 57, PaymentMethod = "Tiền mặt", Status = "Hoàn thành", UserId = 6, CustomerId = 9 },
                new Order { OrderId = 10, OrderCode = "HD-20261207-01", CreatedDate = new DateTime(2026, 12, 7, 17, 5, 0), OrderDate = new DateTime(2026, 12, 7, 17, 5, 0), CashierUsername = "cashier05", TotalItems = 1, FinalAmount = 495000m, TotalAmount = 495000m, RewardPoints = 49, PaymentMethod = "Chuyển khoản", Status = "Hoàn thành", UserId = 7, CustomerId = 10 },
                new Order { OrderId = 11, OrderCode = "HD-20261208-01", CreatedDate = new DateTime(2026, 12, 8, 9, 30, 0), OrderDate = new DateTime(2026, 12, 8, 9, 30, 0), CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 330000m, TotalAmount = 330000m, RewardPoints = 33, PaymentMethod = "Tiền mặt", Status = "Hoàn thành", UserId = 3, CustomerId = 11 },
                new Order { OrderId = 12, OrderCode = "HD-20261209-01", CreatedDate = new DateTime(2026, 12, 9, 11, 15, 0), OrderDate = new DateTime(2026, 12, 9, 11, 15, 0), CashierUsername = "cashier02", TotalItems = 1, FinalAmount = 890000m, TotalAmount = 890000m, RewardPoints = 89, PaymentMethod = "Thẻ", Status = "Hoàn thành", UserId = 4, CustomerId = 12 },
                new Order { OrderId = 13, OrderCode = "HD-20261210-01", CreatedDate = new DateTime(2026, 12, 10, 14, 50, 0), OrderDate = new DateTime(2026, 12, 10, 14, 50, 0), CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 480000m, TotalAmount = 480000m, RewardPoints = 48, PaymentMethod = "Tiền mặt", Status = "Hoàn thành", UserId = 5, CustomerId = 13 },
                new Order { OrderId = 14, OrderCode = "HD-20261211-01", CreatedDate = new DateTime(2026, 12, 11, 16, 20, 0), OrderDate = new DateTime(2026, 12, 11, 16, 20, 0), CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 620000m, TotalAmount = 620000m, RewardPoints = 62, PaymentMethod = "Chuyển khoản", Status = "Hoàn thành", UserId = 6, CustomerId = 14 },
                new Order { OrderId = 15, OrderCode = "HD-20261212-01", CreatedDate = new DateTime(2026, 12, 12, 8, 45, 0), OrderDate = new DateTime(2026, 12, 12, 8, 45, 0), CashierUsername = "cashier05", TotalItems = 3, FinalAmount = 225000m, TotalAmount = 225000m, RewardPoints = 22, PaymentMethod = "Tiền mặt", Status = "Hoàn thành", UserId = 7, CustomerId = 15 }
            );

            // =========================================================================
            // 6. BẢNG ORDERDETAILS (15 dòng mẫu - Chi tiết hóa đơn có LineTotal khớp Orders)
            // =========================================================================
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 1250000m, LineTotal = 1250000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 2, UnitPrice = 420000m, LineTotal = 840000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 1, UnitPrice = 690000m, LineTotal = 690000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 1, UnitPrice = 2490000m, LineTotal = 2490000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 1, UnitPrice = 980000m, LineTotal = 980000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 1, UnitPrice = 1890000m, LineTotal = 1890000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 2, UnitPrice = 360000m, LineTotal = 720000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 2, UnitPrice = 320000m, LineTotal = 640000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 2, UnitPrice = 285000m, LineTotal = 570000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 1, UnitPrice = 495000m, LineTotal = 495000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 2, UnitPrice = 165000m, LineTotal = 330000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 1, UnitPrice = 890000m, LineTotal = 890000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 2, UnitPrice = 240000m, LineTotal = 480000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 2, UnitPrice = 310000m, LineTotal = 620000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 3, UnitPrice = 75000m, LineTotal = 225000m }
            );
        }
    }
}
