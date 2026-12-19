using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        public FormCustomerManagement()
        {
            InitializeComponent();
            ApplyVisualStyle();
        }

        private void ApplyVisualStyle()
        {
            BackColor = Color.FromArgb(245, 248, 252);
            foreach (Label label in new[]
            {
                lblCustomerId, lblCustomerName, lblPhoneNumber, lblAddress,
                lblRewardPoints, lblMembershipRank, lblKeyword
            })
            {
                label.ForeColor = Color.FromArgb(38, 63, 91);
                label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }

            StyleButton(btnLoad, Color.FromArgb(71, 105, 135));
            StyleButton(btnAdd, Color.FromArgb(39, 151, 110));
            StyleButton(btnUpdate, Color.FromArgb(48, 119, 190));
            StyleButton(btnDelete, Color.FromArgb(205, 76, 76));
            StyleButton(btnSearch, Color.FromArgb(120, 89, 170));

            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(38, 83, 128);
            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCustomers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 229, 250);
            dgvCustomers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 50, 70);
            dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 247, 252);
            dgvCustomers.GridColor = Color.FromArgb(220, 228, 237);
        }

        private static void StyleButton(Button button, Color backColor)
        {
            button.UseVisualStyleBackColor = false;
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            bool isAdmin = string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);
            btnDelete.Enabled = isAdmin;
            if (!isAdmin)
            {
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            Text = $"Quản lý khách hàng - Quyền: {SessionManager.CurrentRole}";
            await LoadCustomersAsync();
        }

        private async Task LoadCustomersAsync()
        {
            try
            {
                var customers = await ApiClientService.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers ?? new List<CustomerDto>();
            }
            catch (HttpRequestException ex)
            {
                ShowConnectionError(ex);
            }
            catch (TaskCanceledException ex)
            {
                ShowConnectionError(ex);
            }
            catch (System.Text.Json.JsonException ex)
            {
                MessageBox.Show("Dữ liệu khách hàng từ API không hợp lệ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            txtCustomerId.Text = row.Cells[nameof(CustomerDto.CustomerId)].Value?.ToString() ?? string.Empty;
            txtCustomerName.Text = row.Cells[nameof(CustomerDto.CustomerName)].Value?.ToString() ?? string.Empty;
            txtPhoneNumber.Text = row.Cells[nameof(CustomerDto.PhoneNumber)].Value?.ToString() ?? string.Empty;
            txtAddress.Text = row.Cells[nameof(CustomerDto.Address)].Value?.ToString() ?? string.Empty;
            txtRewardPoints.Text = row.Cells[nameof(CustomerDto.RewardPoints)].Value?.ToString() ?? "0";
            cboMembershipRank.Text = row.Cells[nameof(CustomerDto.MembershipRank)].Value?.ToString() ?? "Chuẩn";
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryGetCustomerInput(out int points))
            {
                return;
            }

            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.Text
            };

            try
            {
                using var response = await ApiClientService.GetAuthenticatedClient().PostAsJsonAsync("customers", newCustomer);
                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync("Thêm khách hàng thất bại", response);
                    return;
                }

                MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            catch (HttpRequestException ex)
            {
                ShowConnectionError(ex);
            }
            catch (TaskCanceledException ex)
            {
                ShowConnectionError(ex);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!TryGetCustomerInput(out int points))
            {
                return;
            }

            var updateCustomer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.Text
            };

            try
            {
                using var response = await ApiClientService.GetAuthenticatedClient().PutAsJsonAsync($"customers/{id}", updateCustomer);
                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync("Cập nhật khách hàng thất bại", response);
                    return;
                }

                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            catch (HttpRequestException ex)
            {
                ShowConnectionError(ex);
            }
            catch (TaskCanceledException ex)
            {
                ShowConnectionError(ex);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Chức năng xóa chỉ dành cho tài khoản Admin.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using var response = await ApiClientService.GetAuthenticatedClient().DeleteAsync($"customers/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync("Xóa khách hàng thất bại", response);
                    return;
                }

                MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            catch (HttpRequestException ex)
            {
                ShowConnectionError(ex);
            }
            catch (TaskCanceledException ex)
            {
                ShowConnectionError(ex);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                string encodedKeyword = Uri.EscapeDataString(keyword);
                var customers = await ApiClientService.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={encodedKeyword}");
                dgvCustomers.DataSource = customers ?? new List<CustomerDto>();
            }
            catch (HttpRequestException ex)
            {
                ShowConnectionError(ex);
            }
            catch (TaskCanceledException ex)
            {
                ShowConnectionError(ex);
            }
            catch (System.Text.Json.JsonException ex)
            {
                MessageBox.Show("Dữ liệu tìm kiếm từ API không hợp lệ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryGetCustomerInput(out int points)
        {
            points = 0;
            string customerName = txtCustomerName.Text.Trim();
            string phoneNumber = txtPhoneNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(phoneNumber))
            {
                MessageBox.Show("Vui lòng nhập họ tên và số điện thoại khách hàng.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (customerName.Length < 2 || customerName.Length > 100)
            {
                MessageBox.Show("Tên khách hàng phải từ 2 đến 100 ký tự.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^0\d{9}$"))
            {
                MessageBox.Show("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (txtAddress.Text.Length > 200)
            {
                MessageBox.Show("Địa chỉ không được vượt quá 200 ký tự.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtRewardPoints.Text, out points) || points is < 0 or > 1000000)
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên từ 0 đến 1.000.000.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private static Task ShowApiErrorAsync(string operation, HttpResponseMessage response)
        {
            return ApiClientService.ShowApiResponseErrorAsync(operation, "khách hàng", response);
        }

        private static void ShowConnectionError(Exception ex)
        {
            if (ex is HttpRequestException requestException)
            {
                ApiClientService.ShowRequestError(requestException, "khách hàng");
                return;
            }

            if (ex is TaskCanceledException timeoutException)
            {
                ApiClientService.ShowTimeoutError("khách hàng", timeoutException);
                return;
            }

            MessageBox.Show(
                $"Không thể kết nối đến API khách hàng tại {ApiClientService.ApiBaseAddress}: {ex.Message}",
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtRewardPoints.Text = "0";
            txtKeyword.Clear();
            cboMembershipRank.SelectedIndex = 0;
        }
    }

    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
