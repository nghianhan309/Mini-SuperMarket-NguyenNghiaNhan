namespace MiniSupermarket.WinForms {
    partial class FormMainShell {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelMenuContainer = new System.Windows.Forms.Panel();
            this.btnUserManage = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnCustomer = new System.Windows.Forms.Button();
            this.btnProduct = new System.Windows.Forms.Button();
            this.btnCategory = new System.Windows.Forms.Button();
            this.btnPOS = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.panelUserFooter = new System.Windows.Forms.Panel();
            this.lblFooterUser = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelTopHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.panelHeaderDivider = new System.Windows.Forms.Panel();
            this.panelMainContent = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            this.panelMenuContainer.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelUserFooter.SuspendLayout();
            this.panelTopHeader.SuspendLayout();
            this.SuspendLayout();

            // panelLogo
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            this.panelLogo.Controls.Add(this.lblLogo);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Height = 68;
            this.panelLogo.Name = "panelLogo";

            // lblLogo
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Text = "🍳 Kitchen Express POS";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Helper styling cho các nút Sidebar (Dock = Top giúp tự co giãn không để khoảng trống khi ẩn nút)
            // btnPOS
            this.btnPOS.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.btnPOS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPOS.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPOS.FlatAppearance.BorderSize = 0;
            this.btnPOS.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(35, 50, 82);
            this.btnPOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPOS.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnPOS.ForeColor = System.Drawing.Color.White;
            this.btnPOS.Height = 48;
            this.btnPOS.Name = "btnPOS";
            this.btnPOS.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnPOS.TabIndex = 0;
            this.btnPOS.Text = "🛒  Bán hàng (POS)";
            this.btnPOS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPOS.UseVisualStyleBackColor = false;
            this.btnPOS.Click += new System.EventHandler(this.btnPOS_Click);

            // btnCategory
            this.btnCategory.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.btnCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCategory.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCategory.FlatAppearance.BorderSize = 0;
            this.btnCategory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(35, 50, 82);
            this.btnCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategory.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCategory.ForeColor = System.Drawing.Color.White;
            this.btnCategory.Height = 48;
            this.btnCategory.Name = "btnCategory";
            this.btnCategory.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnCategory.TabIndex = 1;
            this.btnCategory.Text = "📂  Quản lý Danh mục";
            this.btnCategory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCategory.UseVisualStyleBackColor = false;
            this.btnCategory.Click += new System.EventHandler(this.btnCategory_Click);

            // btnProduct
            this.btnProduct.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.btnProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProduct.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnProduct.FlatAppearance.BorderSize = 0;
            this.btnProduct.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(35, 50, 82);
            this.btnProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProduct.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnProduct.ForeColor = System.Drawing.Color.White;
            this.btnProduct.Height = 48;
            this.btnProduct.Name = "btnProduct";
            this.btnProduct.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnProduct.TabIndex = 2;
            this.btnProduct.Text = "📦  Quản lý Sản phẩm";
            this.btnProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProduct.UseVisualStyleBackColor = false;
            this.btnProduct.Click += new System.EventHandler(this.btnProduct_Click);

            // btnCustomer
            this.btnCustomer.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.btnCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCustomer.FlatAppearance.BorderSize = 0;
            this.btnCustomer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(35, 50, 82);
            this.btnCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomer.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCustomer.ForeColor = System.Drawing.Color.White;
            this.btnCustomer.Height = 48;
            this.btnCustomer.Name = "btnCustomer";
            this.btnCustomer.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnCustomer.TabIndex = 3;
            this.btnCustomer.Text = "👥  Quản lý Khách hàng";
            this.btnCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomer.UseVisualStyleBackColor = false;
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);

            // btnReports
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(35, 50, 82);
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Height = 48;
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnReports.TabIndex = 4;
            this.btnReports.Text = "📊  Báo cáo Doanh thu";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);

            // btnUserManage
            this.btnUserManage.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.btnUserManage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUserManage.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUserManage.FlatAppearance.BorderSize = 0;
            this.btnUserManage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(35, 50, 82);
            this.btnUserManage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserManage.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnUserManage.ForeColor = System.Drawing.Color.White;
            this.btnUserManage.Height = 48;
            this.btnUserManage.Name = "btnUserManage";
            this.btnUserManage.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnUserManage.TabIndex = 5;
            this.btnUserManage.Text = "🛡️  Quản trị Tài khoản";
            this.btnUserManage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUserManage.UseVisualStyleBackColor = false;
            this.btnUserManage.Click += new System.EventHandler(this.btnUserManage_Click);

            // panelMenuContainer (Add theo thứ tự ngược để Dock = Top xếp đúng thứ tự từ trên xuống)
            this.panelMenuContainer.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.panelMenuContainer.Controls.Add(this.btnUserManage);
            this.panelMenuContainer.Controls.Add(this.btnReports);
            this.panelMenuContainer.Controls.Add(this.btnCustomer);
            this.panelMenuContainer.Controls.Add(this.btnProduct);
            this.panelMenuContainer.Controls.Add(this.btnCategory);
            this.panelMenuContainer.Controls.Add(this.btnPOS);
            this.panelMenuContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMenuContainer.Name = "panelMenuContainer";
            this.panelMenuContainer.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);

            // panelUserFooter (Tên nhân viên & nút Đăng xuất)
            this.panelUserFooter.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            this.panelUserFooter.Controls.Add(this.btnLogout);
            this.panelUserFooter.Controls.Add(this.lblFooterUser);
            this.panelUserFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelUserFooter.Height = 92;
            this.panelUserFooter.Name = "panelUserFooter";
            this.panelUserFooter.Padding = new System.Windows.Forms.Padding(12, 8, 12, 10);

            // lblFooterUser
            this.lblFooterUser.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFooterUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFooterUser.ForeColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.lblFooterUser.Height = 32;
            this.lblFooterUser.Name = "lblFooterUser";
            this.lblFooterUser.Text = "👤 Nhân viên";
            this.lblFooterUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Height = 38;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "🚪  Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // panelSidebar
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.panelSidebar.Controls.Add(this.panelMenuContainer);
            this.panelSidebar.Controls.Add(this.panelLogo);
            this.panelSidebar.Controls.Add(this.panelUserFooter);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Width = 230;

            // panelTopHeader
            this.panelTopHeader.BackColor = System.Drawing.Color.White;
            this.panelTopHeader.Controls.Add(this.lblTitle);
            this.panelTopHeader.Controls.Add(this.lblUserInfo);
            this.panelTopHeader.Controls.Add(this.panelHeaderDivider);
            this.panelTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopHeader.Height = 60;
            this.panelTopHeader.Name = "panelTopHeader";

            // panelHeaderDivider
            this.panelHeaderDivider.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.panelHeaderDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelHeaderDivider.Height = 1;
            this.panelHeaderDivider.Name = "panelHeaderDivider";

            // lblTitle
            this.lblTitle.AutoSize = false;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseMnemonic = false;

            // lblUserInfo
            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Padding = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.lblUserInfo.Text = "Xin chào: ...";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // panelMainContent
            this.panelMainContent.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.panelMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMainContent.Name = "panelMainContent";

            // FormMainShell
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 650);
            this.Controls.Add(this.panelMainContent);
            this.Controls.Add(this.panelTopHeader);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new System.Drawing.Size(1024, 620);
            this.Name = "FormMainShell";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Text = "Kitchen Express - Hệ thống Quản lý Bán lẻ & Tồn kho Đồ gia dụng Nhà bếp";
            this.Load += new System.EventHandler(this.FormMainShell_Load);
            this.panelSidebar.ResumeLayout(false);
            this.panelMenuContainer.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelUserFooter.ResumeLayout(false);
            this.panelTopHeader.ResumeLayout(false);
            this.panelTopHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel panelMenuContainer;
        private System.Windows.Forms.Button btnPOS;
        private System.Windows.Forms.Button btnCategory;
        private System.Windows.Forms.Button btnProduct;
        private System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnUserManage;
        private System.Windows.Forms.Panel panelUserFooter;
        private System.Windows.Forms.Label lblFooterUser;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelTopHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Panel panelHeaderDivider;
        private System.Windows.Forms.Panel panelMainContent;
    }
}
