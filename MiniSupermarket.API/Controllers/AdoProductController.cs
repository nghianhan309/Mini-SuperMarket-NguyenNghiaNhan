/*
 * Ho ten sinh vien: Nguyen Nghia Nhan
 * Ma sinh vien: 2123110146
 * Ngay tao: 26/12/2026
 * Mo ta: Controller ADO.NET thuan - Tra cuu ma vach sieu toc (SqlDataReader) va demo DataTable (Buoi 5 - Tiet 2)
 */
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MiniSupermarket.API.Controllers {
    // DTO tra cuu san pham cho quay POS
    public class ProductLookupDto {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }

    [Route("api/ado-products")]
    [ApiController]
    public class AdoProductController : ControllerBase {
        private readonly IConfiguration _configuration;

        // Constructor tiem IConfiguration de doc chuoi ket noi tu appsettings.json
        public AdoProductController(IConfiguration configuration) {
            _configuration = configuration;
        }

        // =========================================================================
        // THAO TAC 1: TRA CUU THEO MA VACH (CONNECTED MODE - SQLDATAREADER)
        // GET: api/ado-products/barcode/8938501000001
        // =========================================================================
        [HttpGet("barcode/{barcode}")]
        public IActionResult GetProductByBarcode(string barcode) {
            // 1. Kiem tra tinh hop le cua tham so dau vao
            if (string.IsNullOrWhiteSpace(barcode)) {
                return BadRequest(new { message = "Mã vạch không được để trống!" });
            }

            // 2. Lay chuoi ket noi toi SQL Server
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            // 3. Su dung khoi using de dam bao SqlConnection luon duoc dong va giai phong
            using (SqlConnection connection = new SqlConnection(connectionString)) {
                // 4. Cau lenh SELECT co tham so hoa @Barcode chong SQL Injection
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 WHERE Barcode = @Barcode";

                using (SqlCommand command = new SqlCommand(query, connection)) {
                    // 5. Gan gia tri an toan qua SqlParameter
                    command.Parameters.AddWithValue("@Barcode", barcode.Trim());

                    try {
                        // 6. Mo ket noi vat ly toi SQL Server
                        connection.Open();

                        // 7. Khoi tao luong doc nhanh Forward-Only SqlDataReader
                        using (SqlDataReader reader = command.ExecuteReader()) {
                            // 8. Doc ban ghi: reader.Read() tra ve true neu tim thay dong du lieu
                            if (reader.Read()) {
                                var productDto = new ProductLookupDto {
                                    ProductId = Convert.ToInt32(reader["ProductId"]),
                                    Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                    ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                                };

                                // Tra ve ma 200 OK kem du lieu san pham
                                return Ok(productDto);
                            }
                        }
                    } catch (SqlException ex) {
                        // Bat loi neu ket noi CSDL gap su co
                        return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
                    }
                }
            } // Ket thuc using, connection.Close() tu dong duoc thuc thi tai day

            // 9. Neu khong tim thay san pham nao khop ma vach -> Tra ve 404 Not Found
            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
        }

        // =========================================================================
        // THAO TAC 2: TAI DANH SACH LUU DEM (DISCONNECTED MODE - DATATABLE & ADAPTER)
        // GET: api/ado-products/disconnected-cache
        // =========================================================================
        [HttpGet("disconnected-cache")]
        public IActionResult GetProductsDisconnected() {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            // 1. Khoi tao bang ao DataTable tren RAM
            DataTable productTable = new DataTable("CachedProducts");

            try {
                // 2. Mo ket noi va su dung SqlDataAdapter de nap du lieu
                using (SqlConnection connection = new SqlConnection(connectionString)) {
                    string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                     FROM Products
                                     ORDER BY ProductId ASC";

                    using (SqlCommand command = new SqlCommand(query, connection)) {
                        // 3. SqlDataAdapter lam cau noi giua Command va DataTable
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command)) {
                            // 4. Phuong thuc Fill(): Tu dong Open -> Doc vao DataTable -> Tu dong Close
                            adapter.Fill(productTable);
                        }
                    }
                } // Tai day, ket noi CSDL DA DUOC DONG HOAN TOAN!

                // 5. Thao tac doc lap tren bo nho RAM (Khong can ket noi toi SQL Server nua)
                var resultList = new List<ProductLookupDto>();
                foreach (DataRow row in productTable.Rows) {
                    resultList.Add(new ProductLookupDto {
                        ProductId = Convert.ToInt32(row["ProductId"]),
                        Barcode = row["Barcode"].ToString() ?? string.Empty,
                        ProductName = row["ProductName"].ToString() ?? string.Empty,
                        Price = Convert.ToDecimal(row["Price"]),
                        StockQuantity = Convert.ToInt32(row["StockQuantity"])
                    });
                }

                // Tra ve danh sach san pham da duoc luu dem tren RAM
                return Ok(new {
                    totalLoaded = productTable.Rows.Count,
                    cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    data = resultList
                });
            } catch (SqlException ex) {
                return StatusCode(500, new { message = "Lỗi nạp DataTable: " + ex.Message });
            }
        }

        // =========================================================================
        // BAI TAP 2.1: LOC SAN PHAM SAP HET TON KHO (SqlDataReader + @MinStock)
        // GET: api/ado-products/filter-stock?minStock=50
        // =========================================================================
        [HttpGet("filter-stock")]
        public IActionResult FilterLowStock([FromQuery] int minStock = 50) {
            if (minStock < 0) {
                return BadRequest(new { message = "Ngưỡng tồn kho phải >= 0!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            var resultList = new List<ProductLookupDto>();

            using (SqlConnection connection = new SqlConnection(connectionString)) {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 WHERE StockQuantity <= @MinStock
                                 ORDER BY StockQuantity ASC";

                using (SqlCommand cmd = new SqlCommand(query, connection)) {
                    cmd.Parameters.AddWithValue("@MinStock", minStock);

                    try {
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            while (reader.Read()) {
                                resultList.Add(new ProductLookupDto {
                                    ProductId = Convert.ToInt32(reader["ProductId"]),
                                    Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                    ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                                });
                            }
                        }
                    } catch (SqlException ex) {
                        return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
                    }
                }
            }

            return Ok(new {
                threshold = minStock,
                totalWarningProducts = resultList.Count,
                data = resultList
            });
        }

        // =========================================================================
        // BAI TAP 2.2: DEM SO LUONG SAN PHAM THEO TUNG NHOM DANH MUC BANG DATATABLE
        // GET: api/ado-products/count-by-category
        // =========================================================================
        [HttpGet("count-by-category")]
        public IActionResult CountByCategory() {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            DataTable dt = new DataTable("CategoryCounts");

            try {
                using (SqlConnection connection = new SqlConnection(connectionString)) {
                    string query = @"SELECT p.CategoryId, c.CategoryName, COUNT(*) AS Total
                                     FROM Products p
                                     INNER JOIN Categories c ON p.CategoryId = c.CategoryId
                                     GROUP BY p.CategoryId, c.CategoryName
                                     ORDER BY p.CategoryId ASC";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd)) {
                        adapter.Fill(dt);
                    }
                }

                var result = new List<object>();
                foreach (DataRow row in dt.Rows) {
                    result.Add(new {
                        categoryId = Convert.ToInt32(row["CategoryId"]),
                        categoryName = row["CategoryName"].ToString() ?? string.Empty,
                        total = Convert.ToInt32(row["Total"])
                    });
                }

                return Ok(new {
                    totalCategories = result.Count,
                    data = result
                });
            } catch (SqlException ex) {
                return StatusCode(500, new { message = "Lỗi thống kê nhóm hàng: " + ex.Message });
            }
        }
    }
}
