# 🍳 HỆ THỐNG THU NGÂN & QUẢN LÝ HÀNG HÓA — KITCHEN EXPRESS (ĐỒ GIA DỤNG NHÀ BẾP)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Đề tài:** Phát triển Ứng dụng Thu ngân và Quản lý Hàng hóa cho Mô hình Bán lẻ — Cửa hàng Đồ gia dụng Nhà bếp **Kitchen Express**  
> **Tiến độ thực hành:**  
> - **Buổi 1 (`Buoi-1`):** Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)  
> - **Buổi 2 (`Buoi-2`):** Bảo mật & Phân quyền JWT (`Admin`/`Cashier`), Data Annotations Validation & Tích hợp Đăng nhập WinForms  
> - **Buổi 3 (`Buoi-3`):** Tích hợp **SQL Server** & **Entity Framework Core Code-First**, **Migrations**, mô hình chuẩn **6 bảng** với **15 dòng dữ liệu mẫu/bảng** (tổng 90 bản ghi) đúng nghiệp vụ *Kitchen Express* và tái cấu trúc Controllers bất đồng bộ (`async/await`)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server - Database)
* **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API (.NET 8.0) sử dụng **Entity Framework Core 8 (Code-First)** kết nối **Microsoft SQL Server**, xác thực **JWT Bearer**, kiểm tra hợp lệ bằng **Data Annotations** và phân quyền theo vai trò (`Admin`, `Cashier`).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) gồm màn hình đăng nhập (`FormLogin`), bảng điều khiển chính (`Form1`), quản lý nhóm hàng (`FormCategoryManagement`) và quản lý khách hàng (`FormCustomerManagement`) đồng bộ bền vững với SQL Server qua Web API.
* **Cơ sở dữ liệu SQL Server (`NguyenNghiaNhan_KitchenExpressDb`):** Mô hình 6 bảng quan hệ hoàn chỉnh được sinh tự động bằng EF Core Migrations.

---

## 🗄️ 2. Sơ đồ 6 Bảng Cơ sở Dữ liệu SQL Server (15 dòng dữ liệu mẫu / bảng)

| STT | Tên bảng SQL Server | Model C# | Số dòng mẫu | Mô tả nghiệp vụ Kitchen Express |
| :---: | :--- | :--- | :---: | :--- |
| 1 | `dbo.Users` | `User.cs` | **15** | Tài khoản nhân viên quản lý & thu ngân (`admin / 123456`, `cashier / 123456`, ...) |
| 2 | `dbo.Categories` | `Category.cs` | **15** | 15 nhóm đồ gia dụng nhà bếp (Nồi inox, Chảo chống dính, Dao kéo, Nồi chiên không dầu, ...) |
| 3 | `dbo.Products` | `Product.cs` | **15** | 15 sản phẩm đồ gia dụng nhà bếp có mã vạch (`Barcode`), giá bán, tồn kho, khóa ngoại `CategoryId` |
| 4 | `dbo.Customers` | `Customer.cs` | **15** | 15 khách hàng thân thiết kèm SĐT duy nhất (`^0\d{9}$`), điểm tích lũy, hạng thẻ |
| 5 | `dbo.Orders` | `Order.cs` | **15** | 15 hóa đơn bán lẻ tại quầy liên kết `UserId` và `CustomerId` |
| 6 | `dbo.OrderDetails` | `OrderDetail.cs` | **15** | 15 chi tiết hóa đơn liên kết `OrderId` và `ProductId` khớp tổng tiền hóa đơn |

---

## 🛠️ 3. Công nghệ & Gói NuGet Sử dụng
* **Framework:** .NET 8.0 (ASP.NET Core Web API & Windows Forms)
* **CSDL & ORM:** Microsoft SQL Server 2022, `Microsoft.EntityFrameworkCore.SqlServer (8.0.11)`, `Microsoft.EntityFrameworkCore.Tools (8.0.11)`, `Microsoft.EntityFrameworkCore.Design (8.0.11)`
* **Bảo mật:** `Microsoft.AspNetCore.Authentication.JwtBearer (8.0.11)`, `System.IdentityModel.Tokens.Jwt`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`) tích hợp nút **Authorize** (Bearer Token) & SQL Server Management Studio (SSMS)

---

## 📂 4. Cấu trúc Solution
```text
Mini-SuperMarket-NguyenNghiaNhan/
│
├── MiniSupermarket.API/                    # Dự án Backend Web API (.NET 8)
│   ├── Data/
│   │   └── SupermarketDbContext.cs         # DbContext 6 bảng + Data Seeding 15 dòng/bảng
│   ├── Migrations/                         # Các file EF Core Migrations tự sinh bảng SQL Server
│   ├── Models/
│   │   ├── User.cs                         # Bảng Users
│   │   ├── Category.cs                     # Bảng Categories (1-N Products)
│   │   ├── Product.cs                      # Bảng Products
│   │   ├── Customer.cs                     # Bảng Customers (Data Annotations + Unique Phone)
│   │   ├── Order.cs                        # Bảng Orders
│   │   └── OrderDetail.cs                  # Bảng OrderDetails
│   ├── Controllers/
│   │   ├── AuthController.cs               # Đăng nhập truy vấn bảng Users & cấp JWT Token
│   │   ├── CategoriesController.cs         # API CRUD/Search EF Core async + Phân quyền
│   │   └── CustomersController.cs          # API CRUD/Search EF Core async + Chống trùng SĐT + Chỉ Admin Xóa
│   ├── appsettings.json                    # ConnectionStrings (NguyenNghiaNhan_KitchenExpressDb) & JwtSettings
│   └── Program.cs                          # Đăng ký DbContext, JWT Bearer, Swagger Authorize
│
├── MiniSupermarket.WinForms/               # Dự án Frontend Windows Forms (.NET 8)
│   ├── SessionManager.cs                   # Lưu trữ JwtToken, CurrentRole & ApiClientService
│   ├── FormLogin.cs                        # Giao diện Đăng nhập JWT
│   ├── Form1.cs                            # Bảng điều khiển chính Kitchen Express & Đăng xuất
│   ├── FormCategoryManagement.cs           # Quản lý Nhóm hàng (Token + Khóa nút Xóa với Cashier)
│   ├── FormCustomerManagement.cs           # Quản lý Khách hàng (Token + Khóa nút Xóa với Cashier)
│   └── Program.cs                          # Khởi chạy FormLogin đầu tiên
│
└── README.md                               # Tài liệu mô tả dự án
```

---

## 🔐 5. Tài khoản mẫu & Phân quyền

| Tài khoản | Mật khẩu | Vai trò (`Role`) | Quyền hạn |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền quản trị: truy cập `admin-dashboard`, `staff-pos`, CRUD (bao gồm **Xóa**) Nhóm hàng & Khách hàng |
| `cashier` | `123456` | `Cashier` | Truy cập `staff-pos`, Xem/Tìm/Thêm/Sửa Nhóm hàng & Khách hàng; bị chặn `403 Forbidden` khi Xóa (nút Xóa bị khóa trên WinForms) |

---

## 🚀 6. Hướng dẫn Khởi tạo CSDL & Chạy Dự án

1. **Tạo CSDL SQL Server bằng EF Core Migrations (nếu chạy trên máy mới):**
   - Kiểm tra chuỗi kết nối `DefaultConnection` trong `MiniSupermarket.API/appsettings.json`.
   - Mở **Package Manager Console** (chọn Default project: `MiniSupermarket.API`) và chạy:
     ```powershell
     Update-Database
     ```
   - Mở **SQL Server Management Studio (SSMS)** kết nối `localhost` → kiểm tra Database **`NguyenNghiaNhan_KitchenExpressDb`** với đủ **6 bảng** và **15 dòng dữ liệu mẫu** mỗi bảng.

2. **Chạy đồng thời API & WinForms trên Visual Studio:**
   - Nhấp chuột phải Solution → **Configure Startup Projects...** → chọn **Multiple startup projects** → đặt **Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
   - Nhấn **F5** để mở đồng thời Swagger UI (`https://localhost:7123/swagger`) và ứng dụng WinForms Kitchen Express.

---

## 👨‍💻 7. Tác giả
* **Họ tên sinh viên:** Nguyễn Nghĩa Nhân
* **Mã sinh viên:** 2123110146
* **Lớp học phần:** CCQ2411G
