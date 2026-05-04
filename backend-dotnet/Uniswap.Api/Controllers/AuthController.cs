using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Uniswap.Api.Data;
using Uniswap.Api.DTOs;
using Uniswap.Api.Models;

namespace Uniswap.Api.Controllers;

[ApiController]
[Route("api")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    // POST /api/register
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Email) ||
            string.IsNullOrWhiteSpace(req.Password) ||
            string.IsNullOrWhiteSpace(req.Name))
        {
            return BadRequest(new { error = "Vui lòng điền đầy đủ thông tin" });
        }

        if (!req.Email.EndsWith("@eiu.edu.vn", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { error = "Chỉ chấp nhận email sinh viên @eiu.edu.vn" });
        }

        var role = req.Email.Equals("tai.au.cit23@eiu.edu.vn", StringComparison.OrdinalIgnoreCase)
            ? "admin" : "client";

        var exists = await _db.Users.AnyAsync(u => u.Email == req.Email);
        if (exists)
        {
            return BadRequest(new { error = "Email này đã được đăng ký!" });
        }

        var user = new User
        {
            Email = req.Email,
            Name = req.Name,
            Role = role,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return StatusCode(201, new { message = "Đăng ký thành công!", role });
    }

    // POST /api/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
        if (user == null)
        {
            return StatusCode(401, new { error = "Sai email hoặc mật khẩu" });
        }

        bool isMatch;
        try
        {
            isMatch = BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash);
        }
        catch
        {
            isMatch = false;
        }

        if (!isMatch)
        {
            return StatusCode(401, new { error = "Sai email hoặc mật khẩu" });
        }

        var token = GenerateToken(user.Id, user.Email, user.Role);
        return Ok(new { message = "Đăng nhập thành công", token, role = user.Role });
    }

    // POST /api/google-auth
    [HttpPost("google-auth")]
    public async Task<IActionResult> GoogleAuth([FromBody] GoogleAuthRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.AccessToken))
        {
            return BadRequest(new { error = "Thiếu access_token" });
        }

        string email;
        try
        {
            using var http = new HttpClient();
            http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", req.AccessToken);
            var googleRes = await http.GetFromJsonAsync<GoogleUserInfo>(
                "https://www.googleapis.com/oauth2/v3/userinfo");

            email = googleRes?.Email ?? string.Empty;
        }
        catch
        {
            return StatusCode(500, new { error = "Lỗi server khi xác thực Google!" });
        }

        if (string.IsNullOrEmpty(email))
        {
            return BadRequest(new { error = "Không lấy được email từ Google" });
        }

        if (!email.EndsWith("@eiu.edu.vn", StringComparison.OrdinalIgnoreCase))
        {
            return StatusCode(403, new { error = "Chỉ chấp nhận email sinh viên @eiu.edu.vn" });
        }

        var role = email.Equals("tai.au.cit23@eiu.edu.vn", StringComparison.OrdinalIgnoreCase)
            ? "admin" : "client";

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        int userId;

        if (user == null)
        {
            var newUser = new User
            {
                Email = email,
                PasswordHash = "GOOGLE_AUTH_NO_PASSWORD",
                Role = role,
                CreditsEarned = 2m,
                Name = email.Split('@')[0]
            };
            _db.Users.Add(newUser);
            await _db.SaveChangesAsync();
            userId = newUser.Id;
        }
        else
        {
            userId = user.Id;
        }

        var token = GenerateToken(userId, email, role);
        return Ok(new { message = "Google Auth thành công", token, role });
    }

    // GET /api/me
    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetMe()
    {
        var id = GetUserId();
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound(new { error = "User not found" });
        return Ok(user);
    }

    private string GenerateToken(int id, string email, string role)
    {
        var secret = _config["Jwt:Secret"] ?? "fallback_secret_change_me";
        var expiresMinutes = int.TryParse(_config["Jwt:ExpiresMinutes"], out var m) ? m : 60;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("id", id.ToString()),
            new Claim("email", email),
            new Claim("role", role)
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue("id") ?? "0");

    private class GoogleUserInfo
    {
        public string? Email { get; set; }
    }
}
