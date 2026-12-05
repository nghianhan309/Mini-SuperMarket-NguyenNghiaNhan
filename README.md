# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Tiến độ thực hành:**  
> - **Buổi 1:** Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)  
> - **Buổi 2:** Bảo mật & Phân quyền JWT (JSON Web Token), Data Annotations Validation & Tích hợp Đăng nhập WinForms

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xác thực JWT Bearer (`AuthController`), kiểm tra hợp lệ dữ liệu bằng Data Annotations và phân quyền theo vai trò (`Admin`, `Cashier`).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) có màn hình đăng nhập (`FormLogin`), quản lý phiên làm việc (`SessionManager`), đính kèm `Bearer Token` trong mọi HTTP Request và phân quyền trực tiếp trên giao diện.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ, Data Annotations
* **Bảo mật:** JWT Authentication (`Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`), Role-Based Authorization (`[Authorize]`, `[Authorize(Roles = "...")]`)
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`, `SessionManager`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`) tích hợp nút **Authorize** (Bearer Token)
* **Môi trường phát triển:** Visual Studio 2022 / 2026

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-NguyenNghiaNhan/
│
├── MiniSupermarket.API/                    # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                     # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                     # Thực thể Khách hàng (có Data Annotations)
│   ├── Controllers/
│   │   ├── AuthController.cs               # API Đăng nhập & cấp phát JWT Token (HS256)
│   │   ├── CategoriesController.cs         # API CRUD, Search & phân quyền Admin/Cashier
│   │   └── CustomersController.cs          # API CRUD, Search, chống trùng SĐT & chỉ Admin được Xóa
│   ├── appsettings.json                    # Cấu hình JwtSettings:Secret
│   └── Program.cs                          # Cấu hình JWT Bearer, Swagger Authorize & Middleware
│
├── MiniSupermarket.WinForms/               # Dự án Frontend Windows Forms
│   ├── SessionManager.cs                   # Lưu trữ JwtToken, CurrentRole & ApiClientService
│   ├── FormLogin.cs                        # Giao diện Đăng nhập hệ thống (JWT)
│   ├── Form1.cs                            # Bảng điều khiển chính & Đăng xuất/Đổi tài khoản
│   ├── FormCategoryManagement.cs           # Quản lý Nhóm hàng (gọi API kèm Bearer Token)
│   ├── FormCustomerManagement.cs           # Quản lý Khách hàng (kèm Token & khóa nút Xóa với Cashier)
│   └── Program.cs                          # Khởi chạy FormLogin đầu tiên
│
└── README.md                               # Tài liệu mô tả dự án
```

---

## 🔐 4. Tài khoản mẫu & Ma trận Phân quyền (Buổi 2)

| Tài khoản | Mật khẩu | Vai trò (`Role`) | Quyền hạn |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền: truy cập `admin-dashboard`, `staff-pos`, CRUD Nhóm hàng và CRUD (bao gồm **Xóa**) Khách hàng |
| `cashier` | `123456` | `Cashier` | Truy cập `staff-pos`, Xem/Tìm/Thêm/Sửa Khách hàng & Nhóm hàng; bị chặn `403 Forbidden` ở `admin-dashboard` và `DELETE /api/customers/{id}` (nút Xóa bị khóa trên WinForms) |

---

## 🚀 5. Hướng dẫn Chạy và Kiểm thử Dự án

### Cách chạy đồng thời cả 2 Project trên Visual Studio
1. Mở tệp `Mini-SuperMarket-NguyenNghiaNhan.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên Solution (trên cùng) → chọn **Configure Startup Projects...** (hoặc **Properties**).
3. Tích chọn **Multiple startup projects** và đặt cột **Action** thành **Start** cho cả 2 project:
   - `MiniSupermarket.API` → **Start**
   - `MiniSupermarket.WinForms` → **Start**
4. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và màn hình đăng nhập WinForms.

> **Lưu ý:** Đảm bảo số cổng (Port) trong `BaseAddress` (`https://localhost:7123/api/`) tại `SessionManager.cs`, `FormLogin.cs`, `FormCategoryManagement.cs` và `FormCustomerManagement.cs` trùng khớp với cổng HTTPS của `MiniSupermarket.API`.

---

## 👨‍💻 6. Tác giả
* **Họ tên sinh viên:** Nguyễn Nghĩa Nhân
* **Mã sinh viên:** 2123110146
* **Lớp học phần:** CCQ2411G
