using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrders : Form
    {
        public FormOrders() => InitializeComponent();

        private async void FormOrders_Load(object sender, EventArgs e) => await LoadOrdersAsync();

        private async Task LoadOrdersAsync()
        {
            try
            {
                List<OrderDto>? orders = await ApiClientService.GetFromJsonAsync<List<OrderDto>>("orders");
                dgvOrders.DataSource = orders ?? new List<OrderDto>();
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
        }

        private async void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow?.DataBoundItem is not OrderDto order)
            {
                dgvOrderDetails.DataSource = new List<OrderDetailDto>();
                return;
            }

            lblSelectedOrder.Text = $"Chi tiết đơn hàng #{order.OrderId}";
            try
            {
                List<OrderDetailDto>? details = await ApiClientService.GetFromJsonAsync<List<OrderDetailDto>>($"orders/{order.OrderId}/details");
                dgvOrderDetails.DataSource = details ?? new List<OrderDetailDto>();
            }
            catch (HttpRequestException ex)
            {
                ApiClientService.ShowRequestError(ex, "chi tiết đơn hàng");
            }
            catch (TaskCanceledException ex)
            {
                ApiClientService.ShowTimeoutError("chi tiết đơn hàng", ex);
            }
            catch (JsonException ex)
            {
                MessageBox.Show($"Dữ liệu chi tiết đơn hàng không hợp lệ: {ex.Message}", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e) => await LoadOrdersAsync();

        private sealed record OrderDto(int OrderId, DateTime OrderDate, decimal TotalAmount, string Status, string? CustomerName, string? CashierName);
        private sealed record OrderDetailDto(int OrderDetailId, int ProductId, string Barcode, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);
    }
}
