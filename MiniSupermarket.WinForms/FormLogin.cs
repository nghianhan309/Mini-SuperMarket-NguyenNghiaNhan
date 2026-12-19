using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms {
    public partial class FormLogin : Form {
        // Handler bỏ qua lỗi chứng chỉ SSL khi kiểm thử trên localhost
        private static readonly HttpClientHandler _handler = new HttpClientHandler {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        };

        // Khởi tạo HttpClient trỏ đến địa chỉ của Web API Backend
        private static readonly HttpClient _client = new HttpClient(_handler) {
            BaseAddress = new Uri("https://localhost:7123/api/")
        };

        public FormLogin() {
            InitializeComponent();
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object sender, EventArgs e) {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // Kiểm tra ràng buộc cơ bản phía Client
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try {
                // Đóng gói dữ liệu gửi lên endpoint POST /api/auth/login
                var loginData = new { Username = username, Password = password };
                var response = await _client.PostAsJsonAsync("auth/login", loginData);

                if (response.IsSuccessStatusCode) {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);

                    // Trích xuất Token, Role và FullName lưu vào SessionManager
                    SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                    SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                    SessionManager.CurrentUsername = username;
                    SessionManager.CurrentFullName = doc.RootElement.TryGetProperty("fullName", out var fn)
                        ? (fn.GetString() ?? username)
                        : username;

                    MessageBox.Show($"Đăng nhập thành công!\nNhân viên: {SessionManager.CurrentFullName}\nVai trò: {SessionManager.CurrentRole}",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mở Khung điều khiển chính FormMainShell (Single-Form Architecture)
                    using FormMainShell mainShell = new FormMainShell();
                    this.Hide();
                    var result = mainShell.ShowDialog();

                    if (result == DialogResult.Retry) {
                        // Người dùng bấm Đăng xuất -> Xóa phiên và hiện lại màn hình Đăng nhập
                        SessionManager.Clear();
                        txtPass.Clear();
                        txtUser.Clear();
                        txtUser.Focus();
                        this.Show();
                    } else {
                        this.Close(); // Đóng hẳn ứng dụng khi form chính tắt
                    }
                } else {
                    MessageBox.Show("Sai tài khoản, mật khẩu hoặc tài khoản đã bị khóa!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } finally {
                btnLogin.Enabled = true;
            }
        }
    }
}
