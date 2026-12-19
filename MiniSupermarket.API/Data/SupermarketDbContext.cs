using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasIndex(user => user.Username).IsUnique();
            modelBuilder.Entity<User>().HasIndex(user => user.Email).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(product => product.Barcode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(customer => customer.PhoneNumber).IsUnique();

            modelBuilder.Entity<Product>()
                .HasOne(product => product.Category)
                .WithMany(category => category.Products)
                .HasForeignKey(product => product.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(order => order.Customer)
                .WithMany(customer => customer.Orders)
                .HasForeignKey(order => order.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(order => order.User)
                .WithMany(user => user.Orders)
                .HasForeignKey(order => order.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(detail => detail.Order)
                .WithMany(order => order.OrderDetails)
                .HasForeignKey(detail => detail.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(detail => detail.Product)
                .WithMany(product => product.OrderDetails)
                .HasForeignKey(detail => detail.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Customer>()
                .Property(customer => customer.RewardPoints)
                .HasDefaultValue(0);
            modelBuilder.Entity<Customer>()
                .Property(customer => customer.MembershipRank)
                .HasDefaultValue("Chuẩn");
            modelBuilder.Entity<User>()
                .Property(user => user.IsActive)
                .HasDefaultValue(true);
            modelBuilder.Entity<Order>()
                .Property(order => order.OrderDate)
                .HasDefaultValueSql("GETUTCDATE()");
            modelBuilder.Entity<Order>()
                .Property(order => order.Status)
                .HasDefaultValue("Pending");

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin01", Password = "PBKDF2-SHA256$120000$AAECAwQFBgcICQoLDA0ODw==$jolpzq3YokNtH5OvKaaTwkTrbGWTkJMPxIMvhsqrMw4=", FullName = "Quản trị viên Hana Shop 01", Role = "Admin", Email = "admin01@hanashop.local", IsActive = true },
                new User { UserId = 2, Username = "admin02", Password = "PBKDF2-SHA256$120000$AAECAwQFBgcICQoLDA0ODw==$jolpzq3YokNtH5OvKaaTwkTrbGWTkJMPxIMvhsqrMw4=", FullName = "Quản trị viên Hana Shop 02", Role = "Admin", Email = "admin02@hanashop.local", IsActive = true },
                new User { UserId = 3, Username = "cashier01", Password = "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", FullName = "Nhân viên thu ngân 01", Role = "Cashier", Email = "cashier01@hanashop.local", IsActive = true },
                new User { UserId = 4, Username = "cashier02", Password = "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", FullName = "Nhân viên thu ngân 02", Role = "Cashier", Email = "cashier02@hanashop.local", IsActive = true },
                new User { UserId = 5, Username = "cashier03", Password = "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", FullName = "Nhân viên thu ngân 03", Role = "Cashier", Email = "cashier03@hanashop.local", IsActive = true },
                new User { UserId = 6, Username = "cashier04", Password = "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", FullName = "Nhân viên thu ngân 04", Role = "Cashier", Email = "cashier04@hanashop.local", IsActive = true },
                new User { UserId = 7, Username = "cashier05", Password = "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", FullName = "Nhân viên thu ngân 05", Role = "Cashier", Email = "cashier05@hanashop.local", IsActive = true },
                new User { UserId = 8, Username = "ware01", Password = "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", FullName = "Nhân viên kho 01", Role = "Cashier", Email = "ware01@hanashop.local", IsActive = true },
                new User { UserId = 9, Username = "ware02", Password = "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", FullName = "Nhân viên kho 02", Role = "Cashier", Email = "ware02@hanashop.local", IsActive = true },
                new User { UserId = 10, Username = "ware03", Password = "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", FullName = "Nhân viên kho 03", Role = "Cashier", Email = "ware03@hanashop.local", IsActive = true },
                new User { UserId = 11, Username = "ware04", Password = "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", FullName = "Nhân viên kho 04", Role = "Cashier", Email = "ware04@hanashop.local", IsActive = true },
                new User { UserId = 12, Username = "admin_backup", Password = "PBKDF2-SHA256$120000$AAECAwQFBgcICQoLDA0ODw==$jolpzq3YokNtH5OvKaaTwkTrbGWTkJMPxIMvhsqrMw4=", FullName = "Quản trị viên dự phòng", Role = "Admin", Email = "admin_backup@hanashop.local", IsActive = true },
                new User { UserId = 13, Username = "cashier06", Password = "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", FullName = "Nhân viên thu ngân 06", Role = "Cashier", Email = "cashier06@hanashop.local", IsActive = true },
                new User { UserId = 14, Username = "ware05", Password = "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", FullName = "Nhân viên kho 05", Role = "Cashier", Email = "ware05@hanashop.local", IsActive = true },
                new User { UserId = 15, Username = "supervisor", Password = "PBKDF2-SHA256$120000$AAECAwQFBgcICQoLDA0ODw==$jolpzq3YokNtH5OvKaaTwkTrbGWTkJMPxIMvhsqrMw4=", FullName = "Giám sát Hana Shop", Role = "Admin", Email = "supervisor@hanashop.local", IsActive = true });

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Chăm sóc da", Description = "Sữa rửa mặt, toner, serum và kem dưỡng xách tay" },
                new Category { CategoryId = 2, CategoryName = "Trang điểm", Description = "Mỹ phẩm trang điểm chính hãng xách tay" },
                new Category { CategoryId = 3, CategoryName = "Chăm sóc tóc & cơ thể", Description = "Sản phẩm chăm sóc tóc, cơ thể và vệ sinh cá nhân" },
                new Category { CategoryId = 4, CategoryName = "Bánh kẹo xách tay", Description = "Bánh, kẹo và đồ ăn vặt nhập khẩu" },
                new Category { CategoryId = 5, CategoryName = "Đồ uống & Thực phẩm bổ sung", Description = "Đồ uống nhập khẩu và thực phẩm bổ sung" },
                new Category { CategoryId = 6, CategoryName = "Chống nắng", Description = "Kem chống nắng và sản phẩm bảo vệ da" },
                new Category { CategoryId = 7, CategoryName = "Mặt nạ & Dưỡng môi", Description = "Mặt nạ chăm sóc da và dưỡng môi xách tay" },
                new Category { CategoryId = 8, CategoryName = "Nước hoa & Chăm sóc cá nhân", Description = "Nước hoa mini và sản phẩm chăm sóc cá nhân" },
                new Category { CategoryId = 9, CategoryName = "Đồ gia dụng tiện ích", Description = "Vật dụng gia đình nhỏ gọn nhập khẩu" },
                new Category { CategoryId = 10, CategoryName = "Đồ ăn tiện lợi", Description = "Mì, snack và thực phẩm tiện lợi xách tay" },
                new Category { CategoryId = 11, CategoryName = "Dưỡng môi", Description = "Son dưỡng và sản phẩm chăm sóc môi nhập khẩu" },
                new Category { CategoryId = 12, CategoryName = "Chăm sóc tay & chân", Description = "Kem dưỡng tay, chân và sản phẩm chăm sóc cơ thể" },
                new Category { CategoryId = 13, CategoryName = "Cà phê & trà nhập khẩu", Description = "Cà phê, trà và thức uống đóng gói xách tay" },
                new Category { CategoryId = 14, CategoryName = "Vitamin & khoáng chất", Description = "Thực phẩm bổ sung vitamin và khoáng chất" },
                new Category { CategoryId = 15, CategoryName = "Xịt thơm cơ thể", Description = "Nước hoa và xịt thơm cơ thể chính hãng" });

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8809652582089", ProductName = "Tinh chất dưỡng da Beauty of Joseon", Price = 329000m, StockQuantity = 25, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8809598455532", ProductName = "Son tint môi xách tay", Price = 259000m, StockQuantity = 30, CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "8809612854123", ProductName = "Dầu gội thảo mộc xách tay", Price = 189000m, StockQuantity = 20, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "4901005123456", ProductName = "Bánh quy bơ nhập khẩu", Price = 99000m, StockQuantity = 40, CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "8809652582096", ProductName = "Nước yến bổ sung dưỡng chất", Price = 459000m, StockQuantity = 18, CategoryId = 5 },
                new Product { ProductId = 6, Barcode = "8809598455549", ProductName = "Kem chống nắng phổ rộng", Price = 179000m, StockQuantity = 32, CategoryId = 6 },
                new Product { ProductId = 7, Barcode = "8809612854130", ProductName = "Mặt nạ dưỡng da xách tay", Price = 399000m, StockQuantity = 15, CategoryId = 7 },
                new Product { ProductId = 8, Barcode = "8809801234567", ProductName = "Nước hoa mini nhập khẩu", Price = 249000m, StockQuantity = 22, CategoryId = 8 },
                new Product { ProductId = 9, Barcode = "8809801234574", ProductName = "Hộp đựng mỹ phẩm tiện ích", Price = 219000m, StockQuantity = 16, CategoryId = 9 },
                new Product { ProductId = 10, Barcode = "8809801234581", ProductName = "Mì ly tiện lợi nhập khẩu", Price = 159000m, StockQuantity = 28, CategoryId = 10 },
                new Product { ProductId = 11, Barcode = "8809456789012", ProductName = "Son dưỡng môi phục hồi", Price = 299000m, StockQuantity = 14, CategoryId = 11 },
                new Product { ProductId = 12, Barcode = "8809456789029", ProductName = "Kem dưỡng tay hương hoa", Price = 129000m, StockQuantity = 35, CategoryId = 12 },
                new Product { ProductId = 13, Barcode = "4901005123463", ProductName = "Cà phê hòa tan nhập khẩu", Price = 89000m, StockQuantity = 45, CategoryId = 13 },
                new Product { ProductId = 14, Barcode = "4901005123470", ProductName = "Vitamin tổng hợp xách tay", Price = 119000m, StockQuantity = 38, CategoryId = 14 },
                new Product { ProductId = 15, Barcode = "8851234567890", ProductName = "Xịt thơm cơ thể nhập khẩu", Price = 69000m, StockQuantity = 50, CategoryId = 15 });

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Phường Sài Gòn, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Phường Xuân Hòa, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Phường Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Thị D", PhoneNumber = "0921122334", Address = "Phường Chợ Lớn, TP. HCM", RewardPoints = 240, MembershipRank = "Vàng" },
                new Customer { CustomerId = 5, CustomerName = "Hoàng Văn E", PhoneNumber = "0932233445", Address = "Phường Tân Mỹ, TP. HCM", RewardPoints = 35, MembershipRank = "Bạc" },
                new Customer { CustomerId = 6, CustomerName = "Võ Thị F", PhoneNumber = "0943344556", Address = "Phường Thủ Đức, TP. HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 7, CustomerName = "Đặng Văn G", PhoneNumber = "0954455667", Address = "Phường Tân Bình, TP. HCM", RewardPoints = 680, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Thị H", PhoneNumber = "0965566778", Address = "Phường Bình Thạnh, TP. HCM", RewardPoints = 90, MembershipRank = "Bạc" },
                new Customer { CustomerId = 9, CustomerName = "Đỗ Văn I", PhoneNumber = "0976677889", Address = "Phường Diên Hồng, TP. HCM", RewardPoints = 125, MembershipRank = "Vàng" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thị K", PhoneNumber = "0987788990", Address = "Phường Phú Nhuận, TP. HCM", RewardPoints = 8, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 11, CustomerName = "Nguyễn Thị Lan", PhoneNumber = "0902233445", Address = "Phường Bến Thành, TP. HCM", RewardPoints = 320, MembershipRank = "Vàng" },
                new Customer { CustomerId = 12, CustomerName = "Trần Minh Khang", PhoneNumber = "0913344556", Address = "Phường An Đông, TP. HCM", RewardPoints = 75, MembershipRank = "Bạc" },
                new Customer { CustomerId = 13, CustomerName = "Lê Thị Ngọc", PhoneNumber = "0924455667", Address = "Phường Tân Sơn Nhất, TP. HCM", RewardPoints = 18, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 14, CustomerName = "Phạm Quốc Huy", PhoneNumber = "0935566778", Address = "Phường Hiệp Bình, TP. HCM", RewardPoints = 205, MembershipRank = "Vàng" },
                new Customer { CustomerId = 15, CustomerName = "Hoàng Mỹ Duyên", PhoneNumber = "0946677889", Address = "Phường Cầu Kiệu, TP. HCM", RewardPoints = 42, MembershipRank = "Bạc" });

            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, CustomerId = 1, UserId = 1, OrderDate = new DateTime(2026, 12, 1, 9, 15, 0, DateTimeKind.Utc), TotalAmount = 329000m, Status = "Completed" },
                new Order { OrderId = 2, CustomerId = 2, UserId = 2, OrderDate = new DateTime(2026, 12, 2, 10, 30, 0, DateTimeKind.Utc), TotalAmount = 259000m, Status = "Completed" },
                new Order { OrderId = 3, CustomerId = 3, UserId = 3, OrderDate = new DateTime(2026, 12, 3, 11, 45, 0, DateTimeKind.Utc), TotalAmount = 189000m, Status = "Completed" },
                new Order { OrderId = 4, CustomerId = 4, UserId = 4, OrderDate = new DateTime(2026, 12, 4, 13, 0, 0, DateTimeKind.Utc), TotalAmount = 99000m, Status = "Completed" },
                new Order { OrderId = 5, CustomerId = 5, UserId = 5, OrderDate = new DateTime(2026, 12, 5, 14, 15, 0, DateTimeKind.Utc), TotalAmount = 459000m, Status = "Completed" },
                new Order { OrderId = 6, CustomerId = 6, UserId = 6, OrderDate = new DateTime(2026, 12, 6, 15, 30, 0, DateTimeKind.Utc), TotalAmount = 179000m, Status = "Completed" },
                new Order { OrderId = 7, CustomerId = 7, UserId = 7, OrderDate = new DateTime(2026, 12, 7, 16, 45, 0, DateTimeKind.Utc), TotalAmount = 399000m, Status = "Completed" },
                new Order { OrderId = 8, CustomerId = 8, UserId = 8, OrderDate = new DateTime(2026, 12, 8, 17, 0, 0, DateTimeKind.Utc), TotalAmount = 249000m, Status = "Completed" },
                new Order { OrderId = 9, CustomerId = 9, UserId = 9, OrderDate = new DateTime(2026, 12, 9, 9, 0, 0, DateTimeKind.Utc), TotalAmount = 219000m, Status = "Completed" },
                new Order { OrderId = 10, CustomerId = 10, UserId = 10, OrderDate = new DateTime(2026, 12, 10, 9, 30, 0, DateTimeKind.Utc), TotalAmount = 159000m, Status = "Completed" },
                new Order { OrderId = 11, CustomerId = 11, UserId = 11, OrderDate = new DateTime(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc), TotalAmount = 299000m, Status = "Completed" },
                new Order { OrderId = 12, CustomerId = 12, UserId = 12, OrderDate = new DateTime(2026, 12, 12, 10, 30, 0, DateTimeKind.Utc), TotalAmount = 129000m, Status = "Completed" },
                new Order { OrderId = 13, CustomerId = 13, UserId = 13, OrderDate = new DateTime(2026, 12, 13, 11, 0, 0, DateTimeKind.Utc), TotalAmount = 89000m, Status = "Completed" },
                new Order { OrderId = 14, CustomerId = 14, UserId = 14, OrderDate = new DateTime(2026, 12, 14, 11, 30, 0, DateTimeKind.Utc), TotalAmount = 119000m, Status = "Completed" },
                new Order { OrderId = 15, CustomerId = 15, UserId = 15, OrderDate = new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc), TotalAmount = 69000m, Status = "Completed" });

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 329000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 259000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 1, UnitPrice = 189000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 1, UnitPrice = 99000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 1, UnitPrice = 459000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 1, UnitPrice = 179000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 1, UnitPrice = 399000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 1, UnitPrice = 249000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 1, UnitPrice = 219000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 1, UnitPrice = 159000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 1, UnitPrice = 299000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 1, UnitPrice = 129000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 1, UnitPrice = 89000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 1, UnitPrice = 119000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 1, UnitPrice = 69000m });
        }
    }
}
