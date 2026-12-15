Hệ Thống Quản Lý Siêu Thị Mini (MiniSupermarket System)
Sinh viên thực hiện: Phạm Thị My
Mã SSV: 2124110219
Nội dung: Thực hành Buổi 1 - Lập trình Ứng dụng .NET Core (ASP.NET Core Web API & WinForms Client)
1. Cấu trúc Solution
MiniSupermarket.API: Backend RESTful Web API, quản lý dữ liệu In-Memory và tích hợp Swagger UI.
Models/: Category.cs, Customer.cs
Controllers/: CategoriesController.cs, CustomersController.cs
MiniSupermarket.WinForms: Ứng dụng Desktop Windows Forms tiêu thụ dữ liệu từ API qua HttpClient và System.Net.Http.Json.
FormCategoryManagement.cs: Giao diện CRUD & tìm kiếm danh mục nhóm hàng.
FormCustomerManagement.cs: Giao diện CRUD & tìm kiếm khách hàng thân thiết.
2. Hướng dẫn chạy dự án
Mở file Mini-SuperMarket-phamthimy.slnx bằng Visual Studio.
Chuột phải vào Solution -> Configure Startup Projects... -> chọn Multiple startup projects, đặt Start cho cả MiniSupermarket.API và MiniSupermarket.WinForms.
Nhấn F5 để khởi chạy đồng thời Web API ((https://localhost:7298/swagger/index.html)) và ứng dụng WinForms.
## Thực hành Buổi 2 - Bảo mật JWT và phân quyền

**Sinh viên thực hiện:** Phạm Thị My  
**Mã số sinh viên:** 2124110219  
**Nội dung:** Tích hợp JWT, phân quyền theo vai trò Admin/Cashier và kiểm tra dữ liệu bằng Data Annotations.

### 1. Nội dung thực hiện

- **Backend MiniSupermarket.API**
  - Cấu hình JWT Authentication và Swagger hỗ trợ nhập Bearer Token.
  - Tạo API đăng nhập tại `POST /api/auth/login`, trả về JWT token và vai trò người dùng.
  - Bảo vệ các API Danh mục và Khách hàng bằng `[Authorize]`.
  - Phân quyền theo vai trò:
    - **Admin:** được xem, tìm kiếm, thêm, sửa và xóa danh mục/khách hàng.
    - **Cashier:** được xem, tìm kiếm, thêm và sửa; không được xóa.
  - Bổ sung các endpoint kiểm tra quyền:
    - `GET /api/categories/admin-dashboard`: chỉ Admin.
    - `GET /api/categories/staff-pos`: Admin và Cashier.
  - Dùng Data Annotations để kiểm tra dữ liệu đầu vào; dữ liệu không hợp lệ trả về `400 Bad Request`.

- **Ứng dụng MiniSupermarket.WinForms**
  - Lưu JWT token và vai trò đăng nhập trong `SessionManager`.
  - Các yêu cầu API tự động gửi Bearer Token.
  - Hiển thị thông báo phù hợp khi gặp lỗi `400`, `401`, `403`, `404` hoặc không kết nối được API.
  - Sau khi đăng nhập thành công, mở các form Danh mục và Khách hàng.
  - Với tài khoản Cashier, nút Xóa khách hàng bị vô hiệu hóa và hiển thị “Xóa (Chỉ Admin)”.

### 2. Tài khoản kiểm thử

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Admin |
| `cashier` | `123456` | Cashier |

### 3. Hướng dẫn chạy chương trình

1. Mở `Mini-SuperMarket-phamthimy.slnx` bằng Visual Studio.
2. Đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` làm Multiple Startup Projects, chọn **Start** cho cả hai.
3. Nhấn **F5** để chạy.
4. API sử dụng địa chỉ `https://localhost:7298`; Swagger UI:  
   `https://localhost:7298/swagger/index.html`
5. Đăng nhập bằng một trong các tài khoản kiểm thử ở trên.

### 4. Kịch bản kiểm thử

- Gọi API Danh mục khi chưa đăng nhập: nhận `401 Unauthorized`.
- Đăng nhập bằng `cashier / 123456`:
  - Gọi `GET /api/categories/staff-pos`: nhận `200 OK`.
  - Gọi `GET /api/categories/admin-dashboard`: nhận `403 Forbidden`.
  - Thử xóa danh mục hoặc khách hàng: nhận `403 Forbidden`.
  - Thử thêm, sửa, tìm kiếm và xem dữ liệu: thao tác được theo quyền.
- Đăng nhập bằng `admin / 123456`:
  - Gọi `GET /api/categories/admin-dashboard`: nhận `200 OK`.
  - Có thể thực hiện đầy đủ các thao tác xem, tìm kiếm, thêm, sửa và xóa.
- Gửi dữ liệu khách hàng không hợp lệ, ví dụ số điện thoại không đủ 10 chữ số hoặc điểm tích lũy ngoài phạm vi: API trả `400 Bad Request`.
- Trên WinForms, kiểm tra thông báo lỗi khi API không kết nối được và kiểm tra nút Xóa bị khóa khi đăng nhập bằng Cashier.
