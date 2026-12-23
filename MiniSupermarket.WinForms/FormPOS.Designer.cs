namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPOS;
        private TableLayoutPanel layoutCart;
        private TableLayoutPanel layoutCheckout;
        private Panel panelCheckout;
        private Panel panelCheckoutCard;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private DataGridView dgvCart;
        private DataGridViewTextBoxColumn colBarcode;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colUnitPrice;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colLineTotal;
        private Label lblCheckoutTitle;
        private Label lblCustomerPhone;
        private TextBox txtCustomerPhone;
        private Label lblCustomerName;
        private Label lblTotalCaption;
        private Label lblTotalAmount;
        private Label lblCashReceived;
        private TextBox txtCashReceived;
        private Label lblChangeCaption;
        private Label lblChange;
        private Button btnCheckout;
        private Button btnClearCart;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layoutPOS = new TableLayoutPanel();
            layoutCart = new TableLayoutPanel();
            layoutCheckout = new TableLayoutPanel();
            panelCheckout = new Panel();
            panelCheckoutCard = new Panel();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            dgvCart = new DataGridView();
            colBarcode = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colUnitPrice = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colLineTotal = new DataGridViewTextBoxColumn();
            lblCheckoutTitle = new Label();
            lblCustomerPhone = new Label();
            txtCustomerPhone = new TextBox();
            lblCustomerName = new Label();
            lblTotalCaption = new Label();
            lblTotalAmount = new Label();
            lblCashReceived = new Label();
            txtCashReceived = new TextBox();
            lblChangeCaption = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();
            layoutPOS.SuspendLayout();
            layoutCart.SuspendLayout();
            panelCheckout.SuspendLayout();
            panelCheckoutCard.SuspendLayout();
            layoutCheckout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // layoutPOS
            layoutPOS.ColumnCount = 2;
            layoutPOS.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            layoutPOS.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            layoutPOS.Controls.Add(layoutCart, 0, 0);
            layoutPOS.Controls.Add(panelCheckout, 1, 0);
            layoutPOS.Dock = DockStyle.Fill;
            layoutPOS.MinimumSize = new Size(920, 560);
            layoutPOS.Name = "layoutPOS";
            layoutPOS.Padding = new Padding(8);
            layoutPOS.RowCount = 1;
            layoutPOS.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPOS.Size = new Size(920, 560);
            layoutPOS.TabIndex = 0;
            // layoutCart
            layoutCart.ColumnCount = 1;
            layoutCart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutCart.Controls.Add(lblBarcode, 0, 0);
            layoutCart.Controls.Add(txtBarcode, 0, 1);
            layoutCart.Controls.Add(dgvCart, 0, 2);
            layoutCart.Dock = DockStyle.Fill;
            layoutCart.Margin = new Padding(0, 0, 8, 0);
            layoutCart.Name = "layoutCart";
            layoutCart.RowCount = 3;
            layoutCart.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutCart.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layoutCart.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutCart.TabIndex = 0;
            // panelCheckout
            panelCheckout.AutoScroll = true;
            panelCheckout.BackColor = Color.FromArgb(244, 245, 247);
            panelCheckout.Dock = DockStyle.Fill;
            panelCheckout.Margin = new Padding(8, 0, 0, 0);
            panelCheckout.Name = "panelCheckout";
            panelCheckout.Padding = new Padding(12);
            panelCheckout.TabIndex = 1;
            // panelCheckoutCard
            panelCheckoutCard.BackColor = Color.White;
            panelCheckoutCard.BorderStyle = BorderStyle.FixedSingle;
            panelCheckoutCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelCheckoutCard.Height = 500;
            panelCheckoutCard.Location = new Point(12, 12);
            panelCheckoutCard.Name = "panelCheckoutCard";
            panelCheckoutCard.Width = 300;
            panelCheckoutCard.Padding = new Padding(12);
            panelCheckout.Controls.Add(panelCheckoutCard);
            panelCheckout.Resize += panelCheckout_Resize;
            // layoutCheckout
            layoutCheckout.ColumnCount = 1;
            layoutCheckout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutCheckout.Controls.Add(lblCheckoutTitle, 0, 0);
            layoutCheckout.Controls.Add(lblCustomerPhone, 0, 1);
            layoutCheckout.Controls.Add(txtCustomerPhone, 0, 2);
            layoutCheckout.Controls.Add(lblCustomerName, 0, 3);
            layoutCheckout.Controls.Add(lblTotalCaption, 0, 4);
            layoutCheckout.Controls.Add(lblTotalAmount, 0, 5);
            layoutCheckout.Controls.Add(lblCashReceived, 0, 6);
            layoutCheckout.Controls.Add(txtCashReceived, 0, 7);
            layoutCheckout.Controls.Add(lblChangeCaption, 0, 8);
            layoutCheckout.Controls.Add(lblChange, 0, 9);
            layoutCheckout.Controls.Add(btnCheckout, 0, 10);
            layoutCheckout.Controls.Add(btnClearCart, 0, 11);
            layoutCheckout.AutoSize = false;
            layoutCheckout.BackColor = Color.White;
            layoutCheckout.Dock = DockStyle.Fill;
            layoutCheckout.Name = "layoutCheckout";
            layoutCheckout.RowCount = 12;
            layoutCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layoutCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layoutCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layoutCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            layoutCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layoutCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layoutCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            layoutCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutCheckout.TabIndex = 0;
            panelCheckoutCard.Controls.Add(layoutCheckout);
            // lblBarcode
            lblBarcode.Dock = DockStyle.Fill;
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Text = "Quét / nhập mã vạch (Enter)";
            lblBarcode.TextAlign = ContentAlignment.MiddleLeft;
            // txtBarcode
            txtBarcode.Dock = DockStyle.Fill;
            txtBarcode.Font = new Font("Segoe UI", 12F);
            txtBarcode.Margin = new Padding(0, 2, 0, 8);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            // dgvCart
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AutoGenerateColumns = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { colBarcode, colProductName, colUnitPrice, colQuantity, colLineTotal });
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Margin = Padding.Empty;
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // columns
            colBarcode.DataPropertyName = "Barcode"; colBarcode.HeaderText = "Mã SP"; colBarcode.Name = "colBarcode"; colBarcode.FillWeight = 60F;
            colProductName.DataPropertyName = "ProductName"; colProductName.HeaderText = "Tên sản phẩm"; colProductName.Name = "colProductName"; colProductName.FillWeight = 320F;
            colUnitPrice.DataPropertyName = "UnitPrice"; colUnitPrice.HeaderText = "Đơn giá"; colUnitPrice.Name = "colUnitPrice"; colUnitPrice.FillWeight = 90F;
            colQuantity.DataPropertyName = "Quantity"; colQuantity.HeaderText = "SL"; colQuantity.Name = "colQuantity"; colQuantity.FillWeight = 45F;
            colLineTotal.DataPropertyName = "LineTotal"; colLineTotal.HeaderText = "Thành tiền"; colLineTotal.Name = "colLineTotal"; colLineTotal.FillWeight = 105F;
            // right panel controls
            lblCheckoutTitle = new Label { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(30, 41, 59), Font = new Font("Segoe UI", 14F, FontStyle.Bold), Name = "lblCheckoutTitle", Text = "THÔNG TIN THANH TOÁN", TextAlign = ContentAlignment.MiddleLeft, Visible = true };
            lblCustomerPhone = new Label { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(30, 41, 59), Name = "lblCustomerPhone", Text = "SĐT khách hàng", TextAlign = ContentAlignment.MiddleLeft, Visible = true };
            txtCustomerPhone = new TextBox { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(30, 41, 59), Height = 34, Margin = new Padding(0, 2, 0, 4), Name = "txtCustomerPhone", Visible = true };
            txtCustomerPhone.Leave += txtCustomerPhone_Leave;
            lblCustomerName = new Label { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(30, 41, 59), Name = "lblCustomerName", Text = "Khách lẻ", TextAlign = ContentAlignment.MiddleLeft, Visible = true };
            lblTotalCaption = new Label { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(30, 41, 59), Name = "lblTotalCaption", Text = "Tổng thanh toán", TextAlign = ContentAlignment.MiddleLeft, Visible = true };
            lblTotalAmount = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 64, 96), Name = "lblTotalAmount", Text = "0 đ", TextAlign = ContentAlignment.MiddleLeft, Visible = true };
            lblCashReceived = new Label { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(30, 41, 59), Name = "lblCashReceived", Text = "Tiền khách đưa", TextAlign = ContentAlignment.MiddleLeft, Visible = true };
            txtCashReceived = new TextBox { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(30, 41, 59), Height = 34, Margin = new Padding(0, 2, 0, 4), Name = "txtCashReceived", Visible = true };
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;
            lblChangeCaption = new Label { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(30, 41, 59), Name = "lblChangeCaption", Text = "Tiền thối lại", TextAlign = ContentAlignment.MiddleLeft, Visible = true };
            lblChange = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59), Name = "lblChange", Text = "0 đ", TextAlign = ContentAlignment.MiddleLeft, Visible = true };
            btnCheckout = new Button { BackColor = Color.FromArgb(22, 163, 74), Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Height = 46, Margin = new Padding(0, 4, 0, 4), Name = "btnCheckout", Text = "THANH TOÁN", UseVisualStyleBackColor = false, Visible = true };
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Click += btnCheckout_Click;
            btnClearCart = new Button { BackColor = Color.FromArgb(220, 38, 38), Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Height = 40, Margin = new Padding(0, 4, 0, 0), Name = "btnClearCart", Text = "HỦY GIỎ HÀNG", UseVisualStyleBackColor = false, Visible = true };
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.Click += btnClearCart_Click;
            // FormPOS
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(920, 560);
            MinimumSize = new Size(920, 560);
            Controls.Add(layoutPOS);
            Font = new Font("Segoe UI", 9F);
            Name = "FormPOS";
            Text = "Bán hàng POS";
            layoutCheckout.ResumeLayout(false);
            panelCheckoutCard.ResumeLayout(false);
            panelCheckout.ResumeLayout(false);
            layoutCart.ResumeLayout(false);
            layoutCart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            layoutPOS.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
