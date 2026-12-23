using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ReportsController(SupermarketDbContext context) => _context = context;

        [HttpGet("quick")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateOnly date)
        {
            DateTime start = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            DateTime end = start.AddDays(1);
            var orders = _context.Orders.AsNoTracking()
                .Where(order => order.OrderDate >= start && order.OrderDate < end);
            int totalOrders = await orders.CountAsync();
            decimal totalRevenue = await orders.SumAsync(order => (decimal?)order.TotalAmount) ?? 0m;
            var bestSeller = await _context.OrderDetails.AsNoTracking()
                .Where(detail => detail.Order!.OrderDate >= start && detail.Order.OrderDate < end)
                .GroupBy(detail => new { detail.ProductId, detail.Product!.ProductName })
                .Select(group => new { group.Key.ProductName, Quantity = group.Sum(detail => detail.Quantity) })
                .OrderByDescending(item => item.Quantity)
                .ThenBy(item => item.ProductName)
                .Select(item => item.ProductName)
                .FirstOrDefaultAsync();

            return Ok(new { totalOrders, totalRevenue, bestSeller = bestSeller ?? "Chưa có dữ liệu" });
        }
    }
}
