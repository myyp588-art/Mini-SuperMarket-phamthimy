namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvUsers;
        private TextBox txtUsername;
        private TextBox txtFullName;
        private TextBox txtPassword;
        private ComboBox cboRole;
        private Button btnAddUser;
        private Button btnResetPassword;
        private Button btnToggleLock;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvUsers = new DataGridView(); txtUsername = new TextBox(); txtFullName = new TextBox(); txtPassword = new TextBox(); cboRole = new ComboBox();
            btnAddUser = new Button(); btnResetPassword = new Button(); btnToggleLock = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit(); SuspendLayout();
            dgvUsers.AllowUserToAddRows = false; dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvUsers.Location = new Point(20, 20); dgvUsers.Size = new Size(960, 350); dgvUsers.ReadOnly = true; dgvUsers.MultiSelect = false; dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvUsers.Name = "dgvUsers";
            txtUsername.Location = new Point(20, 400); txtUsername.Size = new Size(180, 27); txtUsername.PlaceholderText = "Tên đăng nhập"; txtUsername.Name = "txtUsername";
            txtFullName.Location = new Point(215, 400); txtFullName.Size = new Size(220, 27); txtFullName.PlaceholderText = "Họ và tên"; txtFullName.Name = "txtFullName";
            txtPassword.Location = new Point(450, 400); txtPassword.Size = new Size(190, 27); txtPassword.PlaceholderText = "Mật khẩu / mật khẩu mới"; txtPassword.UseSystemPasswordChar = true; txtPassword.Name = "txtPassword";
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList; cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" }); cboRole.Location = new Point(655, 400); cboRole.Size = new Size(160, 28); cboRole.Name = "cboRole"; cboRole.SelectedIndex = 1;
            btnAddUser.Location = new Point(20, 455); btnAddUser.Size = new Size(180, 40); btnAddUser.Text = "Thêm tài khoản"; btnAddUser.Name = "btnAddUser"; btnAddUser.Click += btnAddUser_Click;
            btnResetPassword.Location = new Point(215, 455); btnResetPassword.Size = new Size(200, 40); btnResetPassword.Text = "Đặt lại mật khẩu"; btnResetPassword.Name = "btnResetPassword"; btnResetPassword.Click += btnResetPassword_Click;
            btnToggleLock.Location = new Point(430, 455); btnToggleLock.Size = new Size(200, 40); btnToggleLock.Text = "Khóa / mở khóa"; btnToggleLock.Name = "btnToggleLock"; btnToggleLock.Click += btnToggleLock_Click;
            AutoScaleDimensions = new SizeF(8F, 20F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(244, 245, 247); ClientSize = new Size(1000, 550); Font = new Font("Segoe UI", 9F); Name = "FormUserManagement"; Text = "Quản lý tài khoản"; Load += FormUserManagement_Load;
            Controls.Add(dgvUsers); Controls.Add(txtUsername); Controls.Add(txtFullName); Controls.Add(txtPassword); Controls.Add(cboRole); Controls.Add(btnAddUser); Controls.Add(btnResetPassword); Controls.Add(btnToggleLock);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit(); ResumeLayout(false); PerformLayout();
        }
    }
}
