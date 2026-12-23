using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        public FormUserManagement() => InitializeComponent();
        private async void FormUserManagement_Load(object sender, EventArgs e) => await LoadUsersAsync();

        private async Task LoadUsersAsync()
        {
            try { dgvUsers.DataSource = await ApiClientService.GetFromJsonAsync<List<UserDto>>("users") ?? new(); }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "tài khoản người dùng"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("tài khoản người dùng", ex); }
            catch (JsonException ex) { MessageBox.Show($"Dữ liệu người dùng không hợp lệ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtFullName.Text)
                || txtPassword.Text.Length < 6 || cboRole.SelectedItem is not string role)
            {
                MessageBox.Show("Nhập tên đăng nhập, họ tên, mật khẩu tối thiểu 6 ký tự và chọn vai trò.", "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await SendAsync("users", new { Username = txtUsername.Text.Trim(), FullName = txtFullName.Text.Trim(), Password = txtPassword.Text, Role = role }, "Thêm tài khoản");
            txtPassword.Clear();
        }

        private async void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (!TrySelectedId(out int id)) return;
            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Nhập mật khẩu mới có ít nhất 6 ký tự.", "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await SendAsync($"users/{id}/reset-password", new { NewPassword = txtPassword.Text }, "Đặt lại mật khẩu");
            txtPassword.Clear();
        }

        private async void btnToggleLock_Click(object sender, EventArgs e)
        {
            if (!TrySelectedId(out int id)) return;
            try
            {
                using var response = await ApiClientService.GetAuthenticatedClient().PostAsync($"users/{id}/toggle-lock", null);
                if (!response.IsSuccessStatusCode)
                {
                    await ApiClientService.ShowApiResponseErrorAsync("Đổi trạng thái tài khoản thất bại", "tài khoản", response);
                    return;
                }
                await LoadUsersAsync();
            }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "tài khoản"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("tài khoản", ex); }
        }

        private async Task SendAsync(string uri, object body, string operation)
        {
            try
            {
                using var response = await ApiClientService.GetAuthenticatedClient().PostAsJsonAsync(uri, body);
                if (!response.IsSuccessStatusCode)
                {
                    await ApiClientService.ShowApiResponseErrorAsync(operation, "tài khoản", response);
                    return;
                }
                await LoadUsersAsync();
            }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "tài khoản"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("tài khoản", ex); }
        }

        private bool TrySelectedId(out int id)
        {
            id = 0;
            if (dgvUsers.CurrentRow?.DataBoundItem is UserDto user)
            {
                id = user.UserId;
                return true;
            }
            MessageBox.Show("Chọn tài khoản cần thao tác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private sealed record UserDto(int UserId, string Username, string FullName, string Role, bool IsActive);
    }
}
