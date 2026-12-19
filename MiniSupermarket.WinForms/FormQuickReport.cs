using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms {
    public partial class FormQuickReport : Form {
        public FormQuickReport() {
            InitializeComponent();
            SetupOrdersGrid();
        }

        private void SetupOrdersGrid() {
            dgvReportOrders.AutoGenerateColumns = false;
            dgvReportOrders.Columns.Clear();
            dgvReportOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "OrderId", HeaderText = "Mã HĐ", Width = 75 });
            dgvReportOrders.Columns.Add(new DataGridViewTextBoxColumn {
                DataPropertyName = "OrderDate",
                HeaderText = "Ngày lập",
                Width = 150,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
            dgvReportOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Cashier", HeaderText = "Thu ngân", Width = 170 });
            dgvReportOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Customer", HeaderText = "Khách hàng", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvReportOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PaymentMethod", HeaderText = "Thanh toán", Width = 120 });
            dgvReportOrders.Columns.Add(new DataGridViewTextBoxColumn {
                DataPropertyName = "TotalAmount",
                HeaderText = "Tổng tiền (VNĐ)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvReportOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "Trạng thái", Width = 110 });
        }

        private async void FormQuickReport_Load(object sender, EventArgs e) {
            // Mặc định hiển thị tổng hợp toàn bộ doanh thu từ SQL Server khi mới mở
            await LoadReportAsync(null);
        }

        private async void btnRunReport_Click(object sender, EventArgs e) {
            await LoadReportAsync(dtpReportDate.Value.Date);
        }

        private async void btnViewAll_Click(object sender, EventArgs e) {
            await LoadReportAsync(null);
        }

        private async Task LoadReportAsync(DateTime? date) {
            try {
                string endpoint = date.HasValue
                    ? $"orders/quick-report?date={date.Value:yyyy-MM-dd}"
                    : "orders/quick-report";

                var report = await ApiClientService.Client.GetFromJsonAsync<QuickReportDto>(endpoint);
                if (report != null) {
                    lblTotalOrders.Text = $"{report.TotalOrders} hóa đơn";
                    lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                    lblBestSeller.Text = report.BestSeller;
                    dgvReportOrders.DataSource = report.Orders;
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi tải báo cáo doanh thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class QuickReportDto {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSeller { get; set; } = string.Empty;
        public List<ReportOrderItemDto> Orders { get; set; } = new();
    }

    public class ReportOrderItemDto {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Cashier { get; set; } = string.Empty;
        public string Customer { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
