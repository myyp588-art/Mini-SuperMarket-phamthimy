namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelCard = new Panel();
            lblTitle = new Label();
            lblBrandSubtitle = new Label();
            lblWelcome = new Label();
            lblDescription = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            btnCancel = new Button();
            lblError = new Label();
            lblSampleAccounts = new Label();
            lblAdminAccount = new Label();
            lblCashierAccount = new Label();
            lblWarehouseAccount = new Label();
            lblFooter = new Label();
            SuspendLayout();
            panelCard.SuspendLayout();
            // panelCard
            panelCard.BackColor = Color.White;
            panelCard.BorderStyle = BorderStyle.FixedSingle;
            panelCard.Controls.Add(lblTitle);
            panelCard.Controls.Add(lblBrandSubtitle);
            panelCard.Controls.Add(lblWelcome);
            panelCard.Controls.Add(lblDescription);
            panelCard.Controls.Add(lblUsername);
            panelCard.Controls.Add(txtUsername);
            panelCard.Controls.Add(lblPassword);
            panelCard.Controls.Add(txtPassword);
            panelCard.Controls.Add(chkShowPassword);
            panelCard.Controls.Add(btnLogin);
            panelCard.Controls.Add(lblError);
            panelCard.Controls.Add(lblSampleAccounts);
            panelCard.Controls.Add(lblAdminAccount);
            panelCard.Controls.Add(lblCashierAccount);
            panelCard.Controls.Add(lblWarehouseAccount);
            panelCard.Controls.Add(btnCancel);
            panelCard.Controls.Add(lblFooter);
            panelCard.Location = new Point(260, 40);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(480, 700);
            panelCard.TabIndex = 0;
            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(22, 101, 52);
            lblTitle.Location = new Point(28, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(422, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HANA SHOP POS";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // lblBrandSubtitle
            lblBrandSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblBrandSubtitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblBrandSubtitle.Location = new Point(28, 66);
            lblBrandSubtitle.Name = "lblBrandSubtitle";
            lblBrandSubtitle.Size = new Size(422, 28);
            lblBrandSubtitle.TabIndex = 1;
            lblBrandSubtitle.Text = "Tiệm Tạp hóa Mỹ phẩm Xách tay";
            lblBrandSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // lblWelcome
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(30, 41, 59);
            lblWelcome.Location = new Point(32, 118);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(414, 34);
            lblWelcome.TabIndex = 2;
            lblWelcome.Text = "Chào mừng trở lại";
            // lblDescription
            lblDescription.Font = new Font("Segoe UI", 9F);
            lblDescription.ForeColor = Color.FromArgb(100, 116, 139);
            lblDescription.Location = new Point(32, 151);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(414, 28);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Vui lòng nhập tài khoản và mật khẩu để đăng nhập";
            // lblUsername
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(30, 41, 59);
            lblUsername.Location = new Point(32, 200);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(414, 24);
            lblUsername.TabIndex = 4;
            lblUsername.Text = "Tài khoản nhân viên *";
            // txtUsername
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(32, 226);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(414, 32);
            txtUsername.TabIndex = 0;
            // lblPassword
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(30, 41, 59);
            lblPassword.Location = new Point(32, 274);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(414, 24);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Mật khẩu *";
            // txtPassword
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(32, 300);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(414, 32);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.KeyDown += txtPassword_KeyDown;
            // chkShowPassword
            chkShowPassword.AutoSize = true;
            chkShowPassword.ForeColor = Color.FromArgb(71, 85, 105);
            chkShowPassword.Location = new Point(32, 342);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(142, 24);
            chkShowPassword.TabIndex = 2;
            chkShowPassword.Text = "Hiển thị mật khẩu";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // btnLogin
            btnLogin.BackColor = Color.FromArgb(22, 163, 74);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(32, 382);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(414, 44);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // lblError
            lblError.ForeColor = Color.FromArgb(185, 28, 28);
            lblError.Location = new Point(32, 432);
            lblError.Name = "lblError";
            lblError.Size = new Size(414, 34);
            lblError.TabIndex = 6;
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            lblError.Visible = false;
            // lblSampleAccounts
            lblSampleAccounts.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSampleAccounts.ForeColor = Color.FromArgb(30, 41, 59);
            lblSampleAccounts.Location = new Point(32, 474);
            lblSampleAccounts.Name = "lblSampleAccounts";
            lblSampleAccounts.Size = new Size(414, 24);
            lblSampleAccounts.TabIndex = 7;
            lblSampleAccounts.Text = "Tài khoản mẫu";
            // lblAdminAccount
            lblAdminAccount.ForeColor = Color.FromArgb(71, 85, 105);
            lblAdminAccount.Location = new Point(32, 502);
            lblAdminAccount.Name = "lblAdminAccount";
            lblAdminAccount.Size = new Size(414, 25);
            lblAdminAccount.TabIndex = 8;
            lblAdminAccount.Text = "Quản trị viên: admin01 / 123456";
            // lblCashierAccount
            lblCashierAccount.ForeColor = Color.FromArgb(71, 85, 105);
            lblCashierAccount.Location = new Point(32, 529);
            lblCashierAccount.Name = "lblCashierAccount";
            lblCashierAccount.Size = new Size(414, 25);
            lblCashierAccount.TabIndex = 9;
            lblCashierAccount.Text = "Thu ngân POS: cashier01 / 123456";
            // lblWarehouseAccount
            lblWarehouseAccount.ForeColor = Color.FromArgb(71, 85, 105);
            lblWarehouseAccount.Location = new Point(32, 556);
            lblWarehouseAccount.Name = "lblWarehouseAccount";
            lblWarehouseAccount.Size = new Size(414, 25);
            lblWarehouseAccount.TabIndex = 10;
            lblWarehouseAccount.Text = "Thủ kho: ware01 / 123456";
            // btnCancel
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.Location = new Point(32, 590);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(414, 30);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Thoát";
            btnCancel.UseVisualStyleBackColor = true;
            // lblFooter
            lblFooter.Font = new Font("Segoe UI", 8F);
            lblFooter.ForeColor = Color.FromArgb(100, 116, 139);
            lblFooter.Location = new Point(16, 648);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(446, 28);
            lblFooter.TabIndex = 11;
            lblFooter.Text = "© 2026 Hana Shop POS • RBAC 3 vai trò (Admin, Cashier, Warehouse)";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            // FormLogin
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            CancelButton = btnCancel;
            ClientSize = new Size(1000, 780);
            Controls.Add(panelCard);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập hệ thống Hana Shop POS";
            Load += FormLogin_Load;
            Resize += FormLogin_Resize;
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCard;
        private Label lblTitle;
        private Label lblBrandSubtitle;
        private Label lblWelcome;
        private Label lblDescription;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Button btnCancel;
        private Label lblError;
        private Label lblSampleAccounts;
        private Label lblAdminAccount;
        private Label lblCashierAccount;
        private Label lblWarehouseAccount;
        private Label lblFooter;
    }
}
