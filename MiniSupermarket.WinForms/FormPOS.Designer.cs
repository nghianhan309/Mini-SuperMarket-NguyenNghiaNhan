namespace MiniSupermarket.WinForms {
    partial class FormPOS {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.panelBarcodeBar = new System.Windows.Forms.Panel();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblQuickPick = new System.Windows.Forms.Label();
            this.cboQuickProduct = new System.Windows.Forms.ComboBox();
            this.btnAddQuickProduct = new System.Windows.Forms.Button();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.gbCustomer = new System.Windows.Forms.GroupBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtCustomerPhone = new System.Windows.Forms.TextBox();
            this.btnFindCustomer = new System.Windows.Forms.Button();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.gbPayment = new System.Windows.Forms.GroupBox();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblCashTitle = new System.Windows.Forms.Label();
            this.txtCashReceived = new System.Windows.Forms.TextBox();
            this.lblChangeTitle = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.btnClearCart = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.panelBarcodeBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.gbCustomer.SuspendLayout();
            this.gbPayment.SuspendLayout();
            this.SuspendLayout();

            // splitMain (Trái 65% giỏ hàng - Phải 35% thanh toán)
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Name = "splitMain";
            this.splitMain.Size = new System.Drawing.Size(1050, 660);
            this.splitMain.SplitterDistance = 680;
            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(12);
            this.splitMain.Panel2.Padding = new System.Windows.Forms.Padding(8, 12, 12, 12);

            // panelBarcodeBar
            this.panelBarcodeBar.BackColor = System.Drawing.Color.White;
            this.panelBarcodeBar.Controls.Add(this.btnAddQuickProduct);
            this.panelBarcodeBar.Controls.Add(this.cboQuickProduct);
            this.panelBarcodeBar.Controls.Add(this.lblQuickPick);
            this.panelBarcodeBar.Controls.Add(this.txtBarcode);
            this.panelBarcodeBar.Controls.Add(this.lblBarcode);
            this.panelBarcodeBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBarcodeBar.Height = 96;
            this.panelBarcodeBar.Name = "panelBarcodeBar";

            // lblBarcode
            this.lblBarcode.AutoSize = true;
            this.lblBarcode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBarcode.Location = new System.Drawing.Point(12, 14);
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.Text = "Quét mã vạch (Enter):";

            // txtBarcode
            this.txtBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtBarcode.Location = new System.Drawing.Point(165, 10);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.PlaceholderText = "Nhập mã vạch VD: 8938501000001 rồi nhấn Enter...";
            this.txtBarcode.Size = new System.Drawing.Size(478, 27);
            this.txtBarcode.TabIndex = 0;
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);

            // lblQuickPick
            this.lblQuickPick.AutoSize = true;
            this.lblQuickPick.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblQuickPick.Location = new System.Drawing.Point(12, 56);
            this.lblQuickPick.Name = "lblQuickPick";
            this.lblQuickPick.Text = "Hoặc chọn nhanh SP:";

            // cboQuickProduct
            this.cboQuickProduct.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cboQuickProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboQuickProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboQuickProduct.Location = new System.Drawing.Point(165, 52);
            this.cboQuickProduct.Name = "cboQuickProduct";
            this.cboQuickProduct.Size = new System.Drawing.Size(372, 24);
            this.cboQuickProduct.TabIndex = 1;

            // btnAddQuickProduct
            this.btnAddQuickProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddQuickProduct.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.btnAddQuickProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddQuickProduct.FlatAppearance.BorderSize = 0;
            this.btnAddQuickProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddQuickProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddQuickProduct.ForeColor = System.Drawing.Color.White;
            this.btnAddQuickProduct.Location = new System.Drawing.Point(545, 50);
            this.btnAddQuickProduct.Name = "btnAddQuickProduct";
            this.btnAddQuickProduct.Size = new System.Drawing.Size(98, 28);
            this.btnAddQuickProduct.TabIndex = 2;
            this.btnAddQuickProduct.Text = "+ Thêm giỏ";
            this.btnAddQuickProduct.UseVisualStyleBackColor = false;
            this.btnAddQuickProduct.Click += new System.EventHandler(this.btnAddQuickProduct_Click);

            // dgvCart
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.splitMain.Panel1.Controls.Add(this.dgvCart);
            this.splitMain.Panel1.Controls.Add(this.panelBarcodeBar);

            // gbCustomer (Phải trên)
            this.gbCustomer.BackColor = System.Drawing.Color.White;
            this.gbCustomer.Controls.Add(this.lblCustomerName);
            this.gbCustomer.Controls.Add(this.btnFindCustomer);
            this.gbCustomer.Controls.Add(this.txtCustomerPhone);
            this.gbCustomer.Controls.Add(this.lblPhone);
            this.gbCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbCustomer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbCustomer.Height = 135;
            this.gbCustomer.Name = "gbCustomer";
            this.gbCustomer.Text = "Thông tin Khách hàng thân thiết";

            // lblPhone
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhone.Location = new System.Drawing.Point(14, 30);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "SĐT tích điểm:";

            // txtCustomerPhone
            this.txtCustomerPhone.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCustomerPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCustomerPhone.Location = new System.Drawing.Point(14, 54);
            this.txtCustomerPhone.Name = "txtCustomerPhone";
            this.txtCustomerPhone.PlaceholderText = "VD: 0901122334";
            this.txtCustomerPhone.Size = new System.Drawing.Size(230, 25);
            this.txtCustomerPhone.TabIndex = 3;
            this.txtCustomerPhone.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCustomerPhone_KeyDown);

            // btnFindCustomer
            this.btnFindCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFindCustomer.BackColor = System.Drawing.Color.FromArgb(23, 162, 184);
            this.btnFindCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFindCustomer.FlatAppearance.BorderSize = 0;
            this.btnFindCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFindCustomer.ForeColor = System.Drawing.Color.White;
            this.btnFindCustomer.Location = new System.Drawing.Point(252, 53);
            this.btnFindCustomer.Name = "btnFindCustomer";
            this.btnFindCustomer.Size = new System.Drawing.Size(80, 27);
            this.btnFindCustomer.TabIndex = 4;
            this.btnFindCustomer.Text = "Tra cứu";
            this.btnFindCustomer.UseVisualStyleBackColor = false;
            this.btnFindCustomer.Click += new System.EventHandler(this.btnFindCustomer_Click);

            // lblCustomerName
            this.lblCustomerName.AutoSize = false;
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblCustomerName.ForeColor = System.Drawing.Color.DimGray;
            this.lblCustomerName.Location = new System.Drawing.Point(14, 92);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(318, 32);
            this.lblCustomerName.Text = "Khách vãng lai";

            // gbPayment (Phải dưới)
            this.gbPayment.BackColor = System.Drawing.Color.White;
            this.gbPayment.Controls.Add(this.btnClearCart);
            this.gbPayment.Controls.Add(this.btnCheckout);
            this.gbPayment.Controls.Add(this.lblChange);
            this.gbPayment.Controls.Add(this.lblChangeTitle);
            this.gbPayment.Controls.Add(this.txtCashReceived);
            this.gbPayment.Controls.Add(this.lblCashTitle);
            this.gbPayment.Controls.Add(this.lblTotalAmount);
            this.gbPayment.Controls.Add(this.lblTotalTitle);
            this.gbPayment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbPayment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbPayment.Name = "gbPayment";
            this.gbPayment.Text = "Thanh toán hóa đơn";

            // lblTotalTitle
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.Location = new System.Drawing.Point(14, 34);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Text = "TỔNG TIỀN CẦN THANH TOÁN:";

            // lblTotalAmount
            this.lblTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalAmount.BackColor = System.Drawing.Color.FromArgb(240, 249, 255);
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblTotalAmount.Location = new System.Drawing.Point(14, 62);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(318, 52);
            this.lblTotalAmount.Text = "0 đ";
            this.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblCashTitle
            this.lblCashTitle.AutoSize = true;
            this.lblCashTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCashTitle.Location = new System.Drawing.Point(14, 132);
            this.lblCashTitle.Name = "lblCashTitle";
            this.lblCashTitle.Text = "Tiền khách đưa (VNĐ):";

            // txtCashReceived
            this.txtCashReceived.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCashReceived.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtCashReceived.Location = new System.Drawing.Point(14, 156);
            this.txtCashReceived.Name = "txtCashReceived";
            this.txtCashReceived.PlaceholderText = "Nhập số tiền khách đưa...";
            this.txtCashReceived.Size = new System.Drawing.Size(318, 29);
            this.txtCashReceived.TabIndex = 5;
            this.txtCashReceived.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCashReceived.TextChanged += new System.EventHandler(this.txtCashReceived_TextChanged);

            // lblChangeTitle
            this.lblChangeTitle.AutoSize = true;
            this.lblChangeTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblChangeTitle.Location = new System.Drawing.Point(14, 202);
            this.lblChangeTitle.Name = "lblChangeTitle";
            this.lblChangeTitle.Text = "Tiền thừa trả lại khách:";

            // lblChange
            this.lblChange.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblChange.ForeColor = System.Drawing.Color.Black;
            this.lblChange.Location = new System.Drawing.Point(14, 224);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(318, 36);
            this.lblChange.Text = "0 đ";
            this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // btnCheckout
            this.btnCheckout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.Location = new System.Drawing.Point(14, 285);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(318, 52);
            this.btnCheckout.TabIndex = 6;
            this.btnCheckout.Text = "💳 THANH TOÁN (F9)";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);

            // btnClearCart
            this.btnClearCart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearCart.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnClearCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearCart.FlatAppearance.BorderSize = 0;
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnClearCart.ForeColor = System.Drawing.Color.White;
            this.btnClearCart.Location = new System.Drawing.Point(14, 348);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(318, 42);
            this.btnClearCart.TabIndex = 7;
            this.btnClearCart.Text = "🗑️ HỦY GIỎ HÀNG";
            this.btnClearCart.UseVisualStyleBackColor = false;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);

            this.splitMain.Panel2.Controls.Add(this.gbPayment);
            this.splitMain.Panel2.Controls.Add(this.gbCustomer);

            // FormPOS
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1050, 660);
            this.Controls.Add(this.splitMain);
            this.KeyPreview = true;
            this.Name = "FormPOS";
            this.Text = "Bán hàng Quầy POS";
            this.Load += new System.EventHandler(this.FormPOS_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormPOS_KeyDown);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.panelBarcodeBar.ResumeLayout(false);
            this.panelBarcodeBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.gbCustomer.ResumeLayout(false);
            this.gbCustomer.PerformLayout();
            this.gbPayment.ResumeLayout(false);
            this.gbPayment.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.Panel panelBarcodeBar;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label lblQuickPick;
        private System.Windows.Forms.ComboBox cboQuickProduct;
        private System.Windows.Forms.Button btnAddQuickProduct;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.GroupBox gbCustomer;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtCustomerPhone;
        private System.Windows.Forms.Button btnFindCustomer;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.GroupBox gbPayment;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblCashTitle;
        private System.Windows.Forms.TextBox txtCashReceived;
        private System.Windows.Forms.Label lblChangeTitle;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnClearCart;
    }
}
