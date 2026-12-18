using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Dtos
{
    public class LoginRequestDto
    {
        [Required, StringLength(50, MinimumLength = 1)]
        public string Username { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 1)]
        public string Password { get; set; } = string.Empty;
    }
}
