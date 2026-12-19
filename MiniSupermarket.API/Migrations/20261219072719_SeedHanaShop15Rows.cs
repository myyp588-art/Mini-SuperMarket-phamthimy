using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedHanaShop15Rows : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 16);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 11, "Dưỡng môi", "Son dưỡng và sản phẩm chăm sóc môi nhập khẩu" },
                    { 12, "Chăm sóc tay & chân", "Kem dưỡng tay, chân và sản phẩm chăm sóc cơ thể" },
                    { 13, "Cà phê & trà nhập khẩu", "Cà phê, trà và thức uống đóng gói xách tay" },
                    { 14, "Vitamin & khoáng chất", "Thực phẩm bổ sung vitamin và khoáng chất" },
                    { 15, "Xịt thơm cơ thể", "Nước hoa và xịt thơm cơ thể chính hãng" }
                });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "Phường Sài Gòn, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "Phường Xuân Hòa, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "Phường Gò Vấp, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4,
                column: "Address",
                value: "Phường Chợ Lớn, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5,
                column: "Address",
                value: "Phường Tân Mỹ, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6,
                column: "Address",
                value: "Phường Thủ Đức, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                column: "Address",
                value: "Phường Tân Bình, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8,
                column: "Address",
                value: "Phường Bình Thạnh, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9,
                column: "Address",
                value: "Phường Diên Hồng, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10,
                column: "Address",
                value: "Phường Phú Nhuận, TP. HCM");

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 11, "Phường Bến Thành, TP. HCM", "Nguyễn Thị Lan", "Vàng", "0902233445", 320 },
                    { 12, "Phường An Đông, TP. HCM", "Trần Minh Khang", "Bạc", "0913344556", 75 },
                    { 13, "Phường Tân Sơn Nhất, TP. HCM", "Lê Thị Ngọc", "Chuẩn", "0924455667", 18 },
                    { 14, "Phường Hiệp Bình, TP. HCM", "Phạm Quốc Huy", "Vàng", "0935566778", 205 },
                    { 15, "Phường Cầu Kiệu, TP. HCM", "Hoàng Mỹ Duyên", "Bạc", "0946677889", 42 }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 2, "Son tint môi xách tay" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 3, "Dầu gội thảo mộc xách tay" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 5, "Nước yến bổ sung dưỡng chất" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 6, "Kem chống nắng phổ rộng" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 7, "Mặt nạ dưỡng da xách tay" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 8, "Nước hoa mini nhập khẩu" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 9, "Hộp đựng mỹ phẩm tiện ích" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 10, "Mì ly tiện lợi nhập khẩu" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 11, "Son dưỡng môi phục hồi" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 12, "Kem dưỡng tay hương hoa" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 13, "Cà phê hòa tan nhập khẩu" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 14, "Vitamin tổng hợp xách tay" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 15, "Xịt thơm cơ thể nhập khẩu" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "Email", "FullName", "Username" },
                values: new object[] { "admin01@hanashop.local", "Quản trị viên Hana Shop 01", "admin01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "Email", "FullName", "Password", "Role", "Username" },
                values: new object[] { "admin02@hanashop.local", "Quản trị viên Hana Shop 02", "PBKDF2-SHA256$120000$AAECAwQFBgcICQoLDA0ODw==$jolpzq3YokNtH5OvKaaTwkTrbGWTkJMPxIMvhsqrMw4=", "Admin", "admin02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "Email", "FullName", "Password", "Username" },
                values: new object[] { "cashier01@hanashop.local", "Nhân viên thu ngân 01", "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", "cashier01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "Email", "FullName", "Password", "Username" },
                values: new object[] { "cashier02@hanashop.local", "Nhân viên thu ngân 02", "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", "cashier02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "Email", "FullName", "Password", "Username" },
                values: new object[] { "cashier03@hanashop.local", "Nhân viên thu ngân 03", "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", "cashier03" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "Email", "FullName", "Password", "Username" },
                values: new object[] { "cashier04@hanashop.local", "Nhân viên thu ngân 04", "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", "cashier04" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "FullName", "IsActive", "Password", "Role", "Username" },
                values: new object[,]
                {
                    { 7, "cashier05@hanashop.local", "Nhân viên thu ngân 05", true, "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", "Cashier", "cashier05" },
                    { 8, "ware01@hanashop.local", "Nhân viên kho 01", true, "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", "Cashier", "ware01" },
                    { 9, "ware02@hanashop.local", "Nhân viên kho 02", true, "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", "Cashier", "ware02" },
                    { 10, "ware03@hanashop.local", "Nhân viên kho 03", true, "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", "Cashier", "ware03" },
                    { 11, "ware04@hanashop.local", "Nhân viên kho 04", true, "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", "Cashier", "ware04" },
                    { 12, "admin_backup@hanashop.local", "Quản trị viên dự phòng", true, "PBKDF2-SHA256$120000$AAECAwQFBgcICQoLDA0ODw==$jolpzq3YokNtH5OvKaaTwkTrbGWTkJMPxIMvhsqrMw4=", "Admin", "admin_backup" },
                    { 13, "cashier06@hanashop.local", "Nhân viên thu ngân 06", true, "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", "Cashier", "cashier06" },
                    { 14, "ware05@hanashop.local", "Nhân viên kho 05", true, "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", "Cashier", "ware05" },
                    { 15, "supervisor@hanashop.local", "Giám sát Hana Shop", true, "PBKDF2-SHA256$120000$AAECAwQFBgcICQoLDA0ODw==$jolpzq3YokNtH5OvKaaTwkTrbGWTkJMPxIMvhsqrMw4=", "Admin", "supervisor" }
                });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                column: "TotalAmount",
                value: 329000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                column: "TotalAmount",
                value: 259000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                column: "TotalAmount",
                value: 189000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                column: "TotalAmount",
                value: 99000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "TotalAmount", "UserId" },
                values: new object[] { 459000m, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                columns: new[] { "TotalAmount", "UserId" },
                values: new object[] { 179000m, 6 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "TotalAmount", "UserId" },
                values: new object[] { 399000m, 7 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "TotalAmount", "UserId" },
                values: new object[] { 249000m, 8 });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 9, 9, new DateTime(2026, 12, 9, 9, 0, 0, 0, DateTimeKind.Utc), "Completed", 219000m, 9 },
                    { 10, 10, new DateTime(2026, 12, 10, 9, 30, 0, 0, DateTimeKind.Utc), "Completed", 159000m, 10 },
                    { 11, 11, new DateTime(2026, 12, 11, 10, 0, 0, 0, DateTimeKind.Utc), "Completed", 299000m, 11 },
                    { 12, 12, new DateTime(2026, 12, 12, 10, 30, 0, 0, DateTimeKind.Utc), "Completed", 129000m, 12 },
                    { 13, 13, new DateTime(2026, 12, 13, 11, 0, 0, 0, DateTimeKind.Utc), "Completed", 89000m, 13 },
                    { 14, 14, new DateTime(2026, 12, 14, 11, 30, 0, 0, DateTimeKind.Utc), "Completed", 119000m, 14 },
                    { 15, 15, new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), "Completed", 69000m, 15 }
                });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                column: "OrderId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                column: "OrderId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "OrderId", "Quantity" },
                values: new object[] { 4, 1 });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                column: "OrderId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                columns: new[] { "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 6, 6, 1, 179000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 7, 7, 399000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 8, 8, 249000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 9, 9, 219000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                columns: new[] { "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 10, 10, 1, 159000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                columns: new[] { "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 11, 11, 1, 299000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 12, 12, 129000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 13, 13, 89000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                column: "OrderId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 15, 15, 69000m });

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 16, "8851234567906", 5, 159000m, "Nước yến bổ sung dưỡng chất", 24 },
                    { 17, "8809652582102", 6, 349000m, "Kem chống nắng phổ rộng", 19 },
                    { 18, "4901005123487", 10, 99000m, "Mì ly tiện lợi nhập khẩu", 42 }
                });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "Quận 1, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "Quận 3, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "Quận Gò Vấp, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4,
                column: "Address",
                value: "Quận 5, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5,
                column: "Address",
                value: "Quận 7, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6,
                column: "Address",
                value: "TP. Thủ Đức");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                column: "Address",
                value: "Quận Tân Bình, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8,
                column: "Address",
                value: "Quận Bình Thạnh, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9,
                column: "Address",
                value: "Quận 10, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10,
                column: "Address",
                value: "Quận Phú Nhuận, TP. HCM");

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                column: "OrderId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                column: "OrderId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "OrderId", "Quantity" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                column: "OrderId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                columns: new[] { "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 3, 13, 2, 89000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 4, 8, 249000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 4, 11, 299000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 5, 7, 399000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                columns: new[] { "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 5, 12, 2, 129000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                columns: new[] { "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 6, 9, 2, 219000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 6, 15, 69000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 7, 10, 159000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                column: "OrderId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 8, 16, 159000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                column: "TotalAmount",
                value: 588000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                column: "TotalAmount",
                value: 387000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                column: "TotalAmount",
                value: 637000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                column: "TotalAmount",
                value: 548000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "TotalAmount", "UserId" },
                values: new object[] { 657000m, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                columns: new[] { "TotalAmount", "UserId" },
                values: new object[] { 507000m, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "TotalAmount", "UserId" },
                values: new object[] { 278000m, 1 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "TotalAmount", "UserId" },
                values: new object[] { 258000m, 4 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 1, "Sữa rửa mặt COSRX Low pH" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 2, "Son tint môi xách tay" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 1, "Kem dưỡng ẩm gạo Hàn Quốc" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 1, "Toner dịu nhẹ rau má" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 1, "Serum vitamin C dưỡng sáng" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 2, "Phấn má hồng nhập khẩu" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 2, "Bảng màu mắt mini" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 2, "Chì kẻ mày tự nhiên" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 3, "Dầu gội thảo mộc xách tay" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 3, "Sữa tắm dưỡng ẩm hương hoa" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 4, "Snack rong biển nhập khẩu" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 4, "Kẹo trái cây Nhật Bản" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "CategoryId", "ProductName" },
                values: new object[] { 5, "Trà đào đóng chai nhập khẩu" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "Email", "FullName", "Username" },
                values: new object[] { "admin@hanashop.local", "Quản trị viên Hana Shop", "admin" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "Email", "FullName", "Password", "Role", "Username" },
                values: new object[] { "cashier@hanashop.local", "Nhân viên thu ngân Hana Shop", "PBKDF2-SHA256$120000$EBESExQVFhcYGRobHB0eHw==$KMdl/MPGlvakVdHqNIZprg1ZCvrn2wkQnMoZXQPdb5s=", "Cashier", "cashier" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "Email", "FullName", "Password", "Username" },
                values: new object[] { "cashier02@hanashop.local", "Nguyễn Thị Mai", "PBKDF2-SHA256$120000$ICEiIyQlJicoKSorLC0uLw==$kH12O5KBmUdvPkEebPaB8IeIKQP9iFdbvfqyGulM2S4=", "cashier02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "Email", "FullName", "Password", "Username" },
                values: new object[] { "cashier03@hanashop.local", "Trần Quốc Bảo", "PBKDF2-SHA256$120000$MDEyMzQ1Njc4OTo7PD0+Pw==$ljaCgWcMXH6591e2yC3kP6k2B9BGXbT7jeyNgpvPNus=", "cashier03" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "Email", "FullName", "Password", "Username" },
                values: new object[] { "cashier04@hanashop.local", "Phạm Ngọc Lan", "PBKDF2-SHA256$120000$QEFCQ0RFRkdISUpLTE1OTw==$xDpgVELSRBeCSkuHNoAB8xXNs1ThNXDWUsdICVOY7m0=", "cashier04" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "Email", "FullName", "Password", "Username" },
                values: new object[] { "cashier05@hanashop.local", "Lê Minh Anh", "PBKDF2-SHA256$120000$UFFSU1RVVldYWVpbXF1eXw==$8bFhwcKb8zRZwOsPe/kPDC7a6rflIkKZQsI5Xp8MKuk=", "cashier05" });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 16, 8, 18, 1, 99000m });

            migrationBuilder.DeleteData(table: "Orders", keyColumn: "OrderId", keyValue: 9);
            migrationBuilder.DeleteData(table: "Orders", keyColumn: "OrderId", keyValue: 10);
            migrationBuilder.DeleteData(table: "Orders", keyColumn: "OrderId", keyValue: 11);
            migrationBuilder.DeleteData(table: "Orders", keyColumn: "OrderId", keyValue: 12);
            migrationBuilder.DeleteData(table: "Orders", keyColumn: "OrderId", keyValue: 13);
            migrationBuilder.DeleteData(table: "Orders", keyColumn: "OrderId", keyValue: 14);
            migrationBuilder.DeleteData(table: "Orders", keyColumn: "OrderId", keyValue: 15);

            migrationBuilder.DeleteData(table: "Customers", keyColumn: "CustomerId", keyValue: 11);
            migrationBuilder.DeleteData(table: "Customers", keyColumn: "CustomerId", keyValue: 12);
            migrationBuilder.DeleteData(table: "Customers", keyColumn: "CustomerId", keyValue: 13);
            migrationBuilder.DeleteData(table: "Customers", keyColumn: "CustomerId", keyValue: 14);
            migrationBuilder.DeleteData(table: "Customers", keyColumn: "CustomerId", keyValue: 15);

            migrationBuilder.DeleteData(table: "Users", keyColumn: "UserId", keyValue: 7);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "UserId", keyValue: 8);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "UserId", keyValue: 9);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "UserId", keyValue: 10);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "UserId", keyValue: 11);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "UserId", keyValue: 12);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "UserId", keyValue: 13);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "UserId", keyValue: 14);
            migrationBuilder.DeleteData(table: "Users", keyColumn: "UserId", keyValue: 15);

            migrationBuilder.DeleteData(table: "Categories", keyColumn: "CategoryId", keyValue: 11);
            migrationBuilder.DeleteData(table: "Categories", keyColumn: "CategoryId", keyValue: 12);
            migrationBuilder.DeleteData(table: "Categories", keyColumn: "CategoryId", keyValue: 13);
            migrationBuilder.DeleteData(table: "Categories", keyColumn: "CategoryId", keyValue: 14);
            migrationBuilder.DeleteData(table: "Categories", keyColumn: "CategoryId", keyValue: 15);
        }
    }
}
