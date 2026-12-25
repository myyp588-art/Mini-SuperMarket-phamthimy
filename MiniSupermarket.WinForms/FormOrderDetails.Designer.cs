namespace MiniSupermarket.WinForms
{
    partial class FormOrderDetails
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblOrder;
        private Label lblSelectedOrder;
        private ComboBox cboOrders;
        private Button btnRefresh;
        private DataGridView dgvOrderDetails;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblOrder = new Label();
            lblSelectedOrder = new Label();
            cboOrders = new ComboBox();
            btnRefresh = new Button();
            dgvOrderDetails = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(16, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Chi tiết OrderDetails";
            lblOrder.AutoSize = true;
            lblOrder.Location = new Point(16, 62);
            lblOrder.Name = "lblOrder";
            lblOrder.Text = "Đơn hàng:";
            cboOrders.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboOrders.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOrders.Location = new Point(92, 58);
            cboOrders.Name = "cboOrders";
            cboOrders.Size = new Size(700, 28);
            cboOrders.SelectedIndexChanged += cboOrders_SelectedIndexChanged;
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(810, 56);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 32);
            btnRefresh.Text = "Tải lại";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            lblSelectedOrder.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSelectedOrder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSelectedOrder.Location = new Point(16, 100);
            lblSelectedOrder.Name = "lblSelectedOrder";
            lblSelectedOrder.Size = new Size(914, 28);
            lblSelectedOrder.Text = "Chọn đơn hàng để xem chi tiết";
            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.AllowUserToDeleteRows = false;
            dgvOrderDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrderDetails.BackgroundColor = Color.White;
            dgvOrderDetails.Location = new Point(16, 138);
            dgvOrderDetails.MultiSelect = false;
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.RowHeadersVisible = false;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderDetails.Size = new Size(914, 420);
            // FormOrderDetails
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(946, 574);
            Controls.Add(dgvOrderDetails);
            Controls.Add(lblSelectedOrder);
            Controls.Add(btnRefresh);
            Controls.Add(cboOrders);
            Controls.Add(lblOrder);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F);
            Name = "FormOrderDetails";
            Text = "OrderDetails";
            Load += FormOrderDetails_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
