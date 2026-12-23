using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users.AsNoTracking().OrderBy(user => user.UserId)
                .Select(user => new UserDto(user.UserId, user.Username, user.FullName, user.Role, user.IsActive))
                .ToListAsync();
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserRequest request)
        {
            string username = request.Username.Trim();
            string role = NormalizeRole(request.Role);
            if (role.Length == 0)
            {
                return BadRequest(new { message = "Vai trò phải là Admin, Cashier hoặc Warehouse." });
            }
            if (await _context.Users.AnyAsync(user => user.Username == username))
            {
                return Conflict(new { message = "Tên đăng nhập đã tồn tại." });
            }

            var user = new User
            {
                Username = username,
                FullName = request.FullName.Trim(),
                Role = role,
                Email = username + "@hanashop.local",
                Password = PasswordHashing.Hash(request.Password, RandomNumberGenerator.GetBytes(16)),
                IsActive = true
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = user.UserId },
                new UserDto(user.UserId, user.Username, user.FullName, user.Role, user.IsActive));
        }

        [HttpPost("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, ResetPasswordRequest request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user is null) return NotFound(new { message = "Không tìm thấy tài khoản." });
            user.Password = PasswordHashing.Hash(request.NewPassword, RandomNumberGenerator.GetBytes(16));
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{id:int}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user is null) return NotFound(new { message = "Không tìm thấy tài khoản." });
            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Ok(new { user.UserId, user.IsActive });
        }

        private static string NormalizeRole(string role) => role.Trim().ToLowerInvariant() switch
        {
            "admin" => "Admin",
            "cashier" => "Cashier",
            "warehouse" => "Warehouse",
            _ => string.Empty
        };
    }

    public sealed record UserDto(int UserId, string Username, string FullName, string Role, bool IsActive);

    public sealed class CreateUserRequest
    {
        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(50)]
        public string Username { get; init; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(100)]
        public string FullName { get; init; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.MinLength(6), System.ComponentModel.DataAnnotations.StringLength(100)]
        public string Password { get; init; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Role { get; init; } = string.Empty;
    }

    public sealed class ResetPasswordRequest
    {
        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.MinLength(6), System.ComponentModel.DataAnnotations.StringLength(100)]
        public string NewPassword { get; init; } = string.Empty;
    }
}
