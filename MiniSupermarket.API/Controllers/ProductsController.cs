using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? categoryId)
        {
            var query = _context.Products.AsNoTracking();
            if (categoryId.HasValue)
            {
                query = query.Where(product => product.CategoryId == categoryId.Value);
            }

            return Ok(await query.OrderBy(product => product.ProductName).Select(product => new ProductDto(
                product.ProductId, product.Barcode, product.ProductName, product.Price, product.StockQuantity, product.CategoryId)).ToListAsync());
        }

        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var product = await _context.Products.AsNoTracking()
                .Where(item => item.Barcode == barcode.Trim())
                .Select(item => new ProductDto(item.ProductId, item.Barcode, item.ProductName, item.Price, item.StockQuantity, item.CategoryId))
                .FirstOrDefaultAsync();
            return product is null ? NotFound(new { message = "Không tìm thấy sản phẩm với mã vạch này." }) : Ok(product);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create(ProductInput input)
        {
            if (!await _context.Categories.AnyAsync(category => category.CategoryId == input.CategoryId))
            {
                return BadRequest(new { message = "Danh mục sản phẩm không tồn tại." });
            }
            if (await _context.Products.AnyAsync(product => product.Barcode == input.Barcode.Trim()))
            {
                return Conflict(new { message = "Mã vạch đã được sử dụng." });
            }

            var product = new Product
            {
                Barcode = input.Barcode.Trim(), ProductName = input.ProductName.Trim(), Price = input.Price,
                StockQuantity = input.StockQuantity, CategoryId = input.CategoryId
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetByBarcode), new { barcode = product.Barcode }, product);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, ProductInput input)
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null) return NotFound(new { message = "Không tìm thấy sản phẩm." });
            if (!await _context.Categories.AnyAsync(category => category.CategoryId == input.CategoryId))
            {
                return BadRequest(new { message = "Danh mục sản phẩm không tồn tại." });
            }
            if (await _context.Products.AnyAsync(item => item.ProductId != id && item.Barcode == input.Barcode.Trim()))
            {
                return Conflict(new { message = "Mã vạch đã được sử dụng." });
            }

            product.Barcode = input.Barcode.Trim();
            product.ProductName = input.ProductName.Trim();
            product.Price = input.Price;
            product.StockQuantity = input.StockQuantity;
            product.CategoryId = input.CategoryId;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null) return NotFound(new { message = "Không tìm thấy sản phẩm." });
            if (await _context.OrderDetails.AnyAsync(detail => detail.ProductId == id))
            {
                return Conflict(new { message = "Sản phẩm đã có trong hóa đơn và không thể xóa." });
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    public sealed record ProductDto(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity, int CategoryId);

    public sealed class ProductInput
    {
        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(50)]
        public string Barcode { get; init; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(150)]
        public string ProductName { get; init; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal Price { get; init; }

        [System.ComponentModel.DataAnnotations.Range(0, int.MaxValue)]
        public int StockQuantity { get; init; }

        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int CategoryId { get; init; }
    }
}
