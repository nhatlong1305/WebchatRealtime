using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebChat.Data;
using WebChat.Dtos;
using WebChat.Models;
using WebChat.Services;

namespace WebChat.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtTokenService _jwt;

    public AuthController(AppDbContext db, JwtTokenService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var email = (dto.Email ?? "").Trim().ToLower();
        var fullName = (dto.FullName ?? "").Trim();
        var password = dto.Password ?? "";

        if (string.IsNullOrWhiteSpace(fullName)) return BadRequest(new { message = "FullName is required." });
        if (string.IsNullOrWhiteSpace(email)) return BadRequest(new { message = "Email is required." });
        if (password.Length < 6) return BadRequest(new { message = "Password must be at least 6 characters." });

        var exists = await _db.Users.AnyAsync(x => x.Email == email);
        if (exists) return BadRequest(new { message = "Email already exists." });

        var user = new User
        {
            FullName = fullName,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = _jwt.CreateToken(user);
        return Ok(new
        {
            token,
            user = new { user.Id, user.FullName, user.Email }
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var email = (dto.Email ?? "").Trim().ToLower();
        var password = dto.Password ?? "";

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email);
        if (user == null) return Unauthorized(new { message = "Invalid credentials." });

        var ok = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        if (!ok) return Unauthorized(new { message = "Invalid credentials." });

        var token = _jwt.CreateToken(user);
        return Ok(new
        {
            token,
            user = new { user.Id, user.FullName, user.Email }
        });
    }
}
