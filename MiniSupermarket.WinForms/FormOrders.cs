using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrders : Form
    {
        private List<OrderSummaryDto> _allOrders = new();
        private bool _isLoadingOrders;
        private bool _isFilteringOrders;
        private int? _detailsOrderId;
        private int _detailsRequestVersion;

        public FormOrders()
        {
            InitializeComponent();
            ConfigureGridColumns();
        }

        private void ConfigureGridColumns()
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.AddRange(
                CreateColumn(nameof(OrderSummaryDto.OrderId), "Mã đơn"),
                CreateColumn(nameof(OrderSummaryDto.OrderDate), "Ngày giờ", "g"),
                CreateColumn(nameof(OrderSummaryDto.CustomerName), "Khách hàng"),
                CreateColumn(nameof(OrderSummaryDto.CustomerPhone), "SĐT"),
                CreateColumn(nameof(OrderSummaryDto.CashierName), "Thu ngân"),
                CreateColumn(nameof(OrderSummaryDto.TotalAmount), "Tổng tiền", "N0"),
                CreateColumn(nameof(OrderSummaryDto.Status), "Trạng thái"));

            dgvOrderDetails.AutoGenerateColumns = false;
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

        private async void FormOrders_Load(object sender, EventArgs e)
        {
            if (!HasOrdersAccess())
            {
                MessageBox.Show("Chỉ Admin và Cashier được phép xem lịch sử đơn hàng.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            await LoadOrdersAsync();
        }

        private static bool HasOrdersAccess()
        {
            string role = (SessionManager.CurrentRole ?? string.Empty).Trim();
            return string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(role, "Cashier", StringComparison.OrdinalIgnoreCase);
        }

        private async Task LoadOrdersAsync()
        {
            if (!HasOrdersAccess())
            {
                MessageBox.Show("Chỉ Admin và Cashier được phép xem lịch sử đơn hàng.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            bool ordersLoaded = false;
            try
            {
                _isLoadingOrders = true;
                _detailsOrderId = null;
                _detailsRequestVersion++;
                _allOrders = await OrdersApiService.GetOrdersAsync();
                ApplyOrderFilter();
                ordersLoaded = true;
                dgvOrderDetails.DataSource = new List<OrderDetailDto>();
                lblSelectedOrder.Text = "Chọn đơn hàng để xem chi tiết";
            }
            catch (HttpRequestException ex)
            {
                ApiClientService.ShowRequestError(ex, "đơn hàng");
            }
            catch (TaskCanceledException ex)
            {
                ApiClientService.ShowTimeoutError("đơn hàng", ex);
            }
            catch (JsonException ex)
            {
                MessageBox.Show($"Dữ liệu đơn hàng không hợp lệ: {ex.Message}", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingOrders = false;
            }

            if (ordersLoaded && !IsDisposed && dgvOrders.Rows.Count > 0)
            {
                dgvOrders.CurrentCell ??= dgvOrders.Rows[0].Cells.Cast<DataGridViewCell>().FirstOrDefault(cell => cell.Visible);
                await LoadSelectedOrderDetailsAsync();
            }
        }

        private async void txtFilter_TextChanged(object sender, EventArgs e)
        {
            ApplyOrderFilter();
            await LoadSelectedOrderDetailsAsync();
        }

        private void ApplyOrderFilter()
        {
            if (_isFilteringOrders)
            {
                return;
            }

            _isFilteringOrders = true;
            string query = txtFilter.Text.Trim();
            IEnumerable<OrderSummaryDto> filteredOrders = _allOrders;
            if (query.Length > 0)
            {
                filteredOrders = _allOrders.Where(order =>
                    order.OrderId.ToString().Contains(query, StringComparison.OrdinalIgnoreCase)
                    || (order.CustomerPhone?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)
                    || order.OrderDate.ToString("yyyy-MM-dd").Contains(query, StringComparison.OrdinalIgnoreCase));
            }

            try
            {
                _detailsOrderId = null;
                _detailsRequestVersion++;
                dgvOrders.DataSource = filteredOrders.ToList();
                dgvOrderDetails.DataSource = new List<OrderDetailDto>();
                lblSelectedOrder.Text = "Chọn đơn hàng để xem chi tiết";
            }
            finally
            {
                _isFilteringOrders = false;
            }
        }

        private async void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            await LoadSelectedOrderDetailsAsync();
        }

        private async void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                await LoadSelectedOrderDetailsAsync();
            }
        }

        private async Task LoadSelectedOrderDetailsAsync()
        {
            if (_isLoadingOrders || _isFilteringOrders || !HasOrdersAccess()) return;
            if (dgvOrders.CurrentRow?.DataBoundItem is not OrderSummaryDto order)
            {
                _detailsOrderId = null;
                dgvOrderDetails.DataSource = new List<OrderDetailDto>();
                return;
            }

            if (_detailsOrderId == order.OrderId)
            {
                return;
            }

            _detailsOrderId = order.OrderId;
            int requestVersion = ++_detailsRequestVersion;
            lblSelectedOrder.Text = $"Chi tiết đơn hàng #{order.OrderId}";
            dgvOrderDetails.DataSource = new List<OrderDetailDto>();
            try
            {
                List<OrderDetailDto> details = await OrdersApiService.GetOrderDetailsAsync(order.OrderId);
                if (requestVersion == _detailsRequestVersion && !IsDisposed)
                {
                    dgvOrderDetails.DataSource = details;
                }
            }
            catch (HttpRequestException ex)
            {
                if (requestVersion == _detailsRequestVersion)
                {
                    _detailsOrderId = null;
                    ApiClientService.ShowRequestError(ex, "chi tiết đơn hàng");
                }
            }
            catch (TaskCanceledException ex)
            {
                if (requestVersion == _detailsRequestVersion)
                {
                    _detailsOrderId = null;
                    ApiClientService.ShowTimeoutError("chi tiết đơn hàng", ex);
                }
            }
            catch (JsonException ex)
            {
                if (requestVersion == _detailsRequestVersion)
                {
                    _detailsOrderId = null;
                    MessageBox.Show($"Dữ liệu chi tiết đơn hàng không hợp lệ: {ex.Message}", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e) => await LoadOrdersAsync();

    }
}
