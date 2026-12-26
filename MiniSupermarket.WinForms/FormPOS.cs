using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms {
    public partial class FormPOS : Form {
        private readonly List<CartItemDto> _cart = new();
        private readonly Dictionary<int, int> _stockMap = new();

        public FormPOS() {
            InitializeComponent();
            SetupCartGrid();
            cboPaymentMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });
            cboPaymentMethod.SelectedIndex = 0;
        }

        private async void FormPOS_Load(object sender, EventArgs e) {
            await LoadQuickProductsAsync();
            txtBarcode.Focus();
        }

        private void SetupCartGrid() {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductId", DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 70 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "UnitPrice",
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn Giá",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "Quantity",
                DataPropertyName = "Quantity",
                HeaderText = "SL",
                Width = 60,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "TotalPrice",
                DataPropertyName = "TotalPrice",
                HeaderText = "Thành Tiền",
                Width = 125,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private async Task LoadQuickProductsAsync() {
            try {
                var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products");
                if (products != null) {
                    _stockMap.Clear();
                    foreach (var p in products) {
                        _stockMap[p.ProductId] = p.StockQuantity;
                    }
                    cboQuickProduct.DataSource = products;
                    cboQuickProduct.DisplayMember = "DisplayLabel";
                    cboQuickProduct.ValueMember = "Barcode";
                }
            } catch {
                // Không làm gián đoạn POS nếu chưa nạp được danh sách chọn nhanh
            }
        }

        // Bắt phím tắt F9 để thanh toán nhanh
        private void FormPOS_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.F9) {
                btnCheckout.PerformClick();
                e.Handled = true;
            }
        }

        // Bắt sự kiện quét mã Barcode (nhấn Enter) -> Gọi API ADO.NET siêu tốc (Buổi 5)
        private async void txtBarcode_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text)) {
                e.SuppressKeyPress = true;
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async void btnAddQuickProduct_Click(object sender, EventArgs e) {
            if (cboQuickProduct.SelectedValue is string barcode && !string.IsNullOrWhiteSpace(barcode)) {
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode) {
            try {
                // Sử dụng API ADO.NET SqlDataReader siêu tốc (Buổi 5) để tra cứu mã vạch
                var response = await ApiClientService.Client.GetAsync($"ado-products/barcode/{Uri.EscapeDataString(barcode)}");
                if (!response.IsSuccessStatusCode) {
                    MessageBox.Show($"Không tìm thấy sản phẩm có mã vạch: {barcode}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null) {
                    MessageBox.Show("Không đọc được thông tin sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _stockMap[product.ProductId] = product.StockQuantity;

                var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                if (existingItem != null) {
                    if (existingItem.Quantity + 1 > product.StockQuantity) {
                        MessageBox.Show($"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!", "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    existingItem.Quantity++;
                } else {
                    if (product.StockQuantity <= 0) {
                        MessageBox.Show($"Sản phẩm '{product.ProductName}' đã hết hàng!", "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    _cart.Add(new CartItemDto {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        Quantity = 1
                    });
                }

                UpdateCartDisplay();
            } catch (Exception ex) {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private CartItemDto? GetSelectedCartItem() {
            if (dgvCart.CurrentRow == null) return null;
            var val = dgvCart.CurrentRow.Cells["ProductId"].Value;
            if (val == null) return null;
            int productId = Convert.ToInt32(val);
            return _cart.FirstOrDefault(c => c.ProductId == productId);
        }

        private void btnIncQty_Click(object sender, EventArgs e) {
            var item = GetSelectedCartItem();
            if (item == null) {
                MessageBox.Show("Vui lòng chọn một sản phẩm trong giỏ hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_stockMap.TryGetValue(item.ProductId, out int stock) && item.Quantity + 1 > stock) {
                MessageBox.Show($"Sản phẩm '{item.ProductName}' chỉ còn tối đa {stock} trong kho!", "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            item.Quantity++;
            UpdateCartDisplay(item.ProductId);
        }

        private void btnDecQty_Click(object sender, EventArgs e) {
            var item = GetSelectedCartItem();
            if (item == null) {
                MessageBox.Show("Vui lòng chọn một sản phẩm trong giỏ hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (item.Quantity > 1) {
                item.Quantity--;
                UpdateCartDisplay(item.ProductId);
            } else {
                _cart.Remove(item);
                UpdateCartDisplay();
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e) {
            var item = GetSelectedCartItem();
            if (item == null) {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa khỏi giỏ hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _cart.Remove(item);
            UpdateCartDisplay();
        }

        private void UpdateCartDisplay(int? selectProductId = null) {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.ToList();

            if (selectProductId.HasValue) {
                foreach (DataGridViewRow row in dgvCart.Rows) {
                    if (row.Cells["ProductId"].Value != null && Convert.ToInt32(row.Cells["ProductId"].Value) == selectProductId.Value) {
                        row.Selected = true;
                        dgvCart.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }

            decimal total = _cart.Sum(x => x.TotalPrice);
            lblTotalAmount.Text = $"{total:N0} đ";

            // Nếu thanh toán Chuyển khoản / Thẻ thì tự điền đúng bằng tổng tiền
            if (cboPaymentMethod.SelectedItem?.ToString() != "Tiền mặt") {
                txtCashReceived.Text = total > 0 ? total.ToString("0") : string.Empty;
            }
            CalculateChange();
        }

        private void cboPaymentMethod_SelectedIndexChanged(object sender, EventArgs e) {
            bool isCash = cboPaymentMethod.SelectedItem?.ToString() == "Tiền mặt";
            txtCashReceived.ReadOnly = !isCash;
            if (!isCash) {
                decimal total = _cart.Sum(x => x.TotalPrice);
                txtCashReceived.Text = total > 0 ? total.ToString("0") : string.Empty;
            } else {
                txtCashReceived.Clear();
            }
            CalculateChange();
        }

        private void txtCashReceived_TextChanged(object sender, EventArgs e) {
            CalculateChange();
        }

        private void CalculateChange() {
            decimal total = _cart.Sum(x => x.TotalPrice);
            string rawCash = txtCashReceived.Text.Replace(",", "").Replace(".", "").Trim();
            if (decimal.TryParse(rawCash, out decimal cashReceived)) {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.FromArgb(22, 163, 74) : Color.Red;
            } else {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        private async void txtCustomerPhone_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Enter) {
                e.SuppressKeyPress = true;
                await LookupCustomerAsync();
            }
        }

        private async void btnFindCustomer_Click(object sender, EventArgs e) {
            await LookupCustomerAsync();
        }

        private async Task LookupCustomerAsync() {
            string phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone)) {
                lblCustomerName.Text = "Khách vãng lai";
                lblCustomerName.ForeColor = Color.DimGray;
                return;
            }

            try {
                var res = await ApiClientService.Client.GetAsync($"customers/phone/{Uri.EscapeDataString(phone)}");
                if (res.IsSuccessStatusCode) {
                    var customer = await res.Content.ReadFromJsonAsync<CustomerDto>();
                    if (customer != null) {
                        lblCustomerName.Text = $"{customer.CustomerName} — Hạng {customer.MembershipRank} ({customer.RewardPoints} điểm)";
                        lblCustomerName.ForeColor = Color.FromArgb(22, 101, 52);
                        return;
                    }
                }
                lblCustomerName.Text = "Không tìm thấy — tính Khách vãng lai";
                lblCustomerName.ForeColor = Color.DarkOrange;
            } catch {
                lblCustomerName.Text = "Khách vãng lai";
                lblCustomerName.ForeColor = Color.DimGray;
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e) {
            if (_cart.Count == 0) return;
            if (MessageBox.Show("Bạn có chắc muốn hủy toàn bộ giỏ hàng hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                _cart.Clear();
                UpdateCartDisplay();
                txtCashReceived.Clear();
                txtCustomerPhone.Clear();
                lblCustomerName.Text = "Khách vãng lai";
                lblCustomerName.ForeColor = Color.DimGray;
            }
        }

        private async void btnCheckout_Click(object sender, EventArgs e) {
            if (_cart.Count == 0) {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = _cart.Sum(x => x.TotalPrice);
            string paymentMethod = cboPaymentMethod.SelectedItem?.ToString() ?? "Tiền mặt";
            string rawCash = txtCashReceived.Text.Replace(",", "").Replace(".", "").Trim();

            decimal cashReceived = total;
            if (paymentMethod == "Tiền mặt") {
                if (string.IsNullOrEmpty(rawCash) || !decimal.TryParse(rawCash, out cashReceived)) {
                    MessageBox.Show("Vui lòng nhập số tiền khách đưa hợp lệ!", "Thiếu tiền khách đưa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCashReceived.Focus();
                    return;
                }
                if (cashReceived < total) {
                    MessageBox.Show($"Tiền khách đưa ({cashReceived:N0} đ) chưa đủ để thanh toán ({total:N0} đ)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCashReceived.Focus();
                    return;
                }
            }

            decimal change = cashReceived - total;
            int pointsAdded = (int)(total / 10000m);

            var orderRequest = new {
                CashierUsername = SessionManager.CurrentUsername,
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                PaymentMethod = paymentMethod,
                Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };

            btnCheckout.Enabled = false;
            try {
                var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);
                if (response.IsSuccessStatusCode) {
                    string body = await response.Content.ReadAsStringAsync();
                    string orderCode = "";
                    string customerDisplay = "Khách vãng lai";
                    try {
                        using var doc = JsonDocument.Parse(body);
                        if (doc.RootElement.TryGetProperty("orderCode", out var oc)) orderCode = oc.GetString() ?? "";
                        if (doc.RootElement.TryGetProperty("customerName", out var cn)) customerDisplay = cn.GetString() ?? "Khách vãng lai";
                    } catch { }

                    MessageBox.Show(
                        $"THANH TOÁN THÀNH CÔNG!\n" +
                        $"─────────────────────────\n" +
                        $"Mã hóa đơn: {orderCode}\n" +
                        $"Thu ngân: {SessionManager.CurrentFullName} ({SessionManager.CurrentUsername})\n" +
                        $"Khách hàng: {customerDisplay}\n" +
                        $"Phương thức: {paymentMethod}\n" +
                        $"Tổng tiền: {total:N0} đ\n" +
                        $"Khách đưa: {cashReceived:N0} đ\n" +
                        $"Tiền thừa: {change:N0} đ\n" +
                        $"Điểm tích lũy: +{pointsAdded} điểm",
                        "Hóa đơn Kitchen Express",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    _cart.Clear();
                    UpdateCartDisplay();
                    txtCashReceived.Clear();
                    txtCustomerPhone.Clear();
                    lblCustomerName.Text = "Khách vãng lai";
                    lblCustomerName.ForeColor = Color.DimGray;
                    cboPaymentMethod.SelectedIndex = 0;
                    await LoadQuickProductsAsync();
                } else {
                    var err = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Thanh toán thất bại từ máy chủ!\n{err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } finally {
                btnCheckout.Enabled = true;
            }
        }
    }

    public class CartItemDto {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class ProductDto {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string DisplayLabel => $"{ProductName} | {Price:N0}đ (Tồn: {StockQuantity})";
    }
}
