namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblSearchBarcode;
        private TextBox txtSearchBarcode;
        private Label lblFilterCategory;
        private ComboBox cboFilterCategory;
        private Button btnSearch;
        private DataGridView dgvProducts;
        private Label lblId;
        private Label lblBarcode;
        private Label lblProductName;
        private Label lblPrice;
        private Label lblStock;
        private Label lblCategory;
        private TextBox txtId;
        private TextBox txtBarcode;
        private TextBox txtProductName;
        private NumericUpDown nudPrice;
        private NumericUpDown nudStock;
        private ComboBox cboCategory;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblSearchBarcode = new Label(); txtSearchBarcode = new TextBox(); lblFilterCategory = new Label(); cboFilterCategory = new ComboBox(); btnSearch = new Button();
            dgvProducts = new DataGridView(); lblId = new Label(); lblBarcode = new Label(); lblProductName = new Label(); lblPrice = new Label(); lblStock = new Label(); lblCategory = new Label();
            txtId = new TextBox(); txtBarcode = new TextBox(); txtProductName = new TextBox(); nudPrice = new NumericUpDown(); nudStock = new NumericUpDown(); cboCategory = new ComboBox();
            btnLoad = new Button(); btnAdd = new Button(); btnUpdate = new Button(); btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit(); ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit(); ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit(); SuspendLayout();
            lblSearchBarcode.AutoSize = true; lblSearchBarcode.Location = new Point(18, 15); lblSearchBarcode.Text = "Mã vạch";
            txtSearchBarcode.Location = new Point(18, 39); txtSearchBarcode.Size = new Size(190, 27); txtSearchBarcode.Name = "txtSearchBarcode";
            lblFilterCategory.AutoSize = true; lblFilterCategory.Location = new Point(226, 15); lblFilterCategory.Text = "Lọc danh mục";
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList; cboFilterCategory.Location = new Point(226, 39); cboFilterCategory.Size = new Size(200, 28); cboFilterCategory.Name = "cboFilterCategory"; cboFilterCategory.SelectedIndexChanged += cboFilterCategory_SelectedIndexChanged;
            btnSearch.Location = new Point(442, 37); btnSearch.Size = new Size(100, 32); btnSearch.Name = "btnSearch"; btnSearch.Text = "Tìm kiếm"; btnSearch.Click += btnSearch_Click;
            dgvProducts.AllowUserToAddRows = false; dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvProducts.Location = new Point(18, 82); dgvProducts.Size = new Size(964, 330); dgvProducts.ReadOnly = true; dgvProducts.MultiSelect = false; dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvProducts.Name = "dgvProducts"; dgvProducts.CellClick += dgvProducts_CellClick; dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            lblId.AutoSize = true; lblId.Location = new Point(18, 430); lblId.Text = "ID";
            txtId.Location = new Point(18, 454); txtId.Size = new Size(90, 27); txtId.ReadOnly = true; txtId.Name = "txtId";
            lblBarcode.AutoSize = true; lblBarcode.Location = new Point(125, 430); lblBarcode.Text = "Mã vạch";
            txtBarcode.Location = new Point(125, 454); txtBarcode.Size = new Size(180, 27); txtBarcode.Name = "txtBarcode";
            lblProductName.AutoSize = true; lblProductName.Location = new Point(320, 430); lblProductName.Text = "Tên sản phẩm";
            txtProductName.Location = new Point(320, 454); txtProductName.Size = new Size(220, 27); txtProductName.Name = "txtProductName";
            lblPrice.AutoSize = true; lblPrice.Location = new Point(555, 430); lblPrice.Text = "Giá bán";
            nudPrice.DecimalPlaces = 2; nudPrice.Maximum = 999999999; nudPrice.Location = new Point(555, 454); nudPrice.Size = new Size(130, 27); nudPrice.Name = "nudPrice";
            lblStock.AutoSize = true; lblStock.Location = new Point(700, 430); lblStock.Text = "Tồn kho";
            nudStock.Maximum = 1000000; nudStock.Location = new Point(700, 454); nudStock.Size = new Size(100, 27); nudStock.Name = "nudStock";
            lblCategory.AutoSize = true; lblCategory.Location = new Point(815, 430); lblCategory.Text = "Danh mục";
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList; cboCategory.Location = new Point(815, 454); cboCategory.Size = new Size(167, 28); cboCategory.Name = "cboCategory";
            btnLoad.Location = new Point(18, 510); btnLoad.Size = new Size(120, 36); btnLoad.Text = "Tải lại"; btnLoad.Name = "btnLoad"; btnLoad.Click += btnLoad_Click;
            btnAdd.Location = new Point(155, 510); btnAdd.Size = new Size(120, 36); btnAdd.Text = "Thêm"; btnAdd.Name = "btnAdd"; btnAdd.Click += btnAdd_Click;
            btnUpdate.Location = new Point(292, 510); btnUpdate.Size = new Size(120, 36); btnUpdate.Text = "Cập nhật"; btnUpdate.Name = "btnUpdate"; btnUpdate.Click += btnUpdate_Click;
            btnDelete.Location = new Point(429, 510); btnDelete.Size = new Size(120, 36); btnDelete.Text = "Xóa"; btnDelete.Name = "btnDelete"; btnDelete.Click += btnDelete_Click;
            AutoScaleDimensions = new SizeF(8F, 20F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(244, 245, 247); ClientSize = new Size(1000, 570); Font = new Font("Segoe UI", 9F); Name = "FormProductManagement"; Text = "Quản lý sản phẩm"; Load += FormProductManagement_Load;
            Controls.AddRange(new Control[] { lblSearchBarcode, txtSearchBarcode, lblFilterCategory, cboFilterCategory, btnSearch, dgvProducts, lblId, txtId, lblBarcode, txtBarcode, lblProductName, txtProductName, lblPrice, nudPrice, lblStock, nudStock, lblCategory, cboCategory, btnLoad, btnAdd, btnUpdate, btnDelete });
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit(); ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit(); ((System.ComponentModel.ISupportInitialize)nudStock).EndInit(); ResumeLayout(false); PerformLayout();
        }
    }
}
