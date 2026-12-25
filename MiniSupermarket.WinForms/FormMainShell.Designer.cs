namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelSidebar;
        private Panel panelUserFooter;
        private Panel panelTopHeader;
        private Panel panelMainContent;
        private Label lblLogo;
        private Label lblTitle;
        private Label lblUserInfo;
        private Button btnPOS;
        private Button btnOrders;
        private Button btnOrdersList;
        private Button btnOrderDetails;
        private Button btnProduct;
        private Button btnCategory;
        private Button btnCustomer;
        private Button btnReports;
        private Button btnUserManage;
        private Label lblApiStatus;
        private Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            panelUserFooter = new Panel();
            btnLogout = new Button();
            lblLogo = new Label();
            btnPOS = CreateSidebarButton("Bán hàng (POS)");
            btnOrders = CreateSidebarButton("Quản lý Đơn hàng");
            btnOrdersList = CreateSidebarButton("Orders");
            btnOrderDetails = CreateSidebarButton("OrderDetails");
            btnProduct = CreateSidebarButton("Quản lý Sản phẩm");
            btnCategory = CreateSidebarButton("Quản lý Danh mục");
            btnCustomer = CreateSidebarButton("Khách hàng Thân thiết");
            btnReports = CreateSidebarButton("Báo cáo Thống kê");
            btnUserManage = CreateSidebarButton("Quản trị Tài khoản");
            lblApiStatus = new Label();
            panelTopHeader = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            panelMainContent = new Panel();
            panelSidebar.SuspendLayout();
            panelUserFooter.SuspendLayout();
            panelTopHeader.SuspendLayout();
            SuspendLayout();
            // panelSidebar
            panelSidebar.BackColor = Color.FromArgb(27, 39, 43);
            panelSidebar.Padding = Padding.Empty;
            panelSidebar.Controls.Add(btnUserManage);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnCustomer);
            panelSidebar.Controls.Add(btnCategory);
            panelSidebar.Controls.Add(btnProduct);
            panelSidebar.Controls.Add(btnOrderDetails);
            panelSidebar.Controls.Add(btnOrdersList);
            panelSidebar.Controls.Add(btnOrders);
            panelSidebar.Controls.Add(btnPOS);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(panelUserFooter);
            panelSidebar.Controls.SetChildIndex(panelUserFooter, 0);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(230, 681);
            panelSidebar.Controls.SetChildIndex(panelUserFooter, 0);
            // panelUserFooter
            panelUserFooter.BackColor = Color.FromArgb(27, 39, 43);
            panelUserFooter.Controls.Add(btnLogout);
            panelUserFooter.Controls.Add(lblApiStatus);
            panelUserFooter.Controls.SetChildIndex(btnLogout, 0);
            panelUserFooter.Controls.SetChildIndex(lblApiStatus, 1);
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Padding = new Padding(12, 4, 12, 4);
            panelUserFooter.Size = new Size(230, 72);
            // btnLogout
            btnLogout.BackColor = Color.FromArgb(178, 57, 57);
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Height = 38;
            btnLogout.Margin = Padding.Empty;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Name = "btnLogout";
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // lblApiStatus
            lblApiStatus.Dock = DockStyle.Top;
            lblApiStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblApiStatus.ForeColor = Color.FromArgb(255, 220, 140);
            lblApiStatus.Name = "lblApiStatus";
            lblApiStatus.Size = new Size(206, 24);
            lblApiStatus.Text = "API: Đang kiểm tra...";
            lblApiStatus.TextAlign = ContentAlignment.MiddleLeft;
            // lblLogo
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(230, 82);
            lblLogo.Text = "HANA SHOP POS";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // navigation buttons
            ConfigureSidebarButton(btnPOS, "btnPOS", btnPOS_Click);
            ConfigureSidebarButton(btnOrders, "btnOrders", btnOrders_Click);
            ConfigureSidebarButton(btnOrdersList, "btnOrdersList", btnOrdersList_Click);
            ConfigureSidebarButton(btnOrderDetails, "btnOrderDetails", btnOrderDetails_Click);
            ConfigureSidebarButton(btnProduct, "btnProduct", btnProduct_Click);
            ConfigureSidebarButton(btnCategory, "btnCategory", btnCategory_Click);
            ConfigureSidebarButton(btnCustomer, "btnCustomer", btnCustomer_Click);
            ConfigureSidebarButton(btnReports, "btnReports", btnReports_Click);
            ConfigureSidebarButton(btnUserManage, "btnUserManage", btnUserManage_Click);
            // panelTopHeader
            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Name = "panelTopHeader";
            panelTopHeader.Size = new Size(1034, 60);
            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(35, 45, 62);
            lblTitle.Location = new Point(22, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Hana Shop";
            // lblUserInfo
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.AutoSize = true;
            lblUserInfo.Font = new Font("Segoe UI", 9F);
            lblUserInfo.ForeColor = Color.FromArgb(80, 89, 105);
            lblUserInfo.Location = new Point(600, 18);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(410, 23);
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            // panelMainContent
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Padding = new Padding(10);
            panelMainContent.Size = new Size(1034, 621);
            // FormMainShell
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1100, 650);
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hana Shop POS";
            Load += FormMainShell_Load;
            panelSidebar.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            panelTopHeader.PerformLayout();
            ResumeLayout(false);
        }

        private static Button CreateSidebarButton(string text) => new()
        {
            BackColor = Color.FromArgb(27, 39, 43),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.White,
            Height = 45,
            Margin = Padding.Empty,
            Padding = new Padding(14, 0, 0, 0),
            Text = text,
            TextAlign = ContentAlignment.MiddleLeft,
            UseVisualStyleBackColor = false,
            Width = 230
        };

        private static void ConfigureSidebarButton(Button button, string name, EventHandler handler)
        {
            button.Location = Point.Empty;
            button.Name = name;
            button.FlatAppearance.BorderSize = 0;
            button.Click += handler;
        }
    }
}
