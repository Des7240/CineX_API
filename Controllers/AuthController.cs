using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CineX_API.Data;
using CineX_API.Models;
using Microsoft.AspNetCore.Mvc;
using CineX_API.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CineX_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly CineXDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(CineXDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        dto.Username = DomainValidation.Normalize(dto.Username)?.ToLowerInvariant() ?? string.Empty;
        dto.FullName = DomainValidation.Normalize(dto.FullName) ?? string.Empty;
        if (string.IsNullOrWhiteSpace(dto.Password)) return BadRequest(new { Message = "Mật khẩu không được để trống." });

        var existingUser = await _context.Users.AnyAsync(u => u.Username == dto.Username);
        if (existingUser)
            return BadRequest(new { Message = "Tên đăng nhập đã tồn tại" });

        var roleUpper = dto.Role.Trim().ToUpperInvariant();
        if (roleUpper != "SCREENWRITER" && roleUpper != "PRODUCER")
            return BadRequest(new { Message = "Vai trò không hợp lệ" });

        var user = new User
        {
            Username = dto.Username,
            FullName = dto.FullName,
            Role = roleUpper,
            PasswordHash = HashPassword(dto.Password),
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Đăng ký thành công" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        dto.Username = DomainValidation.Normalize(dto.Username)?.ToLowerInvariant() ?? string.Empty;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
        if (user == null)
            return Unauthorized(new { Message = "Tên đăng nhập hoặc mật khẩu không chính xác" });

        var hashedInput = HashPassword(dto.Password);
        if (user.PasswordHash != hashedInput)
            return Unauthorized(new { Message = "Tên đăng nhập hoặc mật khẩu không chính xác" });

        var token = GenerateJwtToken(user);

        return Ok(new
        {
            Token = token,
            Username = user.Username,
            FullName = user.FullName,
            Role = user.Role
        });
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLower();
    }

    private string GenerateJwtToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY") 
                        ?? _configuration["Jwt:SecretKey"] 
                        ?? "SuperSecretKeyForCineXProjectNeedToBeLongEnough2026!";
        
        var key = Encoding.UTF8.GetBytes(secretKey);
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("FullName", user.FullName)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? _configuration["Jwt:Issuer"] ?? "CineX_Issuer",
            Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? _configuration["Jwt:Audience"] ?? "CineX_Audience"
        };
        
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
