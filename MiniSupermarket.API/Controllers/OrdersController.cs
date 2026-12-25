using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context) => _context = context;

        [HttpGet]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _context.Orders.AsNoTracking()
                .OrderByDescending(order => order.OrderDate)
                .Select(order => new OrderSummaryDto(
                    order.OrderId,
                    order.OrderDate,
                    order.TotalAmount,
                    order.Status,
                    order.Customer == null ? "Khách lẻ" : order.Customer.CustomerName,
                    order.Customer == null ? null : order.Customer.PhoneNumber,
                    order.User == null ? "" : order.User.Username))
                .ToListAsync();
            return Ok(orders);
        }

        [HttpGet("{id:int}/details")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            if (!await _context.Orders.AnyAsync(order => order.OrderId == id))
            {
                return NotFound(new { message = "Không tìm thấy đơn hàng." });
            }

            var details = await _context.OrderDetails.AsNoTracking()
                .Where(detail => detail.OrderId == id)
                .OrderBy(detail => detail.OrderDetailId)
                .Select(detail => new OrderDetailDto(
                    detail.OrderDetailId,
                    detail.ProductId,
                    detail.Product == null ? "" : detail.Product.Barcode,
                    detail.Product == null ? "" : detail.Product.ProductName,
                    detail.Quantity,
                    detail.UnitPrice,
                    detail.Quantity * detail.UnitPrice))
                .ToListAsync();
            return Ok(details);
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout(CheckoutRequest request)
        {
            if (request.Items is null || request.Items.Count == 0 || request.Items.Count > 200
                || request.Items.Any(item => item is null || item.ProductId < 1 || item.Quantity is < 1 or > 1_000_000))
            {
                return BadRequest(new { message = "Giỏ hàng phải có từ 1 đến 200 sản phẩm với mã và số lượng hợp lệ." });
            }

            string? username = User.FindFirstValue(ClaimTypes.Name);
            var cashier = await _context.Users.SingleOrDefaultAsync(user => user.Username == username && user.IsActive);
            if (cashier is null)
            {
                return Unauthorized(new { message = "Tài khoản nhân viên không còn hoạt động." });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var requestedItems = request.Items
                .GroupBy(item => item.ProductId)
                .Select(group => new { ProductId = group.Key, Quantity = group.Sum(item => item.Quantity) })
                .ToList();

            var products = await _context.Products
                .Where(product => requestedItems.Select(item => item.ProductId).Contains(product.ProductId))
                .ToDictionaryAsync(product => product.ProductId);
            if (products.Count != requestedItems.Count)
            {
                return BadRequest(new { message = "Một hoặc nhiều sản phẩm không còn tồn tại." });
            }
            foreach (var item in requestedItems)
            {
                if (products[item.ProductId].StockQuantity < item.Quantity)
                {
                    return Conflict(new { message = $"Tồn kho {products[item.ProductId].ProductName} không đủ." });
                }
            }

            Customer? customer = null;
            if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
            {
                customer = await _context.Customers.SingleOrDefaultAsync(item => item.PhoneNumber == request.CustomerPhone.Trim());
                if (customer is null)
                {
                    return BadRequest(new { message = "Không tìm thấy khách hàng theo số điện thoại." });
                }
            }

            decimal total = requestedItems.Sum(item => products[item.ProductId].Price * item.Quantity);
            if (total > 9_999_999_999_999_999.99m)
            {
                return BadRequest(new { message = "Tổng hóa đơn vượt quá giới hạn lưu trữ." });
            }
            if (request.CashReceived < total)
            {
                return BadRequest(new { message = "Số tiền khách đưa chưa đủ thanh toán." });
            }

            var order = new Order
            {
                UserId = cashier.UserId,
                CustomerId = customer?.CustomerId,
                Customer = customer,
                OrderDate = DateTime.UtcNow,
                TotalAmount = total,
                Status = "Completed"
            };

            foreach (var item in requestedItems)
            {
                Product product = products[item.ProductId];
                product.StockQuantity -= item.Quantity;
                order.OrderDetails.Add(new OrderDetail
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });
            }

            if (customer is not null)
            {
                int earnedPoints = (int)Math.Min(1_000_000m, total / 10_000m);
                customer.RewardPoints = Math.Min(1_000_000, customer.RewardPoints + earnedPoints);
            }
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok(new CheckoutResponse(order.OrderId, total, customer?.RewardPoints, request.CashReceived - total));
        }
    }

    public sealed record OrderSummaryDto(int OrderId, DateTime OrderDate, decimal TotalAmount, string Status, string? CustomerName, string? CustomerPhone, string? CashierName);

    public sealed record OrderDetailDto(int OrderDetailId, int ProductId, string Barcode, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

    public sealed class CheckoutRequest
    {
        public string? CustomerPhone { get; init; }

        [System.ComponentModel.DataAnnotations.Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal CashReceived { get; init; }

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MinLength(1)]
        [System.ComponentModel.DataAnnotations.MaxLength(200)]
        public List<CheckoutItem> Items { get; init; } = new();
    }

    public sealed class CheckoutItem
    {
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int ProductId { get; init; }

        [System.ComponentModel.DataAnnotations.Range(1, 1_000_000)]
        public int Quantity { get; init; }
    }

    public sealed record CheckoutResponse(int OrderId, decimal TotalAmount, int? CustomerRewardPoints, decimal ChangeAmount);
}
