using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms {
    public partial class Form1 : Form {
        public Form1() {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) {
            if (!string.IsNullOrEmpty(SessionManager.CurrentRole)) {
                this.Text = $"MiniSupermarket - Bảng điều khiển chính (Quyền: {SessionManager.CurrentRole})";
                lblSubTitle.Text = $"Đăng nhập: {SessionManager.CurrentUsername} | Vai trò: {SessionManager.CurrentRole}";
            }
        }

        private void btnCategories_Click(object sender, EventArgs e) {
            var form = new FormCategoryManagement();
            form.Show();
        }

        private void btnCustomers_Click(object sender, EventArgs e) {
            var form = new FormCustomerManagement();
            form.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e) {
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }
    }
}
