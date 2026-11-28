namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            lblCustomerId = new Label();
            lblCustomerName = new Label();
            lblPhoneNumber = new Label();
            lblAddress = new Label();
            lblRewardPoints = new Label();
            lblMembershipRank = new Label();
            lblKeyword = new Label();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            txtKeyword = new TextBox();
            cboMembershipRank = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            dgvCustomers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // lblCustomerId
            // 
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(20, 18);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(22, 20);
            lblCustomerId.TabIndex = 0;
            lblCustomerId.Text = "ID";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(200, 18);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(92, 20);
            lblCustomerName.TabIndex = 1;
            lblCustomerName.Text = "Tên khách hàng";
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(470, 18);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(97, 20);
            lblPhoneNumber.TabIndex = 2;
            lblPhoneNumber.Text = "Số điện thoại";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(700, 18);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(51, 20);
            lblAddress.TabIndex = 3;
            lblAddress.Text = "Địa chỉ";
            // 
            // lblRewardPoints
            // 
            lblRewardPoints.AutoSize = true;
            lblRewardPoints.Location = new Point(20, 88);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Size = new Size(83, 20);
            lblRewardPoints.TabIndex = 4;
            lblRewardPoints.Text = "Điểm tích lũy";
            // 
            // lblMembershipRank
            // 
            lblMembershipRank.AutoSize = true;
            lblMembershipRank.Location = new Point(200, 88);
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Size = new Size(83, 20);
            lblMembershipRank.TabIndex = 5;
            lblMembershipRank.Text = "Hạng thành viên";
            // 
            // lblKeyword
            // 
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(470, 88);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(64, 20);
            lblKeyword.TabIndex = 6;
            lblKeyword.Text = "Từ khóa";
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(20, 42);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(155, 27);
            txtCustomerId.TabIndex = 7;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(200, 42);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(250, 27);
            txtCustomerName.TabIndex = 8;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(470, 42);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(210, 27);
            txtPhoneNumber.TabIndex = 9;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(700, 42);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(300, 27);
            txtAddress.TabIndex = 10;
            // 
            // txtRewardPoints
            // 
            txtRewardPoints.Location = new Point(20, 112);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(155, 27);
            txtRewardPoints.TabIndex = 11;
            txtRewardPoints.Text = "0";
            // 
            // cboMembershipRank
            // 
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(200, 112);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(250, 28);
            cboMembershipRank.TabIndex = 12;
            cboMembershipRank.SelectedIndex = 0;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(470, 112);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(300, 27);
            txtKeyword.TabIndex = 13;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(790, 108);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(105, 32);
            btnSearch.TabIndex = 14;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(20, 158);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(105, 32);
            btnLoad.TabIndex = 15;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(140, 158);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(105, 32);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(260, 158);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(105, 32);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(380, 158);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(105, 32);
            btnDelete.TabIndex = 18;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(20, 208);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(980, 410);
            dgvCustomers.TabIndex = 19;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            // 
            // FormCustomerManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 650);
            Controls.Add(lblCustomerId);
            Controls.Add(lblCustomerName);
            Controls.Add(lblPhoneNumber);
            Controls.Add(lblAddress);
            Controls.Add(lblRewardPoints);
            Controls.Add(lblMembershipRank);
            Controls.Add(lblKeyword);
            Controls.Add(txtCustomerId);
            Controls.Add(txtCustomerName);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtAddress);
            Controls.Add(txtRewardPoints);
            Controls.Add(cboMembershipRank);
            Controls.Add(txtKeyword);
            Controls.Add(btnSearch);
            Controls.Add(btnLoad);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(dgvCustomers);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCustomerId;
        private Label lblCustomerName;
        private Label lblPhoneNumber;
        private Label lblAddress;
        private Label lblRewardPoints;
        private Label lblMembershipRank;
        private Label lblKeyword;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtKeyword;
        private ComboBox cboMembershipRank;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private DataGridView dgvCustomers;
    }
}
