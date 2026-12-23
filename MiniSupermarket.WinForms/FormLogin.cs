using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = ApiClientService.ApiBaseAddress
        };

        public FormLogin()
        {
            InitializeComponent();
            CenterCard();
        }

        private void FormLogin_Load(object? sender, EventArgs e) => CenterCard();

        private void FormLogin_Resize(object? sender, EventArgs e) => CenterCard();

        private void CenterCard()
        {
            panelCard.Location = new Point(
                Math.Max(0, (ClientSize.Width - panelCard.Width) / 2),
                Math.Max(0, (ClientSize.Height - panelCard.Height) / 2));
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void ShowInlineError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            lblError.Visible = false;
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowInlineError("Vui lòng nhập tài khoản và mật khẩu.");
                MessageBox.Show("Vui lòng nhập tên tài khoản và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            bool loginSucceeded = false;
            try
            {
                using var response = await _client.PostAsJsonAsync("auth/login", new LoginRequest(username, password));
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    ShowInlineError("Sai tài khoản hoặc mật khẩu.");
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    string details = await response.Content.ReadAsStringAsync();
                    ShowInlineError($"API từ chối đăng nhập (HTTP {(int)response.StatusCode}).");
                    MessageBox.Show($"Đăng nhập thất bại (HTTP {(int)response.StatusCode}): {details}", "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (result is null || !result.Success || string.IsNullOrWhiteSpace(result.Token) || string.IsNullOrWhiteSpace(result.Role))
                {
                    MessageBox.Show("API không trả về thông tin phiên đăng nhập hợp lệ.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SessionManager.StartSession(result.Token, result.Role, username);
                DialogResult = DialogResult.OK;
                loginSucceeded = true;
            }
            catch (HttpRequestException ex)
            {
                ShowInlineError("Không kết nối được API. Hãy kiểm tra project API.");
                MessageBox.Show("Không kết nối được MiniSupermarket.API tại https://localhost:7298. Hãy chạy project API trước.\n\n" + ex.Message,
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (TaskCanceledException ex)
            {
                ShowInlineError("Đăng nhập hết thời gian chờ. Hãy kiểm tra API và thử lại.");
                MessageBox.Show("Yêu cầu đăng nhập hết thời gian chờ. Hãy kiểm tra API rồi thử lại.\n\n" + ex.Message,
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (JsonException ex)
            {
                MessageBox.Show("API trả về dữ liệu đăng nhập không hợp lệ.\n\n" + ex.Message,
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLogin.Enabled = true;
                }
                if (loginSucceeded)
                {
                    Close();
                }
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin.PerformClick();
            }
        }

        private sealed record LoginRequest(string Username, string Password);

        private sealed class LoginResponse
        {
            public bool Success { get; set; }
            public string? Token { get; set; }
            public string? Role { get; set; }
        }
    }
}
