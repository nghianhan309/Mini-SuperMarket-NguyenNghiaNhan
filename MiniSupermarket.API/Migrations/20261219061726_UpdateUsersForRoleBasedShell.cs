using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUsersForRoleBasedShell : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Nguyễn Quản Trị", "admin01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Trần Giám Đốc", "Admin", "admin02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Lê Thu Ngân", "cashier01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Phạm Bán Hàng", "cashier02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Hoàng Thu Ngân", "cashier03" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Vũ Thị Quầy", "cashier04" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Đỗ Bán Lẻ", "cashier05" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Ngô Quản Kho", "Warehouse", "ware01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Bùi Kiểm Kê", "Warehouse", "ware02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Dương Thủ Kho", "Warehouse", "ware03" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Lý Nhập Hàng", "Warehouse", "ware04" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Đặng Hỗ Trợ", "admin_backup" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Hồ Ca Chiều", "Cashier", "cashier06" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Trương Vận Chuyển", "Warehouse", "ware05" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Mai Giám Sát", "Admin", "supervisor" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Nguyễn Nghĩa Nhân", "admin" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Trần Minh Tuấn", "Cashier", "cashier" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Lê Thị Kim Anh", "cashier02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Phạm Quốc Huy", "cashier03" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Võ Ngọc Hân", "cashier04" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Đặng Gia Bảo", "cashier05" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Bùi Thảo Vy", "cashier06" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Hoàng Anh Khoa", "Cashier", "cashier07" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Đỗ Mỹ Linh", "Cashier", "cashier08" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Ngô Thanh Tùng", "Cashier", "cashier09" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Dương Bảo Ngọc", "Cashier", "cashier10" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Phan Văn Hùng", "manager01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Huỳnh Thu Trang", "Admin", "manager02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Trương Hữu Nghĩa", "Cashier", "cashier11" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Lý Thanh Trúc", "Cashier", "cashier12" });
        }
    }
}
