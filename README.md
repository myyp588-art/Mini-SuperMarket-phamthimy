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
- 
# Thực hành Buổi 3 - EF Core Code-First và SQL Server

**Đề tài:** Tiệm Tạp hóa Mỹ phẩm Xách tay Hana Shop  
**Sinh viên:** Phạm Thị My - **MSSV:** 2124110219

## 1. Mục tiêu

Buổi 3 dùng EF Core Code-First để tạo và thao tác database SQL Server. Mô hình gồm đúng 6 bảng:

| Bảng | Quan hệ chính |
|---|---|
| `Users` | Tài khoản đăng nhập, vai trò Admin/Cashier |
| `Categories` | Danh mục sản phẩm |
| `Products` | Sản phẩm, có Barcode và FK tới Categories |
| `Customers` | Khách hàng, điểm và hạng thành viên |
| `Orders` | Hóa đơn, FK tới Customers và Users |
| `OrderDetails` | Chi tiết hóa đơn, FK tới Orders và Products |

Các khóa ngoại dùng `DeleteBehavior.Restrict`. Seed hiện có 15 bản ghi cho mỗi bảng; ID Categories 1–5 và khách hàng 1–3 được giữ lại. Địa chỉ khách hàng dùng tên phường TP. HCM theo danh sách trong yêu cầu Buổi 3.

## 2. Cấu hình SQL Server

Trong `MiniSupermarket.API/appsettings.json`, kiểm tra `ConnectionStrings:DefaultConnection` trỏ tới SQL Server của máy. Cấu hình mặc định:

```text
Server=localhost;Database=HanaShopDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

Nếu dùng SQL Server Express, thay `Server=localhost` thành `Server=localhost\SQLEXPRESS`.

## 3. Tạo/cập nhật database bằng migration

### Visual Studio Package Manager Console

1. Mở solution `Mini-SuperMarket-phamthimy.slnx`.
2. Mở **Tools → NuGet Package Manager → Package Manager Console**.
3. Chọn `MiniSupermarket.API` ở **Default project**. Không chọn WinForms làm project migration.
4. Chạy:

```powershell
Update-Database
```

### Dùng Terminal tại thư mục solution

```powershell
dotnet ef database update --project MiniSupermarket.API --startup-project MiniSupermarket.API
```

Migration mới `SeedHanaShop15Rows` cập nhật dữ liệu mẫu lên đủ 15 dòng mỗi bảng. Không cần tạo migration lại nếu migration này đã có trong source.

## 4. Chạy API và WinForms

1. Đảm bảo SQL Server đang chạy và `Update-Database` hoàn tất.
2. Trong Visual Studio đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` làm **Multiple Startup Projects** với action **Start**.
3. Nhấn **F5**. API dùng địa chỉ `https://localhost:7298`; Swagger ở `https://localhost:7298/swagger`.
4. Đăng nhập WinForms hoặc gọi API đăng nhập bằng một trong các tài khoản mẫu dưới đây. Tất cả mật khẩu mẫu là `123456`.

| Username | Vai trò hiện tại |
|---|---|
| `admin01`, `admin02`, `admin_backup`, `supervisor` | Admin |
| `cashier01`–`cashier06`, `ware01`–`ware05` | Cashier |

Vai trò chỉ dùng hai nhóm Admin/Cashier theo cấu hình hiện tại; tài khoản kho/giám sát không bổ sung RBAC Buổi 4. JWT Authentication, `SessionManager`, `FormLogin` và port API được giữ nguyên.

## 5. Kiểm tra dữ liệu trong SSMS

Kết nối tới database `HanaShopDb`, mở **New Query** và chạy:

```sql
USE HanaShopDb;

SELECT 'Users' AS TableName, COUNT(*) AS TotalRows FROM dbo.Users
UNION ALL SELECT 'Categories', COUNT(*) FROM dbo.Categories
UNION ALL SELECT 'Products', COUNT(*) FROM dbo.Products
UNION ALL SELECT 'Customers', COUNT(*) FROM dbo.Customers
UNION ALL SELECT 'Orders', COUNT(*) FROM dbo.Orders
UNION ALL SELECT 'OrderDetails', COUNT(*) FROM dbo.OrderDetails;

SELECT CustomerId, CustomerName, Address
FROM dbo.Customers
ORDER BY CustomerId;

SELECT o.OrderId, o.TotalAmount,
	   SUM(CAST(d.Quantity AS decimal(18, 2)) * d.UnitPrice) AS DetailTotal
FROM dbo.Orders AS o
JOIN dbo.OrderDetails AS d ON d.OrderId = o.OrderId
GROUP BY o.OrderId, o.TotalAmount
ORDER BY o.OrderId;
```

Sau khi migration thành công, truy vấn đếm phải hiển thị 15 dòng cho từng bảng; `TotalAmount` phải bằng `DetailTotal` cho mỗi hóa đơn.

## 6. Kiểm thử API

- Dùng `POST https://localhost:7298/api/auth/login` với JSON:

```json
{
  "username": "admin01",
  "password": "123456"
}
```

- Sao chép token nhận được, nhấn **Authorize** trên Swagger và nhập `Bearer <token>`.
- Thử các endpoint Categories/Customers. Request không có token phải bị từ chối; quyền thao tác vẫn theo chính sách Admin/Cashier hiện tại.

## 7. Phạm vi Buổi 3

Buổi này tập trung vào mô hình EF Core, migrations, quan hệ khóa ngoại và seed dữ liệu SQL Server. Không triển khai FormMainShell, phân quyền mới (RBAC Buổi 4), hay giao diện quản lý Orders/OrderDetails.

