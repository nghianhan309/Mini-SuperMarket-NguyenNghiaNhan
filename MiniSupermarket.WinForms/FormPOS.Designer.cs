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
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelBarcodeBar = new System.Windows.Forms.Panel();
            this.tlpBarcode = new System.Windows.Forms.TableLayoutPanel();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblQuickPick = new System.Windows.Forms.Label();
            this.cboQuickProduct = new System.Windows.Forms.ComboBox();
            this.btnAddQuickProduct = new System.Windows.Forms.Button();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.panelCartActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnIncQty = new System.Windows.Forms.Button();
            this.btnDecQty = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.panelRight = new System.Windows.Forms.Panel();
            this.gbCustomer = new System.Windows.Forms.GroupBox();
            this.tlpCustomer = new System.Windows.Forms.TableLayoutPanel();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtCustomerPhone = new System.Windows.Forms.TextBox();
            this.btnFindCustomer = new System.Windows.Forms.Button();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.gbPayment = new System.Windows.Forms.GroupBox();
            this.tlpPayment = new System.Windows.Forms.TableLayoutPanel();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.cboPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblCashTitle = new System.Windows.Forms.Label();
            this.txtCashReceived = new System.Windows.Forms.TextBox();
            this.lblChangeTitle = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.panelLeft.SuspendLayout();
            this.panelBarcodeBar.SuspendLayout();
            this.tlpBarcode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.panelCartActions.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.gbCustomer.SuspendLayout();
            this.tlpCustomer.SuspendLayout();
            this.gbPayment.SuspendLayout();
            this.tlpPayment.SuspendLayout();
            this.SuspendLayout();

            // panelLeft (Giỏ hàng)
            this.panelLeft.Controls.Add(this.dgvCart);
            this.panelLeft.Controls.Add(this.panelCartActions);
            this.panelLeft.Controls.Add(this.panelBarcodeBar);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeft.Padding = new System.Windows.Forms.Padding(12, 12, 6, 12);

            this.panelBarcodeBar.BackColor = System.Drawing.Color.White;
            this.panelBarcodeBar.Controls.Add(this.tlpBarcode);
            this.panelBarcodeBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBarcodeBar.Height = 96;
            this.panelBarcodeBar.Padding = new System.Windows.Forms.Padding(10);

            this.tlpBarcode.ColumnCount = 3;
            this.tlpBarcode.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 155F));
            this.tlpBarcode.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBarcode.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106F));
            this.tlpBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBarcode.RowCount = 2;
            this.tlpBarcode.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBarcode.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));

            this.lblBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBarcode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBarcode.Text = "Quét mã vạch (Enter):";
            this.lblBarcode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtBarcode.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.PlaceholderText = "Nhập mã vạch VD: 8938501000001 rồi nhấn Enter...";
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);

            this.lblQuickPick.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblQuickPick.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblQuickPick.Text = "Hoặc chọn nhanh SP:";
            this.lblQuickPick.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.cboQuickProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboQuickProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboQuickProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboQuickProduct.Margin = new System.Windows.Forms.Padding(4, 6, 6, 4);
            this.cboQuickProduct.Name = "cboQuickProduct";

            this.btnAddQuickProduct.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.btnAddQuickProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddQuickProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddQuickProduct.FlatAppearance.BorderSize = 0;
            this.btnAddQuickProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddQuickProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddQuickProduct.ForeColor = System.Drawing.Color.White;
            this.btnAddQuickProduct.Margin = new System.Windows.Forms.Padding(4, 4, 0, 4);
            this.btnAddQuickProduct.Name = "btnAddQuickProduct";
            this.btnAddQuickProduct.Text = "+ Thêm giỏ";
            this.btnAddQuickProduct.UseVisualStyleBackColor = false;
            this.btnAddQuickProduct.Click += new System.EventHandler(this.btnAddQuickProduct_Click);

            this.tlpBarcode.Controls.Add(this.lblBarcode, 0, 0);
            this.tlpBarcode.Controls.Add(this.txtBarcode, 1, 0);
            this.tlpBarcode.SetColumnSpan(this.txtBarcode, 2);
            this.tlpBarcode.Controls.Add(this.lblQuickPick, 0, 1);
            this.tlpBarcode.Controls.Add(this.cboQuickProduct, 1, 1);
            this.tlpBarcode.Controls.Add(this.btnAddQuickProduct, 2, 1);

            // Thanh thao tác từng dòng giỏ hàng (Tăng SL / Giảm SL / Xóa món lẻ)
            this.panelCartActions.BackColor = System.Drawing.Color.White;
            this.panelCartActions.Controls.Add(this.btnIncQty);
            this.panelCartActions.Controls.Add(this.btnDecQty);
            this.panelCartActions.Controls.Add(this.btnRemoveItem);
            this.panelCartActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelCartActions.Height = 48;
            this.panelCartActions.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);

            this.btnIncQty.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnIncQty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIncQty.FlatAppearance.BorderSize = 0;
            this.btnIncQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIncQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnIncQty.ForeColor = System.Drawing.Color.White;
            this.btnIncQty.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnIncQty.Name = "btnIncQty";
            this.btnIncQty.Size = new System.Drawing.Size(115, 34);
            this.btnIncQty.Text = "+ Tăng SL";
            this.btnIncQty.UseVisualStyleBackColor = false;
            this.btnIncQty.Click += new System.EventHandler(this.btnIncQty_Click);

            this.btnDecQty.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnDecQty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDecQty.FlatAppearance.BorderSize = 0;
            this.btnDecQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDecQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDecQty.ForeColor = System.Drawing.Color.Black;
            this.btnDecQty.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnDecQty.Name = "btnDecQty";
            this.btnDecQty.Size = new System.Drawing.Size(115, 34);
            this.btnDecQty.Text = "- Giảm SL";
            this.btnDecQty.UseVisualStyleBackColor = false;
            this.btnDecQty.Click += new System.EventHandler(this.btnDecQty_Click);

            this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnRemoveItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveItem.FlatAppearance.BorderSize = 0;
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRemoveItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(155, 34);
            this.btnRemoveItem.Text = "❌ Xóa món đang chọn";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);

            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // panelRight (Thanh toán - 365px cố định)
            this.panelRight.Controls.Add(this.gbPayment);
            this.panelRight.Controls.Add(this.gbCustomer);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Padding = new System.Windows.Forms.Padding(6, 12, 12, 12);
            this.panelRight.Width = 365;

            // gbCustomer
            this.gbCustomer.BackColor = System.Drawing.Color.White;
            this.gbCustomer.Controls.Add(this.tlpCustomer);
            this.gbCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbCustomer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbCustomer.Height = 132;
            this.gbCustomer.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            this.gbCustomer.Text = "Thông tin Khách hàng thân thiết";

            this.tlpCustomer.ColumnCount = 2;
            this.tlpCustomer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCustomer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.tlpCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCustomer.RowCount = 3;
            this.tlpCustomer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpCustomer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpCustomer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.lblPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhone.Text = "SĐT tích điểm:";

            this.txtCustomerPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCustomerPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCustomerPhone.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.txtCustomerPhone.Name = "txtCustomerPhone";
            this.txtCustomerPhone.PlaceholderText = "VD: 0901122334";
            this.txtCustomerPhone.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCustomerPhone_KeyDown);

            this.btnFindCustomer.BackColor = System.Drawing.Color.FromArgb(23, 162, 184);
            this.btnFindCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFindCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFindCustomer.FlatAppearance.BorderSize = 0;
            this.btnFindCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFindCustomer.ForeColor = System.Drawing.Color.White;
            this.btnFindCustomer.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnFindCustomer.Name = "btnFindCustomer";
            this.btnFindCustomer.Text = "Tra cứu";
            this.btnFindCustomer.UseVisualStyleBackColor = false;
            this.btnFindCustomer.Click += new System.EventHandler(this.btnFindCustomer_Click);

            this.lblCustomerName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblCustomerName.ForeColor = System.Drawing.Color.DimGray;
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Text = "Khách vãng lai";
            this.lblCustomerName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.tlpCustomer.Controls.Add(this.lblPhone, 0, 0);
            this.tlpCustomer.SetColumnSpan(this.lblPhone, 2);
            this.tlpCustomer.Controls.Add(this.txtCustomerPhone, 0, 1);
            this.tlpCustomer.Controls.Add(this.btnFindCustomer, 1, 1);
            this.tlpCustomer.Controls.Add(this.lblCustomerName, 0, 2);
            this.tlpCustomer.SetColumnSpan(this.lblCustomerName, 2);

            // gbPayment
            this.gbPayment.BackColor = System.Drawing.Color.White;
            this.gbPayment.Controls.Add(this.tlpPayment);
            this.gbPayment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbPayment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbPayment.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.gbPayment.Text = "Thanh toán hóa đơn";

            this.tlpPayment.AutoSize = true;
            this.tlpPayment.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpPayment.ColumnCount = 1;
            this.tlpPayment.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPayment.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpPayment.RowCount = 10;

            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.Margin = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this.lblTotalTitle.Text = "TỔNG TIỀN CẦN THANH TOÁN:";

            this.lblTotalAmount.BackColor = System.Drawing.Color.FromArgb(240, 249, 255);
            this.lblTotalAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblTotalAmount.Height = 48;
            this.lblTotalAmount.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblTotalAmount.Text = "0 đ";
            this.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPaymentMethod.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblPaymentMethod.Text = "Phương thức thanh toán:";

            this.cboPaymentMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboPaymentMethod.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cboPaymentMethod.Name = "cboPaymentMethod";
            this.cboPaymentMethod.SelectedIndexChanged += new System.EventHandler(this.cboPaymentMethod_SelectedIndexChanged);

            this.lblCashTitle.AutoSize = true;
            this.lblCashTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCashTitle.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblCashTitle.Text = "Tiền khách đưa (VNĐ):";

            this.txtCashReceived.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCashReceived.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.txtCashReceived.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtCashReceived.Name = "txtCashReceived";
            this.txtCashReceived.PlaceholderText = "Nhập số tiền khách đưa...";
            this.txtCashReceived.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCashReceived.TextChanged += new System.EventHandler(this.txtCashReceived_TextChanged);

            this.lblChangeTitle.AutoSize = true;
            this.lblChangeTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblChangeTitle.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblChangeTitle.Text = "Tiền thừa trả lại khách:";

            this.lblChange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblChange.ForeColor = System.Drawing.Color.Black;
            this.lblChange.Height = 32;
            this.lblChange.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lblChange.Name = "lblChange";
            this.lblChange.Text = "0 đ";
            this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.Height = 48;
            this.btnCheckout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Text = "💳 THANH TOÁN (F9)";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);

            this.btnClearCart.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnClearCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClearCart.FlatAppearance.BorderSize = 0;
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClearCart.ForeColor = System.Drawing.Color.White;
            this.btnClearCart.Height = 40;
            this.btnClearCart.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Text = "🗑️ HỦY GIỎ HÀNG";
            this.btnClearCart.UseVisualStyleBackColor = false;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);

            this.tlpPayment.Controls.Add(this.lblTotalTitle, 0, 0);
            this.tlpPayment.Controls.Add(this.lblTotalAmount, 0, 1);
            this.tlpPayment.Controls.Add(this.lblPaymentMethod, 0, 2);
            this.tlpPayment.Controls.Add(this.cboPaymentMethod, 0, 3);
            this.tlpPayment.Controls.Add(this.lblCashTitle, 0, 4);
            this.tlpPayment.Controls.Add(this.txtCashReceived, 0, 5);
            this.tlpPayment.Controls.Add(this.lblChangeTitle, 0, 6);
            this.tlpPayment.Controls.Add(this.lblChange, 0, 7);
            this.tlpPayment.Controls.Add(this.btnCheckout, 0, 8);
            this.tlpPayment.Controls.Add(this.btnClearCart, 0, 9);

            // FormPOS
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1050, 660);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelRight);
            this.KeyPreview = true;
            this.Name = "FormPOS";
            this.Text = "Bán hàng Quầy POS";
            this.Load += new System.EventHandler(this.FormPOS_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormPOS_KeyDown);
            this.panelLeft.ResumeLayout(false);
            this.panelBarcodeBar.ResumeLayout(false);
            this.tlpBarcode.ResumeLayout(false);
            this.tlpBarcode.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.panelCartActions.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.gbCustomer.ResumeLayout(false);
            this.tlpCustomer.ResumeLayout(false);
            this.tlpCustomer.PerformLayout();
            this.gbPayment.ResumeLayout(false);
            this.gbPayment.PerformLayout();
            this.tlpPayment.ResumeLayout(false);
            this.tlpPayment.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelBarcodeBar;
        private System.Windows.Forms.TableLayoutPanel tlpBarcode;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label lblQuickPick;
        private System.Windows.Forms.ComboBox cboQuickProduct;
        private System.Windows.Forms.Button btnAddQuickProduct;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.FlowLayoutPanel panelCartActions;
        private System.Windows.Forms.Button btnIncQty;
        private System.Windows.Forms.Button btnDecQty;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox gbCustomer;
        private System.Windows.Forms.TableLayoutPanel tlpCustomer;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtCustomerPhone;
        private System.Windows.Forms.Button btnFindCustomer;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.GroupBox gbPayment;
        private System.Windows.Forms.TableLayoutPanel tlpPayment;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.ComboBox cboPaymentMethod;
        private System.Windows.Forms.Label lblCashTitle;
        private System.Windows.Forms.TextBox txtCashReceived;
        private System.Windows.Forms.Label lblChangeTitle;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnClearCart;
    }
}
