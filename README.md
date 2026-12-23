Hệ Thống Quản Lý Siêu Thị Mini (MiniSupermarket System)
Sinh viên thực hiện: Phạm Thị My
Mã SSV: 2124110219
Nội dung: Thực hành Buổi 1-4 - ASP.NET Core Web API, WinForms, JWT, RBAC và SQL Server EF Core Code-First
1. Cấu trúc Solution
MiniSupermarket.API: Backend RESTful Web API, JWT Authentication và EF Core SQL Server.
Models/: User.cs, Category.cs, Product.cs, Customer.cs, Order.cs, OrderDetail.cs.
Data/: SupermarketDbContext.cs, cấu hình quan hệ và seed dữ liệu Hana Shop.
Controllers/: AuthController.cs, CategoriesController.cs, CustomersController.cs, ProductsController.cs, OrdersController.cs, UsersController.cs, ReportsController.cs.
MiniSupermarket.WinForms: Ứng dụng Desktop Windows Forms gọi API qua HttpClient kèm Bearer token.
FormLogin.cs, SessionManager.cs, FormMainShell.cs, FormPOS.cs, FormOrders.cs, FormCategoryManagement.cs, FormProductManagement.cs, FormCustomerManagement.cs, FormUserManagement.cs, FormQuickReport.cs.
2. Hướng dẫn chạy dự án
Mở file Mini-SuperMarket-phamthimy.slnx bằng Visual Studio.
Chuột phải vào Solution -> Configure Startup Projects... -> chọn Multiple startup projects, đặt Start cho cả MiniSupermarket.API và MiniSupermarket.WinForms.
Nhấn F5 để khởi chạy Web API và WinForms. WinForms hiện FormLogin trước; đăng nhập thành công sẽ mở FormMainShell với menu theo vai trò.
## Thực hành Buổi 2 - Bảo mật JWT và phân quyền

**Sinh viên thực hiện:** Phạm Thị My  
**Mã số sinh viên:** 2124110219  
**Nội dung:** Tích hợp JWT, kiểm tra dữ liệu bằng Data Annotations; phân quyền Admin/Cashier được mở rộng thành RBAC Admin/Cashier/Warehouse ở Buổi 4.

### 1. Nội dung thực hiện

- **Backend MiniSupermarket.API**
  - Cấu hình JWT Authentication và Swagger hỗ trợ nhập Bearer Token.
  - Tạo API đăng nhập tại `POST /api/auth/login`, trả về JWT token và vai trò người dùng.
  - Bảo vệ các API Danh mục và Khách hàng bằng `[Authorize]`.
  - Phân quyền theo vai trò:
    - **Admin:** được xem, tìm kiếm, thêm, sửa và xóa; quản lý Users/Reports.
    - **Cashier:** POS và khách hàng; không được xóa khách hàng hay sửa sản phẩm.
    - **Warehouse:** danh mục và sản phẩm; không được bán hàng hay quản lý Users/Reports.
  - Bổ sung các endpoint kiểm tra quyền:
    - `GET /api/categories/admin-dashboard`: chỉ Admin.
    - `GET /api/categories/staff-pos`: Admin và Cashier.
  - Dùng Data Annotations để kiểm tra dữ liệu đầu vào; dữ liệu không hợp lệ trả về `400 Bad Request`.

- **Ứng dụng MiniSupermarket.WinForms**
  - Lưu JWT token và vai trò đăng nhập trong `SessionManager`.
  - Các yêu cầu API tự động gửi Bearer Token.
  - Hiển thị thông báo phù hợp khi gặp lỗi `400`, `401`, `403`, `404` hoặc không kết nối được API.
  - Sau khi đăng nhập thành công, mở FormMainShell và tự chọn màn hình theo vai trò.
  - Các menu không thuộc vai trò được ẩn; quyền thao tác vẫn được xác thực lại trên API.

### 2. Tài khoản kiểm thử

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| `admin01`, `admin02`, `admin_backup`, `supervisor` | `123456` | Admin |
| `cashier01`–`cashier06` | `123456` | Cashier |
| `ware01`–`ware05` | `123456` | Warehouse |

### 3. Hướng dẫn chạy chương trình

1. Mở `Mini-SuperMarket-phamthimy.slnx` bằng Visual Studio.
2. Đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` làm Multiple Startup Projects, chọn **Start** cho cả hai.
3. Nhấn **F5** để chạy.
4. API sử dụng địa chỉ `https://localhost:7298`; Swagger UI:  
   `https://localhost:7298/swagger/index.html`
5. Đăng nhập bằng một trong các tài khoản kiểm thử ở trên.

### 4. Kịch bản kiểm thử

- Gọi API Danh mục khi chưa đăng nhập: nhận `401 Unauthorized`.
- Đăng nhập bằng `cashier01 / 123456`: menu mặc định là POS; thanh toán được; truy cập Users, Reports hoặc sửa sản phẩm phải nhận `403 Forbidden`.
- Đăng nhập bằng `ware01 / 123456`: menu mặc định là Sản phẩm; quản lý sản phẩm/danh mục được; checkout, Users và Reports phải nhận `403 Forbidden`.
- Đăng nhập bằng `admin01 / 123456`: thấy đủ menu, màn hình mặc định là Danh mục; Users, Reports và các thao tác Admin được phép.
- Kiểm tra `GET /api/categories/staff-pos` cho Admin/Cashier và `GET /api/categories/admin-dashboard` chỉ cho Admin.
- Trên WinForms, kiểm tra nút Xóa khách hàng chỉ dành cho Admin và các menu bị ẩn theo vai trò.
- Gửi dữ liệu khách hàng không hợp lệ, ví dụ số điện thoại không đủ 10 chữ số hoặc điểm tích lũy ngoài phạm vi: API trả `400 Bad Request`.
- Trên WinForms, kiểm tra thông báo lỗi khi API không kết nối được và kiểm tra nút Xóa bị khóa khi đăng nhập bằng Cashier.
## Thực hành Buổi 3 - SQL Server và EF Core Code-First (Hana Shop)

**Sinh viên:** Phạm Thị My - **MSSV:** 2124110219. Backend dùng EF Core 10 và SQL Server; dữ liệu Categories/Customers được đọc ghi bất đồng bộ trực tiếp từ database thay vì danh sách RAM. Mô hình chuẩn gồm đúng 6 bảng:

| Bảng | Nội dung và quan hệ |
|---|---|
| `Users` | Tài khoản, mật khẩu PBKDF2, họ tên, vai trò, email, trạng thái hoạt động |
| `Categories` | Danh mục mỹ phẩm và hàng xách tay |
| `Products` | Barcode, tên, giá, tồn kho; FK tới Categories |
| `Customers` | Khách hàng và điểm/hạng thành viên |
| `Orders` | Hóa đơn; FK tùy chọn tới Customers và FK tới Users |
| `OrderDetails` | Chi tiết hóa đơn; FK tới Orders và Products |

Tất cả khóa chính dùng identity. Các quan hệ FK được cấu hình `DeleteBehavior.Restrict` để không tạo cascade-delete path vòng lặp. Unique index được đặt cho username, email, barcode và số điện thoại.

Data Seeding có đúng 15 bản ghi cho mỗi bảng: Users, Categories, Products, Customers, Orders và OrderDetails. Giữ nguyên ID Categories 1–5 và ba khách hàng ban đầu; 15 khách hàng dùng địa chỉ phường TP. HCM theo danh sách yêu cầu. Username gồm `admin01`, `admin02`, `cashier01`–`cashier06`, `ware01`–`ware05`, `admin_backup` và `supervisor`; mật khẩu đều là `123456` và được lưu dạng PBKDF2 hash. `admin01`, `admin02`, `admin_backup`, `supervisor` có vai trò Admin; `ware01`–`ware05` có vai trò Warehouse; các tài khoản `cashier01`–`cashier06` có vai trò Cashier. JWT, SessionManager, FormLogin và port `https://localhost:7298/api/` được giữ nguyên. Orders/OrderDetails có 15 bản ghi seed; FormPOS tạo hóa đơn và lưu chi tiết khi thanh toán.

### Cấu hình SQL Server

Mở `MiniSupermarket.API/appsettings.json` và chỉnh `ConnectionStrings:DefaultConnection` theo SQL Server đang cài. Cấu hình mặc định dùng Windows Authentication:

```json
"DefaultConnection": "Server=localhost;Database=HanaShopDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Nếu dùng SQL Server Express, thay `Server=localhost` thành `Server=localhost\\SQLEXPRESS`. Nếu dùng SQL Login, cấu hình `User Id` và `Password` trong máy cục bộ; không commit mật khẩu thật lên Git.

### Tạo database bằng Migration

Các tệp migration đã có trong thư mục `MiniSupermarket.API/Migrations`. Trong Visual Studio mở **Tools -> NuGet Package Manager -> Package Manager Console**, chọn `MiniSupermarket.API` ở **Default project**, rồi chạy:


```powershell
Update-Database
```

Migration `AddHanaShopCoreTables` tạo Users, Orders, OrderDetails và seed ban đầu. Migration `SeedHanaShopSampleData` và `SeedHanaShop15Rows` bổ sung dữ liệu mẫu; migration `UpdateHanaShopProductAndCustomerSeeds` cập nhật tên/giá 15 sản phẩm, địa chỉ chi tiết khách hàng và đồng bộ giá OrderDetails/Tổng hóa đơn. Chạy `Update-Database` để áp dụng các thay đổi lên database. ID Categories 1–5 và ID Customers 1–3 được giữ nguyên; các tài khoản mẫu được cập nhật theo danh sách 15 username ở trên.

Tất cả tài khoản mẫu dùng mật khẩu `123456`; mật khẩu trong database được lưu dưới dạng PBKDF2 hash.

Hoặc dùng terminal tại thư mục solution:

```powershell
dotnet ef database update --project MiniSupermarket.API
```

Khi thay đổi model trong tương lai, tạo migration mới bằng `Add-Migration TenMigrationMoi` (hoặc `dotnet ef migrations add TenMigrationMoi --project MiniSupermarket.API`), sau đó áp dụng bằng `Update-Database`. Commit migration vào Git để máy khác tạo cùng schema. Nếu chưa có lệnh `dotnet ef`, cài tool `dotnet-ef` phiên bản 10.x hoặc sử dụng Package Manager Console.

### Chạy và kiểm tra

1. Đảm bảo dịch vụ SQL Server đang chạy và connection string trỏ đúng instance.
2. Chạy `Update-Database` thành công trước khi khởi động API.
3. Chạy `MiniSupermarket.API`; Swagger tại `https://localhost:7298/swagger`.
4. Gọi `POST /api/auth/login` để lấy JWT, nhấn **Authorize** và nhập token Bearer.
5. Kiểm tra qua SSMS bằng `USE HanaShopDb; SELECT * FROM dbo.Users; SELECT * FROM dbo.Categories; SELECT * FROM dbo.Products; SELECT * FROM dbo.Customers; SELECT * FROM dbo.Orders; SELECT * FROM dbo.OrderDetails;`. Database mới sau khi chạy migration có 15 dòng trong từng bảng.
6. Trên Swagger đăng nhập `admin01 / 123456`, Authorize bằng JWT rồi kiểm tra GET Categories/Customers. Request chưa đăng nhập phải trả 401; Cashier gọi endpoint Admin hoặc DELETE phải trả 403. Kiểm tra POST/PUT dữ liệu không hợp lệ trả 400.
7. Khởi chạy WinForms sau khi API hoạt động, đăng nhập bằng tài khoản Admin, Cashier hoặc Warehouse trong danh sách ở trên và kiểm tra FormMainShell, POS, quản lý kho, khách hàng, Users và Reports theo vai trò.

Các bảng được lưu trong SQL Server database `HanaShopDb`.

## Thực hành Buổi 4 - Single-Form Shell, POS và RBAC
Sinh viên: Phạm Thị My - MSSV: 2124110219. 

### Kiến trúc giao diện

`FormMainShell` là cửa sổ duy nhất sau đăng nhập (1280 x 720, giữa màn hình), gồm sidebar, thanh tiêu đề hiển thị nhân viên/vai trò và vùng nội dung. Các màn hình được nhúng động vào vùng nội dung; khi chuyển màn hình, form con trước đó được đóng. `FormLogin` xác thực bằng JWT, `SessionManager` giữ phiên và đăng xuất xóa phiên rồi quay lại đăng nhập.

| Form con | Chức năng |
|---|---|
| `FormPOS` | Quét barcode, giỏ hàng, tìm khách hàng, thanh toán và ghi đơn hàng |
| `FormOrders` | Xem danh sách hóa đơn và chi tiết sản phẩm theo đơn hàng |
| `FormCategoryManagement` | CRUD danh mục hiện có |
| `FormProductManagement` | Tìm/lọc, thêm, sửa, xóa sản phẩm và cập nhật tồn kho |
| `FormCustomerManagement` | CRUD khách hàng hiện có |
| `FormQuickReport` | KPI đơn hàng, doanh thu và sản phẩm bán chạy theo ngày |
| `FormUserManagement` | Tạo tài khoản, đặt lại mật khẩu và khóa/mở tài khoản |

### Ma trận phân quyền

| Vai trò | Menu được phép | Màn hình mặc định |
|---|---|---|
| Admin | POS, Danh mục, Sản phẩm, Khách hàng, Báo cáo, Quản lý tài khoản | Danh mục |
| Cashier | POS, Khách hàng | POS |
| Warehouse | Danh mục, Sản phẩm | Sản phẩm |

Quyền được kiểm tra cả khi hiển thị menu/mở màn hình trong WinForms lẫn trên API bằng JWT `[Authorize]`. API cho phép tra barcode và thanh toán với Admin/Cashier, quản lý kho với Admin/Warehouse, còn Users và báo cáo chỉ Admin. Thanh toán dùng giá từ database, kiểm tra tồn kho trong transaction, lưu Orders/OrderDetails, trừ tồn kho và cộng 1 điểm cho mỗi 10.000 đồng vào tài khoản khách.

### Kiểm thử 15 tài khoản

Mật khẩu ban đầu của cả 15 tài khoản là `123456`:

- Admin (4): `admin01`, `admin02`, `admin_backup`, `supervisor`.
- Cashier (6): `cashier01`–`cashier06`.
- Warehouse (5): `ware01`–`ware05`.

Đăng nhập lần lượt bằng một tài khoản mỗi vai trò để kiểm tra menu và màn hình mặc định; xác nhận Cashier không gọi được API Users/Reports/Product mutation, Warehouse không gọi được checkout/Users/Reports, và chỉ Admin truy cập Users/Reports. Thử quét barcode còn hàng, thanh toán bằng số điện thoại trong danh sách khách, xác nhận đơn hàng/chi tiết được lưu, tồn kho giảm và điểm khách tăng. Chạy `Update-Database` hoặc `dotnet ef database update --project MiniSupermarket.API` trước khi thử để áp dụng seed Warehouse và các migration mới. `Bearer <token>`.


