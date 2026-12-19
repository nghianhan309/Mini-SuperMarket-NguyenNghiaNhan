using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniSupermarket.WinForms {
    // Lớp tĩnh lưu trữ phiên làm việc (Token, Tài khoản & Vai trò) dùng chung cho toàn bộ các Form
    public static class SessionManager {
        // Lưu trữ JWT Token nhận từ Server sau khi đăng nhập thành công
        public static string JwtToken { get; set; } = string.Empty;

        // Lưu trữ tên tài khoản đang đăng nhập
        public static string CurrentUsername { get; set; } = string.Empty;

        // Lưu trữ họ tên nhân viên đang đăng nhập
        public static string CurrentFullName { get; set; } = string.Empty;

        // Lưu trữ vai trò người dùng (Admin / Cashier / Warehouse) để phân quyền giao diện
        public static string CurrentRole { get; set; } = string.Empty;

        // Xóa phiên làm việc khi đăng xuất
        public static void Clear() {
            JwtToken = string.Empty;
            CurrentUsername = string.Empty;
            CurrentFullName = string.Empty;
            CurrentRole = string.Empty;
            ApiClientService.ClearAuthorizationHeader();
        }
    }

    // Lớp dịch vụ hỗ trợ gọi API đăng nhập và gọi dữ liệu có gắn kèm Bearer Token
    public static class ApiClientService {
        private static readonly HttpClientHandler _handler = new HttpClientHandler {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        };

        private static readonly HttpClient _client = new HttpClient(_handler) {
            BaseAddress = new Uri("https://localhost:7123/api/") // Đảm bảo số Port khớp với MiniSupermarket.API
        };

        // Thuộc tính Client dùng chung cho tất cả Form con — luôn tự động gắn Bearer Token mới nhất
        public static HttpClient Client {
            get {
                if (!string.IsNullOrEmpty(SessionManager.JwtToken)) {
                    _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
                } else {
                    _client.DefaultRequestHeaders.Authorization = null;
                }
                return _client;
            }
        }

        public static void ClearAuthorizationHeader() {
            _client.DefaultRequestHeaders.Authorization = null;
        }

        // Tạo HttpClient mới có đính kèm Bearer Token bảo mật và bỏ qua lỗi SSL localhost
        public static HttpClient CreateAuthenticatedClient() {
            var handler = new HttpClientHandler {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };
            var client = new HttpClient(handler) {
                BaseAddress = new Uri("https://localhost:7123/api/")
            };
            if (!string.IsNullOrEmpty(SessionManager.JwtToken)) {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        // Hàm gọi API đăng nhập lấy Token
        public static async Task<bool> LoginAsync(string username, string password) {
            var loginObj = new { Username = username, Password = password };
            var response = await _client.PostAsJsonAsync("auth/login", loginObj);
            if (response.IsSuccessStatusCode) {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                SessionManager.CurrentUsername = username;
                if (doc.RootElement.TryGetProperty("fullName", out var fullNameProp)) {
                    SessionManager.CurrentFullName = fullNameProp.GetString() ?? username;
                }
                return true;
            }
            return false;
        }

        // Hàm gọi API lấy dữ liệu có gắn kèm Bearer Token bảo mật
        public static async Task<string> GetDataWithTokenAsync(string endpoint) {
            var response = await Client.GetAsync(endpoint);
            if (response.IsSuccessStatusCode) {
                return await response.Content.ReadAsStringAsync();
            } else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized) {
                throw new Exception("Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            }
            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }
    }
}
