namespace MiniSupermarket.WinForms {
    partial class FormQuickReport {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpReportDate = new System.Windows.Forms.DateTimePicker();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.btnViewAll = new System.Windows.Forms.Button();
            this.panelKpiContainer = new System.Windows.Forms.TableLayoutPanel();
            this.cardOrders = new System.Windows.Forms.Panel();
            this.lblOrdersCaption = new System.Windows.Forms.Label();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.cardRevenue = new System.Windows.Forms.Panel();
            this.lblRevenueCaption = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.cardBestSeller = new System.Windows.Forms.Panel();
            this.lblBestSellerCaption = new System.Windows.Forms.Label();
            this.lblBestSeller = new System.Windows.Forms.Label();
            this.panelGridWrapper = new System.Windows.Forms.Panel();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.dgvReportOrders = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.panelKpiContainer.SuspendLayout();
            this.cardOrders.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            this.cardBestSeller.SuspendLayout();
            this.panelGridWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportOrders)).BeginInit();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.btnViewAll);
            this.panelTop.Controls.Add(this.btnRunReport);
            this.panelTop.Controls.Add(this.dtpReportDate);
            this.panelTop.Controls.Add(this.lblDate);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 62;
            this.panelTop.Name = "panelTop";

            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDate.Location = new System.Drawing.Point(16, 20);
            this.lblDate.Text = "Chọn ngày báo cáo:";

            this.dtpReportDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpReportDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReportDate.Location = new System.Drawing.Point(165, 17);
            this.dtpReportDate.Name = "dtpReportDate";
            this.dtpReportDate.Size = new System.Drawing.Size(160, 25);

            this.btnRunReport.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.btnRunReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRunReport.FlatAppearance.BorderSize = 0;
            this.btnRunReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRunReport.ForeColor = System.Drawing.Color.White;
            this.btnRunReport.Location = new System.Drawing.Point(340, 15);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Size = new System.Drawing.Size(130, 32);
            this.btnRunReport.Text = "📊 Xem báo cáo";
            this.btnRunReport.UseVisualStyleBackColor = false;
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);

            this.btnViewAll.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnViewAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewAll.FlatAppearance.BorderSize = 0;
            this.btnViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAll.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnViewAll.ForeColor = System.Drawing.Color.White;
            this.btnViewAll.Location = new System.Drawing.Point(482, 15);
            this.btnViewAll.Name = "btnViewAll";
            this.btnViewAll.Size = new System.Drawing.Size(145, 32);
            this.btnViewAll.Text = "📋 Xem tất cả ngày";
            this.btnViewAll.UseVisualStyleBackColor = false;
            this.btnViewAll.Click += new System.EventHandler(this.btnViewAll_Click);

            // panelKpiContainer (3 thẻ KPI màu nổi bật)
            this.panelKpiContainer.ColumnCount = 3;
            this.panelKpiContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.panelKpiContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.panelKpiContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37F));
            this.panelKpiContainer.Controls.Add(this.cardOrders, 0, 0);
            this.panelKpiContainer.Controls.Add(this.cardRevenue, 1, 0);
            this.panelKpiContainer.Controls.Add(this.cardBestSeller, 2, 0);
            this.panelKpiContainer.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelKpiContainer.Height = 145;
            this.panelKpiContainer.Name = "panelKpiContainer";
            this.panelKpiContainer.Padding = new System.Windows.Forms.Padding(12, 12, 12, 6);
            this.panelKpiContainer.RowCount = 1;
            this.panelKpiContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // Card 1: Tổng số hóa đơn
            this.cardOrders.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.cardOrders.Controls.Add(this.lblTotalOrders);
            this.cardOrders.Controls.Add(this.lblOrdersCaption);
            this.cardOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardOrders.Margin = new System.Windows.Forms.Padding(6);
            this.cardOrders.Padding = new System.Windows.Forms.Padding(16);

            this.lblOrdersCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOrdersCaption.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblOrdersCaption.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.lblOrdersCaption.Height = 28;
            this.lblOrdersCaption.Text = "🧾 TỔNG SỐ HÓA ĐƠN";

            this.lblTotalOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalOrders.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalOrders.ForeColor = System.Drawing.Color.White;
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Text = "0 hóa đơn";
            this.lblTotalOrders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // Card 2: Tổng doanh thu
            this.cardRevenue.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.cardRevenue.Controls.Add(this.lblTotalRevenue);
            this.cardRevenue.Controls.Add(this.lblRevenueCaption);
            this.cardRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRevenue.Margin = new System.Windows.Forms.Padding(6);
            this.cardRevenue.Padding = new System.Windows.Forms.Padding(16);

            this.lblRevenueCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRevenueCaption.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRevenueCaption.ForeColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblRevenueCaption.Height = 28;
            this.lblRevenueCaption.Text = "💰 TỔNG DOANH THU";

            this.lblTotalRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.White;
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Text = "0 đ";
            this.lblTotalRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // Card 3: Mặt hàng bán chạy nhất
            this.cardBestSeller.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.cardBestSeller.Controls.Add(this.lblBestSeller);
            this.cardBestSeller.Controls.Add(this.lblBestSellerCaption);
            this.cardBestSeller.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardBestSeller.Margin = new System.Windows.Forms.Padding(6);
            this.cardBestSeller.Padding = new System.Windows.Forms.Padding(16);

            this.lblBestSellerCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBestSellerCaption.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblBestSellerCaption.ForeColor = System.Drawing.Color.FromArgb(254, 243, 199);
            this.lblBestSellerCaption.Height = 28;
            this.lblBestSellerCaption.Text = "🏆 MẶT HÀNG BÁN CHẠY NHẤT";

            this.lblBestSeller.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBestSeller.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblBestSeller.ForeColor = System.Drawing.Color.White;
            this.lblBestSeller.Name = "lblBestSeller";
            this.lblBestSeller.Text = "Chưa có dữ liệu";
            this.lblBestSeller.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // panelGridWrapper
            this.panelGridWrapper.Controls.Add(this.dgvReportOrders);
            this.panelGridWrapper.Controls.Add(this.lblGridTitle);
            this.panelGridWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGridWrapper.Padding = new System.Windows.Forms.Padding(18, 6, 18, 16);

            this.lblGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.lblGridTitle.Height = 30;
            this.lblGridTitle.Text = "Danh sách hóa đơn trong kỳ báo cáo";

            this.dgvReportOrders.AllowUserToAddRows = false;
            this.dgvReportOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvReportOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReportOrders.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvReportOrders.Name = "dgvReportOrders";
            this.dgvReportOrders.ReadOnly = true;
            this.dgvReportOrders.RowHeadersVisible = false;
            this.dgvReportOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // FormQuickReport
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1050, 660);
            this.Controls.Add(this.panelGridWrapper);
            this.Controls.Add(this.panelKpiContainer);
            this.Controls.Add(this.panelTop);
            this.Name = "FormQuickReport";
            this.Text = "Báo cáo Doanh thu nhanh";
            this.Load += new System.EventHandler(this.FormQuickReport_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelKpiContainer.ResumeLayout(false);
            this.cardOrders.ResumeLayout(false);
            this.cardRevenue.ResumeLayout(false);
            this.cardBestSeller.ResumeLayout(false);
            this.panelGridWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportOrders)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpReportDate;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.Button btnViewAll;
        private System.Windows.Forms.TableLayoutPanel panelKpiContainer;
        private System.Windows.Forms.Panel cardOrders;
        private System.Windows.Forms.Label lblOrdersCaption;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Label lblRevenueCaption;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Panel cardBestSeller;
        private System.Windows.Forms.Label lblBestSellerCaption;
        private System.Windows.Forms.Label lblBestSeller;
        private System.Windows.Forms.Panel panelGridWrapper;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.DataGridView dgvReportOrders;
    }
}
