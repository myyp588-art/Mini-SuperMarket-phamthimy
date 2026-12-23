using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        private List<CategoryDto> _categories = new();

        public FormProductManagement() => InitializeComponent();

        private async void FormProductManagement_Load(object sender, EventArgs e) => await LoadDataAsync();

        private async Task LoadDataAsync()
        {
            try
            {
                _categories = await ApiClientService.GetFromJsonAsync<List<CategoryDto>>("categories") ?? new();
                BindCategories(cboCategory, includeAll: false);
                BindCategories(cboFilterCategory, includeAll: true);
                await LoadProductsAsync();
            }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "danh mục và sản phẩm"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("danh mục và sản phẩm", ex); }
            catch (JsonException ex) { MessageBox.Show($"Dữ liệu danh mục/sản phẩm không hợp lệ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BindCategories(ComboBox combo, bool includeAll)
        {
            var items = _categories.ToList();
            if (includeAll) items.Insert(0, new CategoryDto(0, "Tất cả danh mục"));
            combo.DataSource = items;
            combo.DisplayMember = nameof(CategoryDto.CategoryName);
            combo.ValueMember = nameof(CategoryDto.CategoryId);
            if (includeAll) combo.SelectedValue = 0;
        }

        private async Task LoadProductsAsync()
        {
            string uri = "products";
            if (cboFilterCategory.SelectedValue is int categoryId && categoryId > 0)
            {
                uri += $"?categoryId={categoryId}";
            }
            var products = await ApiClientService.GetFromJsonAsync<List<ProductDto>>(uri) ?? new();
            string barcode = txtSearchBarcode.Text.Trim();
            if (barcode.Length > 0) products = products.Where(item => item.Barcode.Contains(barcode, StringComparison.OrdinalIgnoreCase)).ToList();
            dgvProducts.DataSource = products.OrderBy(product => product.ProductId).ToList();
            ConfigureProductGridColumns();
        }

        private async void btnLoad_Click(object sender, EventArgs e) => await LoadProductsSafelyAsync();
        private async void cboFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated && cboFilterCategory.DataSource is not null) await LoadProductsSafelyAsync();
        }

        private async void btnSearch_Click(object sender, EventArgs e) => await LoadProductsSafelyAsync();

        private async Task LoadProductsSafelyAsync()
        {
            try { await LoadProductsAsync(); }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "sản phẩm"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("sản phẩm", ex); }
            catch (JsonException ex) { MessageBox.Show($"Dữ liệu sản phẩm không hợp lệ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ConfigureProductGridColumns()
        {
            if (dgvProducts.Columns[nameof(ProductDto.ProductName)] is not DataGridViewColumn productNameColumn)
            {
                return;
            }

            productNameColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            productNameColumn.FillWeight = 240;
            SetColumnFillWeight(nameof(ProductDto.ProductId), 45);
            SetColumnFillWeight(nameof(ProductDto.Barcode), 115);
            SetColumnFillWeight(nameof(ProductDto.Price), 70);
            SetColumnFillWeight(nameof(ProductDto.StockQuantity), 55);
            SetColumnFillWeight(nameof(ProductDto.CategoryId), 55);
        }

        private void SetColumnFillWeight(string columnName, float fillWeight)
        {
            if (dgvProducts.Columns[columnName] is DataGridViewColumn column)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                column.FillWeight = fillWeight;
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                PopulateInputsFromSelectedProduct(dgvProducts.Rows[e.RowIndex]);
            }
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow is not null)
            {
                PopulateInputsFromSelectedProduct(dgvProducts.CurrentRow);
            }
        }

        private void PopulateInputsFromSelectedProduct(DataGridViewRow row)
        {
            if (row.DataBoundItem is not ProductDto product)
            {
                return;
            }

            txtId.Text = product.ProductId.ToString();
            txtBarcode.Text = product.Barcode;
            txtProductName.Text = product.ProductName;
            nudPrice.Value = Math.Clamp(product.Price, nudPrice.Minimum, nudPrice.Maximum);
            nudStock.Value = Math.Clamp(product.StockQuantity, (int)nudStock.Minimum, (int)nudStock.Maximum);
            cboCategory.SelectedValue = product.CategoryId;
        }

        private bool TryGetInput(out ProductInput input)
        {
            input = new ProductInput(string.Empty, string.Empty, 0m, 0, 0);
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text)
                || cboCategory.SelectedValue is not int categoryId || categoryId < 1 || nudPrice.Value <= 0)
            {
                MessageBox.Show("Vui lòng nhập mã vạch, tên, giá hợp lệ và chọn danh mục.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            input = new ProductInput(txtBarcode.Text.Trim(), txtProductName.Text.Trim(), nudPrice.Value, (int)nudStock.Value, categoryId);
            return true;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryGetInput(out ProductInput input)) return;
            await SaveAsync("products", input, isUpdate: false);
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Chọn sản phẩm cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!TryGetInput(out ProductInput input)) return;
            await SaveAsync($"products/{id}", input, isUpdate: true);
        }

        private async Task SaveAsync(string uri, ProductInput input, bool isUpdate)
        {
            try
            {
                using var response = isUpdate
                    ? await ApiClientService.GetAuthenticatedClient().PutAsJsonAsync(uri, input)
                    : await ApiClientService.GetAuthenticatedClient().PostAsJsonAsync(uri, input);
                if (!response.IsSuccessStatusCode)
                {
                    await ApiClientService.ShowApiResponseErrorAsync(isUpdate ? "Cập nhật sản phẩm thất bại" : "Thêm sản phẩm thất bại", "sản phẩm", response);
                    return;
                }
                await LoadProductsAsync();
                ClearInputs();
            }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "sản phẩm"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("sản phẩm", ex); }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Chọn sản phẩm cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var response = await ApiClientService.GetAuthenticatedClient().DeleteAsync($"products/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    await ApiClientService.ShowApiResponseErrorAsync("Xóa sản phẩm thất bại", "sản phẩm", response);
                    return;
                }
                await LoadProductsAsync();
                ClearInputs();
            }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "sản phẩm"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("sản phẩm", ex); }
        }

        private void ClearInputs()
        {
            txtId.Clear(); txtBarcode.Clear(); txtProductName.Clear(); nudPrice.Value = 0; nudStock.Value = 0;
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
        }

        private sealed record CategoryDto(int CategoryId, string CategoryName);
        private sealed record ProductDto(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity, int CategoryId);
        private sealed record ProductInput(string Barcode, string ProductName, decimal Price, int StockQuantity, int CategoryId);
    }
}
