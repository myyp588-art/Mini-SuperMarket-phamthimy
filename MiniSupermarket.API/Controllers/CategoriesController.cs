using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CategoriesController : ControllerBase
    {
        private static readonly List<Category> _categories = new()
        {
            new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
            new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
            new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
            new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
            new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" }
        };

        [HttpGet]
        public IActionResult GetAll() => Ok(_categories);

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _categories.FirstOrDefault(item => item.CategoryId == id);
            return category is null ? NotFound(new { message = "Không tìm thấy nhóm hàng!" }) : Ok(category);
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
            }

            var result = _categories
                .Where(item => item.CategoryName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Category newCategory)
        {
            if (string.IsNullOrWhiteSpace(newCategory.CategoryName))
            {
                return BadRequest(new { message = "Tên không được trống!" });
            }

            newCategory.CategoryId = _categories.Count > 0 ? _categories.Max(item => item.CategoryId) + 1 : 1;
            _categories.Add(newCategory);
            return CreatedAtAction(nameof(GetById), new { id = newCategory.CategoryId }, newCategory);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Category updateCategory)
        {
            var category = _categories.FirstOrDefault(item => item.CategoryId == id);
            if (category is null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
            }

            category.CategoryName = updateCategory.CategoryName;
            category.Description = updateCategory.Description;
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var category = _categories.FirstOrDefault(item => item.CategoryId == id);
            if (category is null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
            }

            _categories.Remove(category);
            return NoContent();
        }

        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard() => Ok(new { message = "Chào mừng Admin!" });

        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos() => Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ." });
    }
}