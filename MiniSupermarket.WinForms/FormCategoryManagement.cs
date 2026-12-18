using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {

        public FormCategoryManagement()
        {
            InitializeComponent();
            ApplyVisualStyle();
        }

        private void ApplyVisualStyle()
        {
            BackColor = Color.FromArgb(245, 248, 252);
            foreach (Label label in new[] { lblId, lblCategoryName, lblDescription, lblKeyword })
            {
                label.ForeColor = Color.FromArgb(38, 63, 91);
                label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }

            StyleButton(btnLoad, Color.FromArgb(71, 105, 135));
            StyleButton(btnAdd, Color.FromArgb(39, 151, 110));
            StyleButton(btnUpdate, Color.FromArgb(48, 119, 190));
            StyleButton(btnDelete, Color.FromArgb(205, 76, 76));
            StyleButton(btnSearch, Color.FromArgb(120, 89, 170));
            btnDelete.Visible = SessionManager.IsAdmin;

            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.BorderStyle = BorderStyle.None;
            dgvCategories.EnableHeadersVisualStyles = false;
            dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(38, 83, 128);
            dgvCategories.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCategories.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCategories.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 229, 250);
            dgvCategories.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 50, 70);
            dgvCategories.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 247, 252);
            dgvCategories.GridColor = Color.FromArgb(220, 228, 237);
        }

        private static void StyleButton(Button button, Color backColor)
        {
            button.UseVisualStyleBackColor = false;
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        // Sự kiện Form vừa bật lên: Tự động tải dữ liệu từ API lên bảng
        private async void FormCategoryManagement_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Hàm dùng chung: Gọi API GET lấy danh sách và đổ lên DataGridView
        private async Task LoadDataAsync()
        {
            try
            {
                // Gửi request GET tới endpoint "categories", tự động giải tuần tự hóa chuỗi JSON thành List<CategoryDto>
                var categories = await ApiClientService.GetFromJsonAsync<List<CategoryDto>>("categories");
                dgvCategories.DataSource = categories; // Gán nguồn dữ liệu cho bảng hiển thị
            }
            catch (HttpRequestException ex)
            {
                ShowRequestError(ex);
            }
            catch (TaskCanceledException ex)
            {
                ApiClientService.ShowTimeoutError("danh mục", ex);
            }
            catch (System.Text.Json.JsonException ex)
            {
                MessageBox.Show("Dữ liệu danh mục từ API không hợp lệ: " + ex.Message, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Yêu cầu đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Nút Tải lại dữ liệu (Refresh)
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Sự kiện khi click vào một dòng trên DataGridView: Đưa dữ liệu lên các ô nhập (TextBox) để chuẩn bị Sửa/Xóa
        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                txtId.Text = row.Cells["CategoryId"].Value?.ToString() ?? string.Empty;
                txtCategoryName.Text = row.Cells["CategoryName"].Value?.ToString() ?? string.Empty;
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? string.Empty;
            }
        }

        // Nút THÊM MỚI (CREATE): Gửi dữ liệu POST lên Web API
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newCat = new
            {
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };
            try
            {
                // Gửi request POST kèm theo đối tượng dạng JSON
                using var response = await ApiClientService.GetAuthenticatedClient().PostAsJsonAsync("categories", newCat);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync(); // Tải lại danh sách mới
                    ClearInputs();         // Xóa sạch ô nhập
                }
                else
                {
                    await ApiClientService.ShowApiResponseErrorAsync("Thêm danh mục thất bại", "danh mục", response);
                }
            }
            catch (HttpRequestException ex)
            {
                ShowRequestError(ex);
            }
            catch (TaskCanceledException ex)
            {
                ApiClientService.ShowTimeoutError("danh mục", ex);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Yêu cầu đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Nút CẬP NHẬT (UPDATE): Gửi dữ liệu PUT lên Web API theo ID
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var updateCat = new
            {
                CategoryId = id,
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };
            try
            {
                // Gửi request PUT kèm ID trên đường dẫn URI
                using var response = await ApiClientService.GetAuthenticatedClient().PutAsJsonAsync($"categories/{id}", updateCat);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    await ApiClientService.ShowApiResponseErrorAsync("Cập nhật danh mục thất bại", "danh mục", response);
                }
            }
            catch (HttpRequestException ex)
            {
                ShowRequestError(ex);
            }
            catch (TaskCanceledException ex)
            {
                ApiClientService.ShowTimeoutError("danh mục", ex);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Yêu cầu đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Nút XÓA (DELETE): Gửi request DELETE lên Web API theo ID
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa nhóm hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                if (!SessionManager.IsAdmin)
                {
                    ShowAdminPermissionMessage();
                    return;
                }
                try
                {
                    using var response = await ApiClientService.GetAuthenticatedClient().DeleteAsync($"categories/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        ClearInputs();
                    }
                    else
                    {
                        await ApiClientService.ShowApiResponseErrorAsync("Xóa danh mục thất bại", "danh mục", response);
                    }
                }
                catch (HttpRequestException ex)
                {
                    ShowRequestError(ex);
                }
                catch (TaskCanceledException ex)
                {
                    ApiClientService.ShowTimeoutError("danh mục", ex);
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Yêu cầu đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // Nút TÌM KIẾM (SEARCH): Gọi API lọc danh mục theo từ khóa Query String
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadDataAsync();
                return;
            }
            try
            {
                string encodedKeyword = Uri.EscapeDataString(keyword);
                var result = await ApiClientService.GetFromJsonAsync<List<CategoryDto>>($"categories/search?keyword={encodedKeyword}");
                dgvCategories.DataSource = result ?? new List<CategoryDto>();
            }
            catch (HttpRequestException ex)
            {
                ShowRequestError(ex);
            }
            catch (TaskCanceledException ex)
            {
                ApiClientService.ShowTimeoutError("danh mục", ex);
            }
            catch (System.Text.Json.JsonException ex)
            {
                MessageBox.Show("Dữ liệu tìm kiếm danh mục từ API không hợp lệ: " + ex.Message, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Yêu cầu đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static void ShowAdminPermissionMessage()
        {
            MessageBox.Show("Chức năng xóa chỉ dành cho tài khoản Admin.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void ShowRequestError(HttpRequestException ex)
        {
            ApiClientService.ShowRequestError(ex, "danh mục");
        }

        // Hàm phụ trợ: Xóa trắng các ô nhập liệu sau khi thao tác xong
        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
            txtKeyword.Clear();
        }
    }

    // Lớp DTO trung gian tại Client hứng dữ liệu JSON trả về từ Server
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
