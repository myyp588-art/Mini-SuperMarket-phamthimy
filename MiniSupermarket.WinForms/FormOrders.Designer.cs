namespace MiniSupermarket.WinForms
{
    partial class FormOrders
    {
        private System.ComponentModel.IContainer components = null;
        private SplitContainer splitOrders;
        private Label lblOrders;
        private Label lblSelectedOrder;
        private Label lblFilter;
        private TextBox txtFilter;
        private Button btnRefresh;
        private DataGridView dgvOrders;
        private DataGridView dgvOrderDetails;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            splitOrders = new SplitContainer();
            lblOrders = new Label();
            lblSelectedOrder = new Label();
            lblFilter = new Label();
            txtFilter = new TextBox();
            btnRefresh = new Button();
            dgvOrders = new DataGridView();
            dgvOrderDetails = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)splitOrders).BeginInit();
            splitOrders.Panel1.SuspendLayout();
            splitOrders.Panel2.SuspendLayout();
            splitOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();
            // splitOrders
            splitOrders.Dock = DockStyle.Fill;
            splitOrders.FixedPanel = FixedPanel.Panel1;
            splitOrders.Location = new Point(0, 0);
            splitOrders.Name = "splitOrders";
            splitOrders.Orientation = Orientation.Horizontal;
            splitOrders.Panel1.Controls.Add(dgvOrders);
            splitOrders.Panel1.Controls.Add(btnRefresh);
            splitOrders.Panel1.Controls.Add(txtFilter);
            splitOrders.Panel1.Controls.Add(lblFilter);
            splitOrders.Panel1.Controls.Add(lblOrders);
            splitOrders.Panel2.Controls.Add(dgvOrderDetails);
            splitOrders.Panel2.Controls.Add(lblSelectedOrder);
            splitOrders.Size = new Size(1000, 600);
            splitOrders.SplitterDistance = 280;
            splitOrders.TabIndex = 0;
            // lblOrders
            lblOrders.AutoSize = true;
            lblOrders.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblOrders.Location = new Point(14, 12);
            lblOrders.Name = "lblOrders";
            lblOrders.Text = "Đơn hàng";
            // btnRefresh
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(872, 48);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(112, 32);
            btnRefresh.Text = "Tải lại";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // dgvOrders
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.Location = new Point(14, 88);
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(970, 178);
            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
            dgvOrders.CellClick += dgvOrders_CellClick;
            // filter toolbar
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(14, 54);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(54, 20);
            lblFilter.Text = "Lọc:";
            txtFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFilter.Location = new Point(68, 50);
            txtFilter.Name = "txtFilter";
            txtFilter.PlaceholderText = "Mã đơn / SĐT / ngày (yyyy-MM-dd)";
            txtFilter.Size = new Size(770, 27);
            txtFilter.TextChanged += txtFilter_TextChanged;
            // lblSelectedOrder
            lblSelectedOrder.AutoSize = true;
            lblSelectedOrder.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSelectedOrder.Location = new Point(14, 12);
            lblSelectedOrder.Name = "lblSelectedOrder";
            lblSelectedOrder.Text = "Chọn đơn hàng để xem chi tiết";
            // dgvOrderDetails
            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.AllowUserToDeleteRows = false;
            dgvOrderDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.Location = new Point(14, 52);
            dgvOrderDetails.MultiSelect = false;
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.RowHeadersVisible = false;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderDetails.Size = new Size(970, 240);
            // FormOrders
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1000, 600);
            Controls.Add(splitOrders);
            Font = new Font("Segoe UI", 9F);
            Name = "FormOrders";
            Text = "Quản lý Đơn hàng";
            Load += FormOrders_Load;
            ((System.ComponentModel.ISupportInitialize)splitOrders).EndInit();
            splitOrders.Panel1.ResumeLayout(false);
            splitOrders.Panel1.PerformLayout();
            splitOrders.Panel2.ResumeLayout(false);
            splitOrders.Panel2.PerformLayout();
            splitOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
        }
    }
}
