namespace Rentals.API.DTOs
{
    public record RegisterDto(string UserName, string Password);
    public record LoginDto(string UserName, string Password);
    public record AuthResponse(string Token, DateTime ExpiresAtUtc);
}
