using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddBuoi5AdoNetOrderColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_UserId",
                table: "Orders");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Orders",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmount",
                table: "Orders",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Orders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Hoàn thành",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PaymentMethod",
                table: "Orders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Tiền mặt",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTime>(
                name: "OrderDate",
                table: "Orders",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "CashierUsername",
                table: "Orders",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Orders",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<decimal>(
                name: "FinalAmount",
                table: "Orders",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "OrderCode",
                table: "Orders",
                type: "varchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "RewardPoints",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalItems",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "LineTotal",
                table: "OrderDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1,
                column: "LineTotal",
                value: 1250000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                column: "LineTotal",
                value: 840000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                column: "LineTotal",
                value: 690000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                column: "LineTotal",
                value: 2490000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                column: "LineTotal",
                value: 980000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                column: "LineTotal",
                value: 1890000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                column: "LineTotal",
                value: 720000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                column: "LineTotal",
                value: 640000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                column: "LineTotal",
                value: 570000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                column: "LineTotal",
                value: 495000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                column: "LineTotal",
                value: 330000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                column: "LineTotal",
                value: 890000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                column: "LineTotal",
                value: 480000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                column: "LineTotal",
                value: 620000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                column: "LineTotal",
                value: 225000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier01", new DateTime(2026, 12, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 1250000m, "HD-20261201-01", 125, 1, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier02", new DateTime(2026, 12, 1, 14, 30, 0, 0, DateTimeKind.Unspecified), 840000m, "HD-20261201-02", 84, 2, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier03", new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), 690000m, "HD-20261202-01", 69, 1, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier04", new DateTime(2026, 12, 2, 16, 45, 0, 0, DateTimeKind.Unspecified), 2490000m, "HD-20261202-02", 249, 1, 6 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier05", new DateTime(2026, 12, 3, 11, 20, 0, 0, DateTimeKind.Unspecified), 980000m, "HD-20261203-01", 98, 1, 7 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier01", new DateTime(2026, 12, 4, 9, 50, 0, 0, DateTimeKind.Unspecified), 1890000m, "HD-20261204-01", 189, 1, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier02", new DateTime(2026, 12, 4, 15, 10, 0, 0, DateTimeKind.Unspecified), 720000m, "HD-20261204-02", 72, 2, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier03", new DateTime(2026, 12, 5, 10, 40, 0, 0, DateTimeKind.Unspecified), 640000m, "HD-20261205-01", 64, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier04", new DateTime(2026, 12, 6, 13, 25, 0, 0, DateTimeKind.Unspecified), 570000m, "HD-20261206-01", 57, 2, 6 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier05", new DateTime(2026, 12, 7, 17, 5, 0, 0, DateTimeKind.Unspecified), 495000m, "HD-20261207-01", 49, 1, 7 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier01", new DateTime(2026, 12, 8, 9, 30, 0, 0, DateTimeKind.Unspecified), 330000m, "HD-20261208-01", 33, 2, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier02", new DateTime(2026, 12, 9, 11, 15, 0, 0, DateTimeKind.Unspecified), 890000m, "HD-20261209-01", 89, 1, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier03", new DateTime(2026, 12, 10, 14, 50, 0, 0, DateTimeKind.Unspecified), 480000m, "HD-20261210-01", 48, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier04", new DateTime(2026, 12, 11, 16, 20, 0, 0, DateTimeKind.Unspecified), 620000m, "HD-20261211-01", 62, 2, 6 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                columns: new[] { "CashierUsername", "CreatedDate", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier05", new DateTime(2026, 12, 12, 8, 45, 0, 0, DateTimeKind.Unspecified), 225000m, "HD-20261212-01", 22, 3, 7 });

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Users_UserId",
                table: "Orders",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_UserId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CashierUsername",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "FinalAmount",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "OrderCode",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "RewardPoints",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "TotalItems",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "LineTotal",
                table: "OrderDetails");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmount",
                table: "Orders",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Orders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Hoàn thành");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentMethod",
                table: "Orders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Tiền mặt");

            migrationBuilder.AlterColumn<DateTime>(
                name: "OrderDate",
                table: "Orders",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                column: "UserId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                column: "UserId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                column: "UserId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                column: "UserId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                column: "UserId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                column: "UserId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                column: "UserId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                column: "UserId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                column: "UserId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                column: "UserId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                column: "UserId",
                value: 11);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                column: "UserId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                column: "UserId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                column: "UserId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                column: "UserId",
                value: 2);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Users_UserId",
                table: "Orders",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
