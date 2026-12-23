using System.ComponentModel;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        private readonly BindingList<CartLine> _cart = new();
        private TableLayoutPanel checkoutLayout = null!;

        public FormPOS()
        {
            InitializeComponent();
            BuildCheckoutDisplay();
            ResizeCheckoutLayout();
            dgvCart.DataSource = _cart;
            UpdateTotal();
        }

        private void BuildCheckoutDisplay()
        {
            panelCheckoutCard.Controls.Clear();
            panelCheckoutCard.Padding = new Padding(16);

            lblCheckoutTitle.Text = "THÔNG TIN THANH TOÁN";
            lblCustomerPhone.Text = "Số điện thoại khách hàng";
            lblCustomerName.Text = "Khách lẻ";
            lblTotalCaption.Text = "Tổng thanh toán";
            lblCashReceived.Text = "Tiền khách đưa";
            lblChangeCaption.Text = "Tiền thối lại";
            lblChange.Text = "0 đ";

            Label[] labels =
            [
                lblCheckoutTitle, lblCustomerPhone, lblCustomerName, lblTotalCaption,
                lblTotalAmount, lblCashReceived, lblChangeCaption, lblChange
            ];
            foreach (Label label in labels)
            {
                label.AutoSize = false;
                label.BackColor = Color.White;
                label.ForeColor = Color.FromArgb(30, 41, 59);
                label.TextAlign = ContentAlignment.MiddleLeft;
                label.Dock = DockStyle.Fill;
                label.Margin = Padding.Empty;
                label.Visible = true;
            }

            lblCheckoutTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotalAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(30, 64, 96);
            lblChange.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblChange.ForeColor = Color.FromArgb(22, 101, 52);

            foreach (TextBox textBox in new[] { txtCustomerPhone, txtCashReceived })
            {
                textBox.Dock = DockStyle.Fill;
                textBox.BackColor = Color.White;
                textBox.ForeColor = Color.FromArgb(30, 41, 59);
                textBox.Margin = new Padding(0, 2, 0, 4);
                textBox.Visible = true;
            }

            ConfigureCheckoutButton(btnCheckout, "THANH TOÁN", Color.FromArgb(22, 163, 74), 46);
            ConfigureCheckoutButton(btnClearCart, "HỦY GIỎ HÀNG", Color.FromArgb(220, 38, 38), 40);

            checkoutLayout = new TableLayoutPanel
            {
                BackColor = Color.White,
                ColumnCount = 1,
                Location = new Point(panelCheckoutCard.Padding.Left, panelCheckoutCard.Padding.Top),
                Margin = Padding.Empty,
                Name = "checkoutLayout",
                RowCount = 12,
                Size = new Size(260, 438)
            };
            checkoutLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            int[] rowHeights = [38, 26, 38, 30, 26, 54, 26, 38, 26, 38, 52, 46];
            foreach (int rowHeight in rowHeights)
            {
                checkoutLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));
            }

            Control[] controls =
            [
                lblCheckoutTitle, lblCustomerPhone, txtCustomerPhone, lblCustomerName,
                lblTotalCaption, lblTotalAmount, lblCashReceived, txtCashReceived,
                lblChangeCaption, lblChange, btnCheckout, btnClearCart
            ];
            for (int row = 0; row < controls.Length; row++)
            {
                checkoutLayout.Controls.Add(controls[row], 0, row);
            }

            panelCheckoutCard.Controls.Add(checkoutLayout);
        }

        private static void ConfigureCheckoutButton(Button button, string text, Color backColor, int height)
        {
            button.Text = text;
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Dock = DockStyle.Fill;
            button.Height = height;
            button.Margin = new Padding(0, 4, 0, 4);
            button.UseVisualStyleBackColor = false;
            button.Visible = true;
        }

        private void panelCheckout_Resize(object? sender, EventArgs e) => ResizeCheckoutLayout();

        private void ResizeCheckoutLayout()
        {
            if (checkoutLayout is null || panelCheckoutCard is null)
            {
                return;
            }

            int scrollbarWidth = panelCheckout.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0;
            panelCheckoutCard.Location = new Point(panelCheckout.Padding.Left, panelCheckout.Padding.Top);
            panelCheckoutCard.Width = Math.Max(0, panelCheckout.ClientSize.Width - panelCheckout.Padding.Horizontal - scrollbarWidth);
            checkoutLayout.Location = new Point(panelCheckoutCard.Padding.Left, panelCheckoutCard.Padding.Top);
            checkoutLayout.Width = Math.Max(1, panelCheckoutCard.ClientSize.Width - panelCheckoutCard.Padding.Horizontal);
        }

        private async void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            string barcode = txtBarcode.Text.Trim();
            if (barcode.Length == 0) return;

            try
            {
                ProductDto? product = await ApiClientService.GetFromJsonAsync<ProductDto>($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (product is null) return;
                if (product.StockQuantity < 1)
                {
                    MessageBox.Show("Sản phẩm đã hết hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                CartLine? line = _cart.FirstOrDefault(item => item.ProductId == product.ProductId);
                if (line is not null)
                {
                    if (line.Quantity >= product.StockQuantity)
                    {
                        MessageBox.Show("Số lượng trong giỏ đã bằng tồn kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    line.Quantity++;
                }
                else
                {
                    _cart.Add(new CartLine(product.ProductId, product.Barcode, product.ProductName, product.Price, 1));
                }
                dgvCart.Refresh();
                UpdateTotal();
                txtBarcode.Clear();
            }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "sản phẩm"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("sản phẩm", ex); }
            catch (JsonException ex) { MessageBox.Show($"Dữ liệu sản phẩm không hợp lệ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void txtCustomerPhone_Leave(object sender, EventArgs e)
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (phone.Length == 0)
            {
                lblCustomerName.Text = "Khách lẻ";
                return;
            }

            try
            {
                List<CustomerDto>? customers = await ApiClientService.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(phone)}");
                CustomerDto? customer = customers?.FirstOrDefault(item => item.PhoneNumber == phone);
                lblCustomerName.Text = customer?.CustomerName ?? "Không tìm thấy khách hàng";
            }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "khách hàng"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("khách hàng", ex); }
            catch (JsonException ex) { MessageBox.Show($"Dữ liệu khách hàng không hợp lệ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void txtCashReceived_TextChanged(object sender, EventArgs e) => UpdateChange();

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            _cart.Clear();
            txtCashReceived.Clear();
            UpdateTotal();
        }

        private async void btnCheckout_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng chưa có sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtCashReceived.Text, out decimal cash) || cash < _cart.Sum(item => item.LineTotal))
            {
                MessageBox.Show("Tiền khách đưa chưa hợp lệ hoặc chưa đủ.", "Thiếu tiền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCashReceived.Focus();
                return;
            }

            var request = new
            {
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                CashReceived = cash,
                Items = _cart.Select(item => new { item.ProductId, item.Quantity }).ToList()
            };
            try
            {
                using var response = await ApiClientService.GetAuthenticatedClient().PostAsJsonAsync("orders/checkout", request);
                if (!response.IsSuccessStatusCode)
                {
                    await ApiClientService.ShowApiResponseErrorAsync("Thanh toán thất bại", "đơn hàng", response);
                    return;
                }
                CheckoutResponse? result = await response.Content.ReadFromJsonAsync<CheckoutResponse>();
                MessageBox.Show($"Thanh toán thành công. Mã hóa đơn: {result?.OrderId}.\nTiền thừa: {result?.ChangeAmount:N0} đ",
                    "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _cart.Clear();
                txtCustomerPhone.Clear();
                txtCashReceived.Clear();
                lblCustomerName.Text = "Khách lẻ";
                UpdateTotal();
            }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "đơn hàng"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("đơn hàng", ex); }
            catch (JsonException ex) { MessageBox.Show($"Phản hồi thanh toán không hợp lệ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void UpdateTotal()
        {
            lblTotalAmount.Text = $"{_cart.Sum(item => item.LineTotal):N0} đ";
            UpdateChange();
        }

        private void UpdateChange()
        {
            decimal total = _cart.Sum(item => item.LineTotal);
            decimal change = decimal.TryParse(txtCashReceived.Text, out decimal cash) ? Math.Max(0m, cash - total) : 0m;
            lblChange.Text = $"{change:N0} đ";
        }

        private sealed record ProductDto(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity, int CategoryId);
        private sealed record CustomerDto(int CustomerId, string CustomerName, string PhoneNumber);
        private sealed record CheckoutResponse(int OrderId, decimal TotalAmount, int? CustomerRewardPoints, decimal ChangeAmount);

        private sealed class CartLine(int productId, string barcode, string productName, decimal unitPrice, int quantity)
        {
            public int ProductId { get; } = productId;
            public string Barcode { get; } = barcode;
            public string ProductName { get; } = productName;
            public decimal UnitPrice { get; } = unitPrice;
            public int Quantity { get; set; } = quantity;
            public decimal LineTotal => UnitPrice * Quantity;
        }
    }
}
