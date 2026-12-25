using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderDetails : Form
    {
        private bool _loadingOrders;
        private int _detailsRequestVersion;

        public FormOrderDetails()
        {
            InitializeComponent();
            dgvOrderDetails.AutoGenerateColumns = false;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.Columns.AddRange(
                CreateColumn(nameof(OrderDetailDto.OrderDetailId), "Mã dòng"),
                CreateColumn(nameof(OrderDetailDto.ProductId), "Mã SP"),
                CreateColumn(nameof(OrderDetailDto.Barcode), "Mã vạch"),
                CreateColumn(nameof(OrderDetailDto.ProductName), "Sản phẩm"),
                CreateColumn(nameof(OrderDetailDto.Quantity), "Số lượng"),
                CreateColumn(nameof(OrderDetailDto.UnitPrice), "Đơn giá", "N0"),
                CreateColumn(nameof(OrderDetailDto.LineTotal), "Thành tiền", "N0"));
        }

        private static DataGridViewTextBoxColumn CreateColumn(string propertyName, string headerText, string? format = null) => new()
        {
            DataPropertyName = propertyName,
            HeaderText = headerText,
            Name = propertyName,
            DefaultCellStyle = { Format = format ?? string.Empty }
        };

        private async void FormOrderDetails_Load(object sender, EventArgs e)
        {
            if (!EnsureAdminAccess()) return;
            await LoadOrdersAsync();
        }

        private bool EnsureAdminAccess()
        {
            string role = (SessionManager.CurrentRole ?? string.Empty).Trim();
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(role, "Cashier", StringComparison.OrdinalIgnoreCase)) return true;
            MessageBox.Show("Chỉ Admin và Cashier được phép xem chi tiết OrderDetails.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Close();
            return false;
        }

        private async Task LoadOrdersAsync()
        {
            if (!EnsureAdminAccess()) return;
            try
            {
                _loadingOrders = true;
                cboOrders.DataSource = await OrdersApiService.GetOrdersAsync();
                cboOrders.DisplayMember = nameof(OrderSummaryDto.DisplayText);
                cboOrders.ValueMember = nameof(OrderSummaryDto.OrderId);
                cboOrders.SelectedIndex = cboOrders.Items.Count > 0 ? 0 : -1;
                _loadingOrders = false;
                await LoadSelectedOrderDetailsAsync();
            }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "đơn hàng"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("đơn hàng", ex); }
            catch (JsonException ex) { MessageBox.Show($"Dữ liệu đơn hàng không hợp lệ: {ex.Message}", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { _loadingOrders = false; }
        }

        private async void cboOrders_SelectedIndexChanged(object sender, EventArgs e) => await LoadSelectedOrderDetailsAsync();

        private async Task LoadSelectedOrderDetailsAsync()
        {
            if (_loadingOrders || !EnsureAdminAccess() || cboOrders.SelectedItem is not OrderSummaryDto order) return;
            int requestVersion = ++_detailsRequestVersion;
            lblSelectedOrder.Text = $"Chi tiết đơn hàng #{order.OrderId}";
            try
            {
                List<OrderDetailDto> details = await OrdersApiService.GetOrderDetailsAsync(order.OrderId);
                if (requestVersion == _detailsRequestVersion && !IsDisposed)
                    dgvOrderDetails.DataSource = details;
            }
            catch (HttpRequestException ex) { if (requestVersion == _detailsRequestVersion) ApiClientService.ShowRequestError(ex, "chi tiết đơn hàng"); }
            catch (TaskCanceledException ex) { if (requestVersion == _detailsRequestVersion) ApiClientService.ShowTimeoutError("chi tiết đơn hàng", ex); }
            catch (JsonException ex)
            {
                if (requestVersion == _detailsRequestVersion)
                    MessageBox.Show($"Dữ liệu chi tiết đơn hàng không hợp lệ: {ex.Message}", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e) => await LoadOrdersAsync();
    }
}
