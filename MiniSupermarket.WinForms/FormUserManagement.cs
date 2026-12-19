using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms {
    public partial class FormUserManagement : Form {
        private int _selectedUserId = 0;

        public FormUserManagement() {
            InitializeComponent();
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;
            SetupUsersGrid();
        }

        private void SetupUsersGrid() {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", HeaderText = "ID", Width = 55 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Username", DataPropertyName = "Username", HeaderText = "Tên đăng nhập", Width = 140 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "FullName", DataPropertyName = "FullName", HeaderText = "Họ và tên nhân viên", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Role", DataPropertyName = "Role", HeaderText = "Vai trò", Width = 110 });
            dgvUsers.Columns.Add(new DataGridViewCheckBoxColumn { Name = "IsActive", DataPropertyName = "IsActive", HeaderText = "Hoạt động", Width = 95 });
        }

        private async void FormUserManagement_Load(object sender, EventArgs e) {
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync() {
            try {
                var users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
                dgvUsers.DataSource = users;
            } catch (Exception ex) {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex >= 0) {
                var row = dgvUsers.Rows[e.RowIndex];
                _selectedUserId = Convert.ToInt32(row.Cells["Id"].Value ?? 0);
                txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? string.Empty;
                txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
                string role = row.Cells["Role"].Value?.ToString() ?? "Cashier";
                int idx = cboRole.Items.IndexOf(role);
                if (idx >= 0) cboRole.SelectedIndex = idx;
            }
        }

        private async void btnAddUser_Click(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text)) {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };

            try {
                var res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
                if (res.IsSuccessStatusCode) {
                    MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtFullName.Clear();
                } else {
                    MessageBox.Show("Tên đăng nhập đã tồn tại hoặc dữ liệu không hợp lệ!", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi khi tạo tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdateUser_Click(object sender, EventArgs e) {
            if (_selectedUserId <= 0) {
                MessageBox.Show("Vui lòng chọn một tài khoản trên danh sách để cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var updateData = new {
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier",
                Password = txtPassword.Text.Trim()
            };

            try {
                var res = await ApiClientService.Client.PutAsJsonAsync($"users/{_selectedUserId}", updateData);
                if (res.IsSuccessStatusCode) {
                    MessageBox.Show($"Đã lưu thay đổi! Tài khoản '{txtUsername.Text}' hiện có vai trò: {updateData.Role}.",
                        "Cập nhật thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPassword.Clear();
                    await LoadUsersAsync();
                } else {
                    var err = await res.Content.ReadAsStringAsync();
                    MessageBox.Show($"Cập nhật thất bại! (HTTP {(int)res.StatusCode})\n{err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi khi cập nhật tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnResetPassword_Click(object sender, EventArgs e) {
            if (_selectedUserId <= 0) {
                MessageBox.Show("Vui lòng chọn một tài khoản trên danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Đặt lại mật khẩu tài khoản '{txtUsername.Text}' về mặc định (123456)?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                try {
                    var res = await ApiClientService.Client.PutAsync($"users/{_selectedUserId}/reset-password", null);
                    if (res.IsSuccessStatusCode) {
                        MessageBox.Show($"Đã đặt lại mật khẩu tài khoản '{txtUsername.Text}' về 123456!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    } else {
                        MessageBox.Show("Đặt lại mật khẩu thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                } catch (Exception ex) {
                    MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnToggleLock_Click(object sender, EventArgs e) {
            if (_selectedUserId <= 0) {
                MessageBox.Show("Vui lòng chọn một tài khoản trên danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try {
                var res = await ApiClientService.Client.PutAsync($"users/{_selectedUserId}/toggle-lock", null);
                if (res.IsSuccessStatusCode) {
                    MessageBox.Show($"Đã cập nhật trạng thái hoạt động cho tài khoản '{txtUsername.Text}'!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                } else {
                    var err = await res.Content.ReadAsStringAsync();
                    MessageBox.Show($"Không thể thay đổi trạng thái!\n{err}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e) {
            await LoadUsersAsync();
        }
    }

    public class UserDto {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
