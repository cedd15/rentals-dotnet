using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rentals.API.Models;
using Rentals.API.Data;
using Rentals.API.DTOs;
using Microsoft.AspNetCore.Identity;
using Rentals.API.Services;
using Rentals.API.Common;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ITokenService _tokenService;

    public UsersController(AppDbContext context, IPasswordHasher<User> passwordHasher, ITokenService tokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    // POST: api/User
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterDto registerDto)
    {
        if (UserExists(registerDto.UserName))
        {
            return BadRequest(Constants.UserAlreadyExistsMessage);
        }

        var user = new User
        {
            UserName = registerDto.UserName,
            IsActive = true
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, registerDto.Password);

        _context.Users.Add(user);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException dbUpdateException)
        {
            if (dbUpdateException.InnerException?.Message.Contains("IX_Users_UserName") ?? false)
                return BadRequest(Constants.UserAlreadyExistsMessage);

            throw;
        }


        var (token, expiresAt) = _tokenService.GenerateToken(user);
        return Ok(new AuthResponse(token, expiresAt));
    }

    // POST: api/User
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginDto loginDto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == loginDto.UserName);

        if (user == null)
            return BadRequest(Constants.InvalidCredentialsMessage);

        var passwordHasherResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);

        if (passwordHasherResult == PasswordVerificationResult.Failed)
            return BadRequest(Constants.InvalidCredentialsMessage);

        var (token, expiresAt) = _tokenService.GenerateToken(user);
        return Ok(new AuthResponse(token, expiresAt));
    }

    // DELETE: api/User/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int? id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool UserExists(string username)
    {
        return _context.Users.Any(e => e.UserName == username);
    }
}
