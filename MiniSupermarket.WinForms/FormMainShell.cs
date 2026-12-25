namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form
    {
        private Form? _activeForm;
        private bool _loggingOut;
        private readonly System.Windows.Forms.Timer _apiStatusTimer = new() { Interval = 5000 };
        private static readonly HttpClient _apiStatusClient = new() { Timeout = TimeSpan.FromSeconds(3) };

        public bool LogoutRequested => _loggingOut;

        public FormMainShell()
        {
            InitializeComponent();
            lblUserInfo.Text = $"Nhân viên: {SessionManager.Username} | Vai trò: [{SessionManager.CurrentRole}]";
            _apiStatusTimer.Tick += ApiStatusTimer_Tick;
            SessionManager.SessionExpired += SessionManager_SessionExpired;
            FormClosed += FormMainShell_FormClosed;
        }

        private void FormMainShell_Load(object sender, EventArgs e)
        {
            ApplyRolePermissions();
            _apiStatusTimer.Start();
            _ = UpdateApiStatusAsync();
        }

        public void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            if (_activeForm is not null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
            }

            panelMainContent.Controls.Clear();
            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelMainContent.Controls.Add(childForm);
            childForm.Show();
            lblTitle.Text = screenTitle;
            HighlightActiveButton(senderButton);
        }

        private void ApplyRolePermissions()
        {
            string role = (SessionManager.CurrentRole ?? string.Empty).Trim();
            bool isAdmin = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
            bool isCashier = string.Equals(role, "Cashier", StringComparison.OrdinalIgnoreCase);
            bool isWarehouse = string.Equals(role, "Warehouse", StringComparison.OrdinalIgnoreCase);
            btnPOS.Visible = isAdmin || isCashier;
            btnOrders.Visible = isAdmin || isCashier;
            btnOrdersList.Visible = isAdmin || isCashier;
            btnOrderDetails.Visible = isAdmin || isCashier;
            btnProduct.Visible = isAdmin || isWarehouse;
            btnCategory.Visible = isAdmin || isWarehouse;
            btnCustomer.Visible = isAdmin || isCashier;
            btnReports.Visible = isAdmin;
            btnUserManage.Visible = isAdmin;
            ArrangeSidebarButtons();

            if (isAdmin)
            {
                OpenChildForm(new FormCategoryManagement(), "Quản lý danh mục", btnCategory);
            }
            else if (isCashier)
            {
                OpenChildForm(new FormPOS(), "Bán hàng POS", btnPOS);
            }
            else if (isWarehouse)
            {
                OpenChildForm(new FormProductManagement(), "Quản lý sản phẩm", btnProduct);
            }
            else
            {
                string displayedRole = string.IsNullOrWhiteSpace(role) ? "(trống)" : role;
                string message = $"Vai trò tài khoản không được hỗ trợ. Role hiện tại: [{displayedRole}].";
                System.Diagnostics.Debug.WriteLine(message);
                MessageBox.Show(message, "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
        }

        private void ArrangeSidebarButtons()
        {
            int top = lblLogo.Bottom + 6;
            foreach (Button button in new[] { btnPOS, btnOrders, btnOrdersList, btnOrderDetails, btnProduct, btnCategory, btnCustomer, btnReports, btnUserManage })
            {
                if (!button.Visible)
                {
                    continue;
                }

                button.Location = new Point(0, top);
                top += button.Height + 4;
            }
        }

        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Button button in new[] { btnPOS, btnOrders, btnOrdersList, btnOrderDetails, btnProduct, btnCategory, btnCustomer, btnReports, btnUserManage })
            {
                button.BackColor = ReferenceEquals(button, activeButton)
                    ? Color.FromArgb(53, 75, 72)
                    : Color.FromArgb(27, 39, 43);
            }
        }

        private bool RequireRole(params string[] roles)
        {
            string currentRole = (SessionManager.CurrentRole ?? string.Empty).Trim();
            if (roles.Any(role => string.Equals(role, currentRole, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            MessageBox.Show("Tài khoản hiện tại không có quyền mở chức năng này.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            if (RequireRole("Admin", "Cashier")) OpenChildForm(new FormPOS(), "Bán hàng POS", btnPOS);
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            if (RequireRole("Admin", "Warehouse")) OpenChildForm(new FormCategoryManagement(), "Quản lý danh mục", btnCategory);
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            if (RequireRole("Admin", "Cashier")) OpenChildForm(new FormOrders(), "Quản lý Đơn hàng", btnOrders);
        }

        private void btnOrdersList_Click(object sender, EventArgs e)
        {
            if (RequireRole("Admin", "Cashier")) OpenChildForm(new FormOrdersList(), "Orders", btnOrdersList);
        }

        private void btnOrderDetails_Click(object sender, EventArgs e)
        {
            if (RequireRole("Admin", "Cashier")) OpenChildForm(new FormOrderDetails(), "OrderDetails", btnOrderDetails);
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            if (RequireRole("Admin", "Warehouse")) OpenChildForm(new FormProductManagement(), "Quản lý Sản phẩm", btnProduct);
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            if (RequireRole("Admin", "Cashier")) OpenChildForm(new FormCustomerManagement(), "Quản lý khách hàng", btnCustomer);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            if (RequireRole("Admin")) OpenChildForm(new FormQuickReport(), "Báo cáo nhanh", btnReports);
        }

        private void btnUserManage_Click(object sender, EventArgs e)
        {
            if (RequireRole("Admin")) OpenChildForm(new FormUserManagement(), "Quản lý tài khoản", btnUserManage);
        }

        private async void ApiStatusTimer_Tick(object? sender, EventArgs e) => await UpdateApiStatusAsync();

        private async Task UpdateApiStatusAsync()
        {
            try
            {
                using var response = await _apiStatusClient.GetAsync(ApiClientService.ApiBaseAddress);
                lblApiStatus.Text = "API: Online";
                lblApiStatus.ForeColor = Color.FromArgb(147, 224, 169);
            }
            catch (HttpRequestException)
            {
                lblApiStatus.Text = "API: Offline";
                lblApiStatus.ForeColor = Color.FromArgb(255, 156, 156);
            }
            catch (TaskCanceledException)
            {
                lblApiStatus.Text = "API: Offline";
                lblApiStatus.ForeColor = Color.FromArgb(255, 156, 156);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _loggingOut = true;
            _apiStatusTimer.Stop();
            SessionManager.ClearSession();
            Close();
        }

        private void SessionManager_SessionExpired()
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            if (InvokeRequired)
            {
                BeginInvoke((Action)SessionManager_SessionExpired);
                return;
            }

            _loggingOut = true;
            _apiStatusTimer.Stop();
            MessageBox.Show(
                "Phiên đăng nhập không hợp lệ hoặc đã hết hạn. Vui lòng đăng nhập lại.",
                "Yêu cầu đăng nhập",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            Hide();
            Close();
        }

        private void FormMainShell_FormClosed(object? sender, FormClosedEventArgs e)
        {
            SessionManager.SessionExpired -= SessionManager_SessionExpired;
            _apiStatusTimer.Stop();
            _apiStatusTimer.Dispose();
            _activeForm?.Dispose();
            if (!_loggingOut)
            {
                SessionManager.ClearSession();
            }
        }
    }
}
