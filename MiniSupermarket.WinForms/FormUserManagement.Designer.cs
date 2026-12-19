namespace MiniSupermarket.WinForms {
    partial class FormUserManagement {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.panelLeft = new System.Windows.Forms.Panel();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.panelRight = new System.Windows.Forms.Panel();
            this.gbAccount = new System.Windows.Forms.GroupBox();
            this.tlpAccount = new System.Windows.Forms.TableLayoutPanel();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnUpdateUser = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.btnToggleLock = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.panelRight.SuspendLayout();
            this.gbAccount.SuspendLayout();
            this.tlpAccount.SuspendLayout();
            this.SuspendLayout();

            // panelLeft (Danh sách tài khoản)
            this.panelLeft.Controls.Add(this.dgvUsers);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeft.Padding = new System.Windows.Forms.Padding(12, 12, 6, 12);

            // dgvUsers
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellClick);

            // panelRight (Khung chi tiết bên phải - cố định 350px, không bao giờ lệch phải)
            this.panelRight.Controls.Add(this.gbAccount);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Padding = new System.Windows.Forms.Padding(6, 12, 12, 12);
            this.panelRight.Width = 350;

            // gbAccount
            this.gbAccount.BackColor = System.Drawing.Color.White;
            this.gbAccount.Controls.Add(this.tlpAccount);
            this.gbAccount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbAccount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbAccount.Name = "gbAccount";
            this.gbAccount.Padding = new System.Windows.Forms.Padding(14, 14, 14, 14);
            this.gbAccount.Text = "Thông tin Tài khoản && Phân quyền";

            // tlpAccount (1 cột 100% - căn đều hoàn hảo cả 2 mép ở mọi DPI)
            this.tlpAccount.ColumnCount = 1;
            this.tlpAccount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAccount.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpAccount.AutoSize = true;
            this.tlpAccount.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpAccount.RowCount = 13;

            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUsername.Margin = new System.Windows.Forms.Padding(0, 4, 0, 2);
            this.lblUsername.Text = "Tên đăng nhập (Username):";

            this.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtUsername.Name = "txtUsername";

            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFullName.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblFullName.Text = "Họ và tên nhân viên:";

            this.txtFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFullName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtFullName.Name = "txtFullName";

            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblPassword.Text = "Mật khẩu (tạo mới / đổi MK):";

            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Bỏ trống nếu chỉ đổi vai trò...";
            this.txtPassword.UseSystemPasswordChar = true;

            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRole.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblRole.Text = "Vai trò phân quyền (Role):";

            this.cboRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboRole.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.cboRole.Name = "cboRole";

            this.btnAddUser.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnAddUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddUser.FlatAppearance.BorderSize = 0;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddUser.ForeColor = System.Drawing.Color.White;
            this.btnAddUser.Height = 38;
            this.btnAddUser.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Text = "+ Tạo tài khoản mới";
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);

            this.btnUpdateUser.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.btnUpdateUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUpdateUser.FlatAppearance.BorderSize = 0;
            this.btnUpdateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdateUser.ForeColor = System.Drawing.Color.White;
            this.btnUpdateUser.Height = 38;
            this.btnUpdateUser.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnUpdateUser.Name = "btnUpdateUser";
            this.btnUpdateUser.Text = "💾 Lưu thay đổi / Đổi vai trò";
            this.btnUpdateUser.UseVisualStyleBackColor = false;
            this.btnUpdateUser.Click += new System.EventHandler(this.btnUpdateUser_Click);

            this.btnResetPassword.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnResetPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnResetPassword.FlatAppearance.BorderSize = 0;
            this.btnResetPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnResetPassword.ForeColor = System.Drawing.Color.Black;
            this.btnResetPassword.Height = 38;
            this.btnResetPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Text = "🔑 Đặt lại mật khẩu (123456)";
            this.btnResetPassword.UseVisualStyleBackColor = false;
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);

            this.btnToggleLock.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnToggleLock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleLock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnToggleLock.FlatAppearance.BorderSize = 0;
            this.btnToggleLock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleLock.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnToggleLock.ForeColor = System.Drawing.Color.White;
            this.btnToggleLock.Height = 38;
            this.btnToggleLock.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnToggleLock.Name = "btnToggleLock";
            this.btnToggleLock.Text = "🔒 Khóa / Mở khóa tài khoản";
            this.btnToggleLock.UseVisualStyleBackColor = false;
            this.btnToggleLock.Click += new System.EventHandler(this.btnToggleLock_Click);

            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(23, 162, 184);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Height = 36;
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Text = "🔄 Tải lại danh sách";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.tlpAccount.Controls.Add(this.lblUsername, 0, 0);
            this.tlpAccount.Controls.Add(this.txtUsername, 0, 1);
            this.tlpAccount.Controls.Add(this.lblFullName, 0, 2);
            this.tlpAccount.Controls.Add(this.txtFullName, 0, 3);
            this.tlpAccount.Controls.Add(this.lblPassword, 0, 4);
            this.tlpAccount.Controls.Add(this.txtPassword, 0, 5);
            this.tlpAccount.Controls.Add(this.lblRole, 0, 6);
            this.tlpAccount.Controls.Add(this.cboRole, 0, 7);
            this.tlpAccount.Controls.Add(this.btnAddUser, 0, 8);
            this.tlpAccount.Controls.Add(this.btnUpdateUser, 0, 9);
            this.tlpAccount.Controls.Add(this.btnResetPassword, 0, 10);
            this.tlpAccount.Controls.Add(this.btnToggleLock, 0, 11);
            this.tlpAccount.Controls.Add(this.btnRefresh, 0, 12);

            // FormUserManagement
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1050, 660);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelRight);
            this.Name = "FormUserManagement";
            this.Text = "Quản trị Tài khoản & Phân quyền";
            this.Load += new System.EventHandler(this.FormUserManagement_Load);
            this.panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.gbAccount.ResumeLayout(false);
            this.gbAccount.PerformLayout();
            this.tlpAccount.ResumeLayout(false);
            this.tlpAccount.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox gbAccount;
        private System.Windows.Forms.TableLayoutPanel tlpAccount;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnUpdateUser;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Button btnToggleLock;
        private System.Windows.Forms.Button btnRefresh;
    }
}
