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

Migration `SeedHanaShop15Rows` cập nhật dữ liệu mẫu lên đủ 15 dòng mỗi bảng. Migration `UpdateHanaShopProductAndCustomerSeeds` cập nhật tên/giá 15 sản phẩm, địa chỉ khách hàng và đồng bộ `OrderDetails.UnitPrice` với `Orders.TotalAmount`. Không cần tạo migration lại nếu các migration này đã có trong source.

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
