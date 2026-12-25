namespace MiniSupermarket.WinForms
{
    partial class FormOrdersList
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private TextBox txtFilter;
        private Button btnRefresh;
        private DataGridView dgvOrders;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtFilter = new TextBox();
            btnRefresh = new Button();
            dgvOrders = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(16, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Danh sách Orders";
            txtFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFilter.Location = new Point(16, 54);
            txtFilter.Name = "txtFilter";
            txtFilter.PlaceholderText = "Lọc theo mã đơn, SĐT hoặc ngày";
            txtFilter.Size = new Size(780, 27);
            txtFilter.TextChanged += txtFilter_TextChanged;
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(810, 52);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 32);
            btnRefresh.Text = "Tải lại";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.Location = new Point(16, 98);
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(914, 460);
            // FormOrdersList
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(946, 574);
            Controls.Add(dgvOrders);
            Controls.Add(btnRefresh);
            Controls.Add(txtFilter);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F);
            Name = "FormOrdersList";
            Text = "Orders";
            Load += FormOrdersList_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
