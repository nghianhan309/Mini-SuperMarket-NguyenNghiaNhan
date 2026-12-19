namespace MiniSupermarket.WinForms {
    partial class FormProductManagement {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.panelTopFilter = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearchBarcode = new System.Windows.Forms.TextBox();
            this.lblFilterCat = new System.Windows.Forms.Label();
            this.cboFilterCategory = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.panelRight = new System.Windows.Forms.Panel();
            this.gbDetail = new System.Windows.Forms.GroupBox();
            this.tlpDetail = new System.Windows.Forms.TableLayoutPanel();
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.nudPrice = new System.Windows.Forms.NumericUpDown();
            this.lblStock = new System.Windows.Forms.Label();
            this.nudStock = new System.Windows.Forms.NumericUpDown();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.tlpButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.panelTopFilter.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.panelRight.SuspendLayout();
            this.gbDetail.SuspendLayout();
            this.tlpDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            this.tlpButtons.SuspendLayout();
            this.SuspendLayout();

            // panelTopFilter
            this.panelTopFilter.BackColor = System.Drawing.Color.White;
            this.panelTopFilter.Controls.Add(this.btnSearch);
            this.panelTopFilter.Controls.Add(this.cboFilterCategory);
            this.panelTopFilter.Controls.Add(this.lblFilterCat);
            this.panelTopFilter.Controls.Add(this.txtSearchBarcode);
            this.panelTopFilter.Controls.Add(this.lblSearch);
            this.panelTopFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopFilter.Height = 58;

            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(14, 19);
            this.lblSearch.Text = "Tìm mã vạch / Tên SP:";

            this.txtSearchBarcode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearchBarcode.Location = new System.Drawing.Point(165, 16);
            this.txtSearchBarcode.Name = "txtSearchBarcode";
            this.txtSearchBarcode.PlaceholderText = "Nhập mã vạch hoặc tên sản phẩm...";
            this.txtSearchBarcode.Size = new System.Drawing.Size(240, 25);

            this.lblFilterCat.AutoSize = true;
            this.lblFilterCat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFilterCat.Location = new System.Drawing.Point(420, 19);
            this.lblFilterCat.Text = "Nhóm hàng:";

            this.cboFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboFilterCategory.Location = new System.Drawing.Point(510, 16);
            this.cboFilterCategory.Name = "cboFilterCategory";
            this.cboFilterCategory.Size = new System.Drawing.Size(230, 24);

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(755, 14);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 30);
            this.btnSearch.Text = "🔍 Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // panelLeft
            this.panelLeft.Controls.Add(this.dgvProducts);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeft.Padding = new System.Windows.Forms.Padding(12, 12, 6, 12);

            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);

            // panelRight
            this.panelRight.Controls.Add(this.gbDetail);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Padding = new System.Windows.Forms.Padding(6, 12, 12, 12);
            this.panelRight.Width = 345;

            this.gbDetail.BackColor = System.Drawing.Color.White;
            this.gbDetail.Controls.Add(this.tlpDetail);
            this.gbDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbDetail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbDetail.Padding = new System.Windows.Forms.Padding(14, 14, 14, 14);
            this.gbDetail.Text = "Thông tin chi tiết Sản phẩm";

            this.tlpDetail.AutoSize = true;
            this.tlpDetail.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpDetail.ColumnCount = 1;
            this.tlpDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDetail.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpDetail.RowCount = 13;

            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblId.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblId.Text = "Mã SP (ID):";

            this.txtId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtId.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtId.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;

            this.lblBarcode.AutoSize = true;
            this.lblBarcode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBarcode.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblBarcode.Text = "Mã vạch (Barcode):";

            this.txtBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBarcode.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.txtBarcode.Name = "txtBarcode";

            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblName.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblName.Text = "Tên sản phẩm:";

            this.txtProductName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtProductName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtProductName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.txtProductName.Name = "txtProductName";

            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPrice.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblPrice.Text = "Đơn giá (VNĐ):";

            this.nudPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudPrice.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudPrice.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.nudPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.nudPrice.Name = "nudPrice";
            this.nudPrice.ThousandsSeparator = true;

            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStock.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblStock.Text = "Số lượng tồn kho:";

            this.nudStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudStock.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudStock.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.nudStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudStock.Name = "nudStock";

            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCategory.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblCategory.Text = "Nhóm hàng:";

            this.cboCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboCategory.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.cboCategory.Name = "cboCategory";

            // 2x2 button grid
            this.tlpButtons.ColumnCount = 2;
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpButtons.Height = 92;
            this.tlpButtons.RowCount = 2;
            this.tlpButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));

            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Text = "+ Thêm mới";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.Black;
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4, 0, 0, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Text = "Cập nhật";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 4, 4, 0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Text = "Xóa SP";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(23, 162, 184);
            this.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Margin = new System.Windows.Forms.Padding(4, 4, 0, 0);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Text = "Làm mới";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            this.tlpButtons.Controls.Add(this.btnAdd, 0, 0);
            this.tlpButtons.Controls.Add(this.btnUpdate, 1, 0);
            this.tlpButtons.Controls.Add(this.btnDelete, 0, 1);
            this.tlpButtons.Controls.Add(this.btnLoad, 1, 1);

            this.tlpDetail.Controls.Add(this.lblId, 0, 0);
            this.tlpDetail.Controls.Add(this.txtId, 0, 1);
            this.tlpDetail.Controls.Add(this.lblBarcode, 0, 2);
            this.tlpDetail.Controls.Add(this.txtBarcode, 0, 3);
            this.tlpDetail.Controls.Add(this.lblName, 0, 4);
            this.tlpDetail.Controls.Add(this.txtProductName, 0, 5);
            this.tlpDetail.Controls.Add(this.lblPrice, 0, 6);
            this.tlpDetail.Controls.Add(this.nudPrice, 0, 7);
            this.tlpDetail.Controls.Add(this.lblStock, 0, 8);
            this.tlpDetail.Controls.Add(this.nudStock, 0, 9);
            this.tlpDetail.Controls.Add(this.lblCategory, 0, 10);
            this.tlpDetail.Controls.Add(this.cboCategory, 0, 11);
            this.tlpDetail.Controls.Add(this.tlpButtons, 0, 12);

            // FormProductManagement
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1050, 660);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelTopFilter);
            this.Name = "FormProductManagement";
            this.Text = "Quản lý Sản phẩm & Kho hàng";
            this.Load += new System.EventHandler(this.FormProductManagement_Load);
            this.panelTopFilter.ResumeLayout(false);
            this.panelTopFilter.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.gbDetail.ResumeLayout(false);
            this.gbDetail.PerformLayout();
            this.tlpDetail.ResumeLayout(false);
            this.tlpDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
            this.tlpButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTopFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearchBarcode;
        private System.Windows.Forms.Label lblFilterCat;
        private System.Windows.Forms.ComboBox cboFilterCategory;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox gbDetail;
        private System.Windows.Forms.TableLayoutPanel tlpDetail;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown nudPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown nudStock;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.TableLayoutPanel tlpButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnLoad;
    }
}
