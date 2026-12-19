# 🍳 HỆ THỐNG THU NGÂN & QUẢN LÝ HÀNG HÓA — KITCHEN EXPRESS (ĐỒ GIA DỤNG NHÀ BẾP)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Đề tài:** Phát triển Ứng dụng Thu ngân và Quản lý Hàng hóa cho Mô hình Bán lẻ — Cửa hàng Đồ gia dụng Nhà bếp **Kitchen Express**  
> **Tiến độ thực hành:**  
> - **Buổi 1 (`Buoi-1`):** Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)  
> - **Buổi 2 (`Buoi-2`):** Bảo mật & Phân quyền JWT, Data Annotations Validation & Tích hợp Đăng nhập WinForms  
> - **Buổi 3 (`Buoi-3`):** Tích hợp **SQL Server** & **EF Core Code-First**, **Migrations**, mô hình **6 bảng × 15 dòng mẫu/bảng**  
> - **Buổi 4 (`Buoi-4`):** Thiết kế **Single-Form Shell (`FormMainShell`)** (Sidebar + Top Header + Dynamic `panelMainContent`), nhúng Form con động (`TopLevel = false`, `Dock = Fill`), **RBAC 3 vai trò (`Admin` / `Cashier` / `Warehouse`)**, hoàn thiện các Form động (`FormPOS`, `FormProductManagement`, `FormUserManagement`, `FormQuickReport`) và **phân quyền hai lớp (Defense-in-Depth)**

---

## 🏗️ 1. Kiến trúc Single-Form Shell (`FormMainShell`) & Phân hệ Nghiệp vụ

Ứng dụng WinForms được thiết kế theo mô hình **đơn khung hiện đại (Single-Form Architecture)** — không mở nhiều cửa sổ rời rạc:
* **`panelSidebar` (Width = 230, Xanh đen `#181E30`):** Chứa logo Kitchen Express POS, 6 nút điều hướng có hiệu ứng `HighlightActiveButton` (`#2964B4`) và nút **Đăng xuất** ở đáy.
* **`panelTopHeader` (Height = 60, Nền trắng):** Hiển thị tiêu đề nghiệp vụ động (`lblTitle`) và thông tin nhân viên/vai trò đang đăng nhập (`lblUserInfo`).
* **`panelMainContent` (`Dock = Fill`):** Vùng nhúng động các Form con (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`):
  1. **`FormPOS.cs`** — Quầy Bán hàng & Thu ngân (quét/nhập mã vạch `Enter`, chọn nhanh SP, tra cứu SĐT tích điểm, tính tiền thừa, thanh toán `F9` lưu hóa đơn & trừ tồn kho SQL Server).
  2. **`FormCategoryManagement.cs`** — Quản lý Danh mục nhóm hàng đồ gia dụng nhà bếp.
  3. **`FormProductManagement.cs`** — Quản lý Sản phẩm & Kho hàng (tìm mã vạch, lọc nhóm hàng, CRUD đồng bộ SQL Server).
  4. **`FormCustomerManagement.cs`** — Quản lý Khách hàng thân thiết & tích điểm.
  5. **`FormQuickReport.cs`** *(Bài tập mở rộng)* — Báo cáo Doanh thu nhanh theo ngày / tất cả ngày với 3 thẻ KPI (`lblTotalOrders`, `lblTotalRevenue`, `lblBestSeller`) và danh sách hóa đơn thực tế từ SQL Server.
  6. **`FormUserManagement.cs`** — Quản trị Tài khoản nhân viên (tạo tài khoản 3 vai trò, đặt lại mật khẩu `123456`, khóa/mở khóa tài khoản).

---

## 🔐 2. Bảng Phân quyền 3 Vai trò (RBAC — Defense-in-Depth)

Hệ thống áp dụng **phân quyền hai lớp**: vừa ẩn nút không được phép trên Sidebar, vừa kiểm tra trực tiếp `SessionManager.CurrentRole` tại cấp sự kiện Action và bảo vệ API Backend bằng `[Authorize(Roles = "...")]`.

| Vai trò (`Role`) | Tài khoản kiểm thử (MK: `123456`) | Màn hình mặc định | Các Form được phép mở | Quyền hạn bị chặn tuyệt đối |
| :--- | :--- | :--- | :--- | :--- |
| **Admin** | `admin01`, `admin02`, `admin_backup`, `supervisor` | `FormCategoryManagement` | Toàn bộ 6 màn hình (`FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement`) | Không bị chặn (Toàn quyền hệ thống) |
| **Cashier** | `cashier01` – `cashier06` | `FormPOS` | `FormPOS`, `FormCustomerManagement` *(khóa nút Xóa)* | Quản lý kho/Sản phẩm, Danh mục, Báo cáo doanh thu, Quản trị tài khoản |
| **Warehouse** | `ware01` – `ware05` | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, Quản lý Khách hàng, Báo cáo doanh thu, Quản trị tài khoản |

---

## 🗄️ 3. Cơ sở Dữ liệu SQL Server (`NguyenNghiaNhan_KitchenExpressDb` — 6 bảng × 15 dòng mẫu)

| STT | Tên bảng SQL Server | Model C# | Số dòng mẫu | API Controller |
| :---: | :--- | :--- | :---: | :--- |
| 1 | `dbo.Users` | `User.cs` | **15** | `AuthController`, `UsersController` |
| 2 | `dbo.Categories` | `Category.cs` | **15** | `CategoriesController` |
| 3 | `dbo.Products` | `Product.cs` | **15** | `ProductsController` |
| 4 | `dbo.Customers` | `Customer.cs` | **15** | `CustomersController` |
| 5 | `dbo.Orders` | `Order.cs` | **15** | `OrdersController` (`checkout`, `quick-report`) |
| 6 | `dbo.OrderDetails` | `OrderDetail.cs` | **15** | `OrdersController` |

---

## 🚀 4. Hướng dẫn Chạy & Kiểm thử
1. Cập nhật CSDL (nếu chạy trên máy mới): mở **Package Manager Console** (chọn `MiniSupermarket.API`) → chạy `Update-Database`.
2. Trên Visual Studio chọn **Multiple startup projects** (`MiniSupermarket.API` → **Start**, `MiniSupermarket.WinForms` → **Start**) và nhấn **F5**.
3. Đăng nhập lần lượt bằng **`admin01`**, **`cashier01`** và **`ware01`** (mật khẩu `123456`) để kiểm chứng Sidebar RBAC, nhúng Form động, thanh toán POS (`8938501000001`), Báo cáo doanh thu (`FormQuickReport`) và Đăng xuất chuyển đổi vai trò mượt mà.

---

## 👨‍💻 5. Tác giả
* **Họ tên sinh viên:** Nguyễn Nghĩa Nhân
* **Mã sinh viên:** 2123110146
* **Lớp học phần:** CCQ2411G
