using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7298/api/")
        };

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
            await LoadCustomersAsync();
        }

        private async Task LoadCustomersAsync()
        {
            try
            {
                var customers = await _client.GetFromJsonAsync<List<CustomerDto>>("customers");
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
                using var response = await _client.PostAsJsonAsync("customers", newCustomer);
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
                using var response = await _client.PutAsJsonAsync($"customers/{id}", updateCustomer);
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

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using var response = await _client.DeleteAsync($"customers/{id}");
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
                var customers = await _client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={encodedKeyword}");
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
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Vui lòng nhập tên và số điện thoại khách hàng.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtRewardPoints.Text, out points) || points < 0)
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên không âm.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async Task ShowApiErrorAsync(string operation, HttpResponseMessage response)
        {
            string details = await response.Content.ReadAsStringAsync();
            MessageBox.Show($"{operation} (HTTP {(int)response.StatusCode}): {details}", "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void ShowConnectionError(Exception ex)
        {
            MessageBox.Show("Không thể kết nối đến API khách hàng: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
