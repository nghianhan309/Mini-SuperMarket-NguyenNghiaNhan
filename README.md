# 🍳 HỆ THỐNG THU NGÂN & QUẢN LÝ HÀNG HÓA — KITCHEN EXPRESS (ĐỒ GIA DỤNG NHÀ BẾP)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Đề tài:** Phát triển Ứng dụng Thu ngân và Quản lý Hàng hóa cho Mô hình Bán lẻ — Cửa hàng Đồ gia dụng Nhà bếp **Kitchen Express**  
> **Tiến độ thực hành:**  
> - **Buổi 1 (`Buoi-1`):** Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)  
> - **Buổi 2 (`Buoi-2`):** Bảo mật & Phân quyền JWT, Data Annotations Validation & Tích hợp Đăng nhập WinForms  
> - **Buổi 3 (`Buoi-3`):** Tích hợp **SQL Server** & **EF Core Code-First**, **Migrations**, mô hình **6 bảng × 15 dòng mẫu/bảng**  
> - **Buổi 4 (`Buoi-4`):** Thiết kế **Single-Form Shell (`FormMainShell`)** & **RBAC 3 vai trò (`Admin` / `Cashier` / `Warehouse`)**, các Form động (`FormPOS`, `FormProductManagement`, `FormUserManagement`, `FormQuickReport`)  
> - **Buổi 5 (`Buoi-5`):** **ADO.NET Nâng cao (`Microsoft.Data.SqlClient`)**, `SqlDataReader` (Connected), `DataTable`/`SqlDataAdapter` (Disconnected), **Stored Procedures**, và **Giao dịch POS Checkout & Hủy đơn hàng chuẩn ACID với `SqlTransaction`**

---

## ⚡ 1. Tổng hợp các Thành phần Buổi 5 (ADO.NET, Stored Procedure & ACID Transaction)

### Tiết 1 & Tiết 4: Project Console `Lab05_Tiet1_AdoNet`
* `Exercises/Bai1_DemSanPham_Scalar.cs`: Đếm tổng sản phẩm bằng `ExecuteScalar()` và `using (SqlConnection)`.
* `Exercises/Bai2_CapNhatTonKho_NonQuery.cs`: Cập nhật tồn kho bằng `ExecuteNonQuery()` + `SqlParameter` (`SqlDbType.Int`) chống SQL Injection.
* `Exercises/Bai3_DocDanhSach_DataReader.cs`: Đọc bảng sản phẩm tốc độ cao bằng `SqlDataReader` (Forward-Only, Read-Only) xử lý `DBNull.Value`.
* `Exercises/Bai4_MoPhongTransaction_Rollback.cs`: Mô phỏng trừ tồn kho SP 1 rồi gây lỗi hết hàng giả lập để kiểm chứng `transaction.Rollback()`.

### Tiết 2: `AdoProductController` (`api/ado-products`)
* `GET /api/ado-products/barcode/{barcode}` — Tra cứu mã vạch siêu tốc bằng `SqlDataReader` (Connected Mode) + `@Barcode`.
* `GET /api/ado-products/disconnected-cache` — Tải danh sách đệm vào RAM bằng `DataTable` & `SqlDataAdapter.Fill()` (Disconnected Mode).
* `GET /api/ado-products/filter-stock?minStock=50` *(Bài tập 2.1)* — Cảnh báo sản phẩm sắp hết tồn kho (`SqlDataReader`).
* `GET /api/ado-products/count-by-category` *(Bài tập 2.2)* — Thống kê số lượng sản phẩm theo từng nhóm hàng bằng `DataTable`.

### Tiết 3: Stored Procedures & `ReportsController` (`api/reports`)
Script SQL lưu tại `MiniSupermarket.API/SqlScripts/Buoi5_StoredProcedures.sql` và đã thực thi trực tiếp trên `NguyenNghiaNhan_KitchenExpressDb`:
* `sp_GetRevenueByCashier` → `GET /api/reports/revenue-by-cashier` (Thống kê doanh thu theo 5 nhân viên thu ngân: `cashier01`–`cashier05`).
* `sp_GetRevenueByDateRange` *(Bài tập 3.1)* → `GET /api/reports/revenue-by-date-range?fromDate=...&toDate=...` (Thống kê theo khoảng ngày).
* `sp_GetTop5SellingProducts` *(Bài tập 3.2)* → `GET /api/reports/top-selling-products` (Top 5 mặt hàng Kitchen Express bán chạy nhất).

### Tiết 5: `CheckoutController` (`api/checkout`) — Giao dịch đa bảng chuẩn ACID (`SqlTransaction`)
* `POST /api/checkout`: Bọc 4 bước liên hoàn trong **1 `SqlTransaction`**:
  1. `INSERT INTO Orders ... OUTPUT INSERTED.OrderId` (`ExecuteScalar()`)
  2. Kiểm tra tồn kho thực tế — nếu thiếu hàng lập tức ném `InvalidOperationException` kích hoạt **`Rollback()`** (trả `400 BadRequest`, không sinh rác!)
  3. `INSERT INTO OrderDetails` & `UPDATE Products SET StockQuantity = StockQuantity - @Qty`
  4. `UPDATE Customers SET RewardPoints = RewardPoints + @Points` (1 điểm / 10.000đ) → **`Commit()`** (`200 OK`).
* `DELETE /api/checkout/cancel/{orderId}` *(Bài tập mở rộng)*: Hủy hóa đơn bán lẻ trong `SqlTransaction`, tự động **hoàn trả tồn kho**, **khấu trừ điểm thưởng**, xóa `OrderDetails` rồi xóa `Orders`.

---

## 📂 2. Cấu trúc Solution
```text
Mini-SuperMarket-NguyenNghiaNhan/
│
├── Lab05_Tiet1_AdoNet/                     # Console App (.NET 8) thực hành ADO.NET Tiết 1 & Tiết 4
│   ├── Exercises/
│   │   ├── Bai1_DemSanPham_Scalar.cs
│   │   ├── Bai2_CapNhatTonKho_NonQuery.cs
│   │   ├── Bai3_DocDanhSach_DataReader.cs
│   │   └── Bai4_MoPhongTransaction_Rollback.cs
│   └── Program.cs
│
├── MiniSupermarket.API/                    # Backend Web API (.NET 8 — EF Core + ADO.NET)
│   ├── Controllers/
│   │   ├── AdoProductController.cs         # Tiết 2: Barcode (SqlDataReader) & DataTable Cache
│   │   ├── ReportsController.cs            # Tiết 3: Stored Procedures báo cáo doanh thu
│   │   ├── CheckoutController.cs           # Tiết 5: POS Checkout & Cancel Order (SqlTransaction)
│   │   ├── AuthController.cs               # JWT Authentication
│   │   ├── CategoriesController.cs         # CRUD Danh mục
│   │   ├── ProductsController.cs           # CRUD Sản phẩm
│   │   ├── CustomersController.cs          # CRUD Khách hàng
│   │   ├── OrdersController.cs             # POS WinForms & QuickReport
│   │   └── UsersController.cs              # Quản trị 15 tài khoản RBAC
│   ├── Data/SupermarketDbContext.cs        # 6 bảng × 15 dòng mẫu Kitchen Express
│   ├── Migrations/                         # EF Core Migrations (đến Buổi 5)
│   ├── Models/                             # 6 Entities + CashierRevenueDto + CheckoutDtos
│   └── SqlScripts/Buoi5_StoredProcedures.sql
│
├── MiniSupermarket.WinForms/               # Frontend WinForms (.NET 8 — Single-Form Shell RBAC)
│   ├── FormLogin.cs / FormMainShell.cs / SessionManager.cs
│   ├── FormPOS.cs / FormCategoryManagement.cs / FormProductManagement.cs
│   ├── FormCustomerManagement.cs / FormQuickReport.cs / FormUserManagement.cs
│
└── README.md
```

---

## 🚀 3. Hướng dẫn Chạy & Kiểm thử
1. **Cơ sở dữ liệu SQL Server (`NguyenNghiaNhan_KitchenExpressDb`):**
   - Chạy `Update-Database` (Package Manager Console) và chạy file `MiniSupermarket.API/SqlScripts/Buoi5_StoredProcedures.sql` trên SSMS.
2. **Test Console Tiết 1 & 4:** Đặt `Lab05_Tiet1_AdoNet` chạy thử (hoặc chạy `dotnet run --project Lab05_Tiet1_AdoNet`) để demo Bài 1, 2, 3 và Bài 4 (Rollback).
3. **Test Web API Buổi 5 trên Swagger UI (`https://localhost:7123/swagger`):**
   - `GET /api/ado-products/barcode/8938501000001` (`200 OK`) và `9999999999999` (`404 NotFound`).
   - `GET /api/ado-products/disconnected-cache`, `filter-stock`, `count-by-category`.
   - `GET /api/reports/revenue-by-cashier` (đủ 5 thu ngân `cashier01`–`cashier05`), `revenue-by-date-range`, `top-selling-products`.
   - `POST /api/checkout` (Kịch bản 1: mua hợp lệ `200 OK` Commit; Kịch bản 2: mua `999` vượt tồn kho `400 BadRequest` Rollback sạch sẽ).
   - `DELETE /api/checkout/cancel/{orderId}` (Hủy đơn hàng hoàn trả tồn kho & điểm thưởng).

---

## 👨‍💻 4. Tác giả
* **Họ tên sinh viên:** Nguyễn Nghĩa Nhân
* **Mã sinh viên:** 2123110146
* **Lớp học phần:** CCQ2411G
