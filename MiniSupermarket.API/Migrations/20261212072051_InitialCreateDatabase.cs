using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Nồi & Bộ nồi inox", "Nồi inox 304, bộ nồi 3 đáy dùng cho bếp từ và bếp gas" },
                    { 2, "Chảo chống dính", "Chảo đáy từ, chảo sâu lòng phủ đá hoa cương chống dính" },
                    { 3, "Dao kéo & Dụng cụ cắt", "Dao thái, dao chặt, kéo cắt gà, dụng cụ bào gọt rau củ" },
                    { 4, "Nồi chiên không dầu", "Nồi chiên không dầu cơ và điện tử dung tích 4L - 12L" },
                    { 5, "Máy xay & Máy ép", "Máy xay sinh tố, máy xay thịt, máy ép chậm trái cây" },
                    { 6, "Nồi cơm & Nồi áp suất điện", "Nồi cơm điện tử, nồi cơm cao tần, nồi áp suất đa năng" },
                    { 7, "Hộp đựng & Bảo quản thực phẩm", "Hộp thủy tinh chịu nhiệt, hộp nhựa Lock&Lock, hũ gia vị" },
                    { 8, "Chén bát & Đĩa sứ", "Bộ chén cơm, tô canh, đĩa sứ cao cấp Minh Long & gốm Nhật" },
                    { 9, "Ly tách & Bình giữ nhiệt", "Bình giữ nhiệt inox 304, bộ ly thủy tinh, phin pha cà phê" },
                    { 10, "Dụng cụ làm bánh", "Khuôn nướng silicon, cân tiểu ly, phới lồng, máy đánh trứng" },
                    { 11, "Thớt & Kệ úp chén", "Thớt gỗ nghiến, thớt kháng khuẩn, kệ úp chén inox 2 tầng" },
                    { 12, "Bếp điện & Bếp từ", "Bếp từ đơn, bếp hồng ngoại, bếp lẩu nướng điện gia đình" },
                    { 13, "Dụng cụ nấu ăn cầm tay", "Vá canh, sạn gỗ, kẹp gắp thức ăn, rây lọc inox" },
                    { 14, "Ấm đun siêu tốc & Pha trà", "Ấm siêu tốc 2 lớp giữ nhiệt, bình thủy điện, ấm pha trà thủy tinh" },
                    { 15, "Khăn bếp & Vệ sinh nhà bếp", "Khăn lau bếp sợi microfiber, găng tay cách nhiệt, bàn chải cọ nồi" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Quận 1, TP. HCM", "Nguyễn Văn An", "Vàng", "0901122334", 150 },
                    { 2, "Quận 3, TP. HCM", "Trần Thị Bích", "Bạc", "0918877665", 50 },
                    { 3, "Quận Gò Vấp, TP. HCM", "Lê Văn Cường", "Chuẩn", "0983344556", 10 },
                    { 4, "Quận Bình Thạnh, TP. HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "Quận Phú Nhuận, TP. HCM", "Võ Thành Nam", "Bạc", "0909567890", 80 },
                    { 6, "Quận Tân Bình, TP. HCM", "Đặng Thị Mai", "Vàng", "0912345601", 210 },
                    { 7, "TP. Thủ Đức, TP. HCM", "Bùi Minh Đức", "Chuẩn", "0934567802", 35 },
                    { 8, "Quận 7, TP. HCM", "Hoàng Ngọc Lan", "Bạch Kim", "0976543203", 640 },
                    { 9, "Quận 10, TP. HCM", "Đỗ Quang Vinh", "Bạc", "0903456704", 95 },
                    { 10, "Quận 5, TP. HCM", "Ngô Bảo Châu", "Vàng", "0919876505", 180 },
                    { 11, "Quận 4, TP. HCM", "Dương Khánh Linh", "Chuẩn", "0982345606", 25 },
                    { 12, "Quận Tân Phú, TP. HCM", "Phan Gia Khang", "Bạc", "0908765407", 130 },
                    { 13, "Quận Bình Tân, TP. HCM", "Huỳnh Thúy Hằng", "Vàng", "0938123408", 310 },
                    { 14, "Quận 6, TP. HCM", "Trương Quốc Trung", "Chuẩn", "0977112209", 45 },
                    { 15, "Quận 11, TP. HCM", "Lý Ngọc Quỳnh", "Bạch Kim", "0905223310", 720 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "Password", "PhoneNumber", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Nghĩa Nhân", true, "123456", "0901000001", "Admin", "admin" },
                    { 2, "Trần Minh Tuấn", true, "123456", "0901000002", "Cashier", "cashier" },
                    { 3, "Lê Thị Kim Anh", true, "123456", "0901000003", "Cashier", "cashier02" },
                    { 4, "Phạm Quốc Huy", true, "123456", "0901000004", "Cashier", "cashier03" },
                    { 5, "Võ Ngọc Hân", true, "123456", "0901000005", "Cashier", "cashier04" },
                    { 6, "Đặng Gia Bảo", true, "123456", "0901000006", "Cashier", "cashier05" },
                    { 7, "Bùi Thảo Vy", true, "123456", "0901000007", "Cashier", "cashier06" },
                    { 8, "Hoàng Anh Khoa", true, "123456", "0901000008", "Cashier", "cashier07" },
                    { 9, "Đỗ Mỹ Linh", true, "123456", "0901000009", "Cashier", "cashier08" },
                    { 10, "Ngô Thanh Tùng", true, "123456", "0901000010", "Cashier", "cashier09" },
                    { 11, "Dương Bảo Ngọc", true, "123456", "0901000011", "Cashier", "cashier10" },
                    { 12, "Phan Văn Hùng", true, "123456", "0901000012", "Admin", "manager01" },
                    { 13, "Huỳnh Thu Trang", true, "123456", "0901000013", "Admin", "manager02" },
                    { 14, "Trương Hữu Nghĩa", true, "123456", "0901000014", "Cashier", "cashier11" },
                    { 15, "Lý Thanh Trúc", true, "123456", "0901000015", "Cashier", "cashier12" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "PaymentMethod", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Hoàn thành", 1250000m, 2 },
                    { 2, 2, new DateTime(2026, 12, 1, 14, 30, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 840000m, 2 },
                    { 3, 3, new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), "Thẻ", "Hoàn thành", 690000m, 3 },
                    { 4, 4, new DateTime(2026, 12, 2, 16, 45, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Hoàn thành", 2490000m, 4 },
                    { 5, 5, new DateTime(2026, 12, 3, 11, 20, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 980000m, 5 },
                    { 6, 6, new DateTime(2026, 12, 4, 9, 50, 0, 0, DateTimeKind.Unspecified), "Thẻ", "Hoàn thành", 1890000m, 6 },
                    { 7, 7, new DateTime(2026, 12, 4, 15, 10, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 720000m, 7 },
                    { 8, 8, new DateTime(2026, 12, 5, 10, 40, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Hoàn thành", 640000m, 8 },
                    { 9, 9, new DateTime(2026, 12, 6, 13, 25, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 570000m, 9 },
                    { 10, 10, new DateTime(2026, 12, 7, 17, 5, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Hoàn thành", 495000m, 10 },
                    { 11, 11, new DateTime(2026, 12, 8, 9, 30, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 330000m, 11 },
                    { 12, 12, new DateTime(2026, 12, 9, 11, 15, 0, 0, DateTimeKind.Unspecified), "Thẻ", "Hoàn thành", 890000m, 1 },
                    { 13, 13, new DateTime(2026, 12, 10, 14, 50, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 480000m, 14 },
                    { 14, 14, new DateTime(2026, 12, 11, 16, 20, 0, 0, DateTimeKind.Unspecified), "Chuyển khoản", "Hoàn thành", 620000m, 15 },
                    { 15, 15, new DateTime(2026, 12, 12, 8, 45, 0, 0, DateTimeKind.Unspecified), "Tiền mặt", "Hoàn thành", 225000m, 2 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8938501000001", 1, 1250000m, "Bộ 3 nồi inox 304 Sunhouse SHG2503", 25 },
                    { 2, "8938501000002", 2, 420000m, "Chảo chống dính sâu lòng Elmich 28cm", 40 },
                    { 3, "8938501000003", 3, 690000m, "Bộ dao nhà bếp 6 món thép không gỉ Lock&Lock", 30 },
                    { 4, "8938501000004", 4, 2490000m, "Nồi chiên không dầu Philips HD9252 4.1L", 18 },
                    { 5, "8938501000005", 5, 980000m, "Máy xay sinh tố đa năng Panasonic MX-EX1011", 22 },
                    { 6, "8938501000006", 6, 1890000m, "Nồi cơm điện tử Toshiba 1.8L RC-18NTFV", 20 },
                    { 7, "8938501000007", 7, 360000m, "Bộ 4 hộp thủy tinh chịu nhiệt Glasslock", 55 },
                    { 8, "8938501000008", 8, 320000m, "Bộ 10 chén cơm sứ trắng Minh Long Daisy", 45 },
                    { 9, "8938501000009", 9, 285000m, "Bình giữ nhiệt inox 304 Lock&Lock 500ml", 60 },
                    { 10, "8938501000010", 10, 495000m, "Máy đánh trứng cầm tay Bluestone HMB-6333S", 28 },
                    { 11, "8938501000011", 11, 165000m, "Thớt gỗ tre kháng khuẩn kèm rãnh thoát nước", 70 },
                    { 12, "8938501000012", 12, 890000m, "Bếp từ đơn cảm ứng Kangaroo KG15IC1", 24 },
                    { 13, "8938501000013", 13, 240000m, "Bộ 5 dụng cụ nấu ăn silicon chịu nhiệt cao cấp", 50 },
                    { 14, "8938501000014", 14, 310000m, "Ấm đun siêu tốc 2 lớp Inox Sunhouse 1.8L", 38 },
                    { 15, "8938501000015", 15, 75000m, "Bộ 5 khăn lau bếp Microfiber thấm hút nhanh", 100 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, 1250000m },
                    { 2, 2, 2, 2, 420000m },
                    { 3, 3, 3, 1, 690000m },
                    { 4, 4, 4, 1, 2490000m },
                    { 5, 5, 5, 1, 980000m },
                    { 6, 6, 6, 1, 1890000m },
                    { 7, 7, 7, 2, 360000m },
                    { 8, 8, 8, 2, 320000m },
                    { 9, 9, 9, 2, 285000m },
                    { 10, 10, 10, 1, 495000m },
                    { 11, 11, 11, 2, 165000m },
                    { 12, 12, 12, 1, 890000m },
                    { 13, 13, 13, 2, 240000m },
                    { 14, 14, 14, 2, 310000m },
                    { 15, 15, 15, 3, 75000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
