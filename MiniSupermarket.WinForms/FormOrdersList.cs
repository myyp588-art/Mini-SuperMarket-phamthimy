using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrdersList : Form
    {
        private List<OrderSummaryDto> _orders = new();

        public FormOrdersList()
        {
            InitializeComponent();
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.Columns.AddRange(
                CreateColumn(nameof(OrderSummaryDto.OrderId), "Mã đơn"),
                CreateColumn(nameof(OrderSummaryDto.OrderDate), "Ngày giờ", "g"),
                CreateColumn(nameof(OrderSummaryDto.CustomerName), "Khách hàng"),
                CreateColumn(nameof(OrderSummaryDto.CustomerPhone), "SĐT"),
                CreateColumn(nameof(OrderSummaryDto.CashierName), "Thu ngân"),
                CreateColumn(nameof(OrderSummaryDto.TotalAmount), "Tổng tiền", "N0"),
                CreateColumn(nameof(OrderSummaryDto.Status), "Trạng thái"));
        }

        private static DataGridViewTextBoxColumn CreateColumn(string propertyName, string headerText, string? format = null) => new()
        {
            DataPropertyName = propertyName,
            HeaderText = headerText,
            Name = propertyName,
            DefaultCellStyle = { Format = format ?? string.Empty }
        };

        private async void FormOrdersList_Load(object sender, EventArgs e)
        {
            if (!EnsureAdminAccess()) return;
            await LoadOrdersAsync();
        }

        private bool EnsureAdminAccess()
        {
            string role = (SessionManager.CurrentRole ?? string.Empty).Trim();
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(role, "Cashier", StringComparison.OrdinalIgnoreCase)) return true;
            MessageBox.Show("Chỉ Admin và Cashier được phép xem danh sách Orders.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Close();
            return false;
        }

        private async Task LoadOrdersAsync()
        {
            if (!EnsureAdminAccess()) return;
            try
            {
                _orders = await OrdersApiService.GetOrdersAsync();
                ApplyFilter();
            }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "đơn hàng"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("đơn hàng", ex); }
            catch (JsonException ex) { MessageBox.Show($"Dữ liệu đơn hàng không hợp lệ: {ex.Message}", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ApplyFilter()
        {
            string query = txtFilter.Text.Trim();
            dgvOrders.DataSource = _orders.Where(order => query.Length == 0
                || order.OrderId.ToString().Contains(query, StringComparison.OrdinalIgnoreCase)
                || (order.CustomerPhone?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)
                || order.OrderDate.ToString("yyyy-MM-dd").Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e) => ApplyFilter();
        private async void btnRefresh_Click(object sender, EventArgs e) => await LoadOrdersAsync();
    }
}
