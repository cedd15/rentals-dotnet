using System.ComponentModel.DataAnnotations;

namespace Rentals.API.DTOs
{
    public record RegisterDto(
        [Required]
        [StringLength(16, MinimumLength = 4, ErrorMessage = "Username must be between 4 and 16 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "Username can only contain letters, numbers, underscores, or hyphens.")]
            string UserName,

        [Required]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$",
            ErrorMessage = "Password must include uppercase, lowercase, a number, and a special character.")]
        string Password);
    public record LoginDto(string UserName, string Password);
    public record AuthResponse(string Token, DateTime ExpiresAtUtc);
}
