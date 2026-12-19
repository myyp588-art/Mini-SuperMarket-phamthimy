using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedHanaShopSampleData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 6, "Chống nắng", "Kem chống nắng và sản phẩm bảo vệ da" },
                    { 7, "Mặt nạ & Dưỡng môi", "Mặt nạ chăm sóc da và dưỡng môi xách tay" },
                    { 8, "Nước hoa & Chăm sóc cá nhân", "Nước hoa mini và sản phẩm chăm sóc cá nhân" },
                    { 9, "Đồ gia dụng tiện ích", "Vật dụng gia đình nhỏ gọn nhập khẩu" },
                    { 10, "Đồ ăn tiện lợi", "Mì, snack và thực phẩm tiện lợi xách tay" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "Quận 5, TP. HCM", "Phạm Thị D", "Vàng", "0921122334", 240 },
                    { 5, "Quận 7, TP. HCM", "Hoàng Văn E", "Bạc", "0932233445", 35 },
                    { 6, "TP. Thủ Đức", "Võ Thị F", "Chuẩn", "0943344556", 15 },
                    { 7, "Quận Tân Bình, TP. HCM", "Đặng Văn G", "Bạch Kim", "0954455667", 680 },
                    { 8, "Quận Bình Thạnh, TP. HCM", "Bùi Thị H", "Bạc", "0965566778", 90 },
                    { 9, "Quận 10, TP. HCM", "Đỗ Văn I", "Vàng", "0976677889", 125 },
                    { 10, "Quận Phú Nhuận, TP. HCM", "Ngô Thị K", "Chuẩn", "0987788990", 8 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 1, 9, 15, 0, 0, DateTimeKind.Utc), "Completed", 588000m, 1 },
                    { 2, 2, new DateTime(2026, 12, 2, 10, 30, 0, 0, DateTimeKind.Utc), "Completed", 387000m, 2 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 5, "8809652582096", 1, 459000m, "Kem dưỡng ẩm gạo Hàn Quốc", 18 },
                    { 6, "8809598455549", 1, 179000m, "Toner dịu nhẹ rau má", 32 },
                    { 7, "8809612854130", 1, 399000m, "Serum vitamin C dưỡng sáng", 15 },
                    { 8, "8809801234567", 2, 249000m, "Phấn má hồng nhập khẩu", 22 },
                    { 9, "8809801234574", 2, 219000m, "Bảng màu mắt mini", 16 },
                    { 10, "8809801234581", 2, 159000m, "Chì kẻ mày tự nhiên", 28 },
                    { 11, "8809456789012", 3, 299000m, "Dầu gội thảo mộc xách tay", 14 },
                    { 12, "8809456789029", 3, 129000m, "Sữa tắm dưỡng ẩm hương hoa", 35 },
                    { 13, "4901005123463", 4, 89000m, "Snack rong biển nhập khẩu", 45 },
                    { 14, "4901005123470", 4, 119000m, "Kẹo trái cây Nhật Bản", 38 },
                    { 15, "8851234567890", 5, 69000m, "Trà đào đóng chai nhập khẩu", 50 },
                    { 16, "8851234567906", 5, 159000m, "Nước yến bổ sung dưỡng chất", 24 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "FullName", "IsActive", "Password", "Role", "Username" },
                values: new object[,]
                {
                    { 3, "cashier02@hanashop.local", "Nguyễn Thị Mai", true, "PBKDF2-SHA256$120000$ICEiIyQlJicoKSorLC0uLw==$kH12O5KBmUdvPkEebPaB8IeIKQP9iFdbvfqyGulM2S4=", "Cashier", "cashier02" },
                    { 4, "cashier03@hanashop.local", "Trần Quốc Bảo", true, "PBKDF2-SHA256$120000$MDEyMzQ1Njc4OTo7PD0+Pw==$ljaCgWcMXH6591e2yC3kP6k2B9BGXbT7jeyNgpvPNus=", "Cashier", "cashier03" },
                    { 5, "cashier04@hanashop.local", "Phạm Ngọc Lan", true, "PBKDF2-SHA256$120000$QEFCQ0RFRkdISUpLTE1OTw==$xDpgVELSRBeCSkuHNoAB8xXNs1ThNXDWUsdICVOY7m0=", "Cashier", "cashier04" },
                    { 6, "cashier05@hanashop.local", "Lê Minh Anh", true, "PBKDF2-SHA256$120000$UFFSU1RVVldYWVpbXF1eXw==$8bFhwcKb8zRZwOsPe/kPDC7a6rflIkKZQsI5Xp8MKuk=", "Cashier", "cashier05" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, 329000m },
                    { 2, 1, 2, 1, 259000m },
                    { 3, 2, 3, 1, 189000m },
                    { 4, 2, 4, 2, 99000m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 3, 3, new DateTime(2026, 12, 3, 11, 45, 0, 0, DateTimeKind.Utc), "Completed", 637000m, 3 },
                    { 4, 4, new DateTime(2026, 12, 4, 13, 0, 0, 0, DateTimeKind.Utc), "Completed", 548000m, 4 },
                    { 5, 5, new DateTime(2026, 12, 5, 14, 15, 0, 0, DateTimeKind.Utc), "Completed", 657000m, 2 },
                    { 6, 6, new DateTime(2026, 12, 6, 15, 30, 0, 0, DateTimeKind.Utc), "Completed", 507000m, 3 },
                    { 7, 7, new DateTime(2026, 12, 7, 16, 45, 0, 0, DateTimeKind.Utc), "Completed", 278000m, 1 },
                    { 8, 8, new DateTime(2026, 12, 8, 17, 0, 0, 0, DateTimeKind.Utc), "Completed", 258000m, 4 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 17, "8809652582102", 6, 349000m, "Kem chống nắng phổ rộng", 19 },
                    { 18, "4901005123487", 10, 99000m, "Mì ly tiện lợi nhập khẩu", 42 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 5, 3, 5, 1, 459000m },
                    { 6, 3, 13, 2, 89000m },
                    { 7, 4, 8, 1, 249000m },
                    { 8, 4, 11, 1, 299000m },
                    { 9, 5, 7, 1, 399000m },
                    { 10, 5, 12, 2, 129000m },
                    { 11, 6, 9, 2, 219000m },
                    { 12, 6, 15, 1, 69000m },
                    { 13, 7, 10, 1, 159000m },
                    { 14, 7, 14, 1, 119000m },
                    { 15, 8, 16, 1, 159000m },
                    { 16, 8, 18, 1, 99000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);
        }
    }
}
