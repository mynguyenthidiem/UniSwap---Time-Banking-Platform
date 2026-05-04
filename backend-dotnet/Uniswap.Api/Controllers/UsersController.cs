using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Uniswap.Api.Data;
using Uniswap.Api.DTOs;
using Uniswap.Api.Models;

namespace Uniswap.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db) => _db = db;

    // GET /api/users/{id}
    [HttpGet("users/{id:int}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound(new { error = "User not found" });
        return Ok(user);
    }

    // GET /api/admin/users (admin only)
    [HttpGet("admin/users")]
    public async Task<IActionResult> GetAllUsers()
    {
        if (!GetUserRole().Equals("admin", StringComparison.OrdinalIgnoreCase))
        {
            return StatusCode(403, new { error = "Không có quyền truy cập" });
        }

        var users = await _db.Users
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new
            {
                u.Id,
                u.Email,
                u.Name,
                u.Role,
                u.Age,
                u.Status,
                u.Avatar,
                u.Rating,
                u.TotalReviews,
                u.CreditsEarned,
                u.CreditsSpent,
                u.IsVerified,
                u.CreatedAt
            })
            .ToListAsync();

        return Ok(users);
    }

    // PATCH /api/me
    [HttpPatch("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateProfileRequest req)
    {
        var userId = GetUserId();
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound(new { error = "User not found" });

        if (req.Name != null) user.Name = req.Name;
        if (req.Age.HasValue) user.Age = req.Age;
        if (req.Status != null) user.Status = req.Status;
        if (req.Bio != null) user.Bio = req.Bio;
        if (req.Avatar != null) user.Avatar = req.Avatar;

        // Match Node behavior: JSON.stringify the arrays
        if (req.SkillsOffered != null)
        {
            user.SkillsOffered = req.SkillsOffered is JsonElement je
                ? je.GetRawText()
                : JsonSerializer.Serialize(req.SkillsOffered);
        }
        if (req.SkillsNeeded != null)
        {
            user.SkillsNeeded = req.SkillsNeeded is JsonElement je
                ? je.GetRawText()
                : JsonSerializer.Serialize(req.SkillsNeeded);
        }

        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

    // PATCH /api/me/password
    [HttpPatch("me/password")]
    public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordRequest req)
    {
        var userId = GetUserId();
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound(new { error = "User not found" });

        if (user.PasswordHash == "GOOGLE_AUTH_NO_PASSWORD")
        {
            return BadRequest(new { error = "Tài khoản Google không thể đổi mật khẩu" });
        }

        bool isMatch;
        try
        {
            isMatch = BCrypt.Net.BCrypt.Verify(req.CurrentPassword, user.PasswordHash);
        }
        catch
        {
            isMatch = false;
        }

        if (!isMatch) return BadRequest(new { error = "Mật khẩu hiện tại không đúng" });

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

    // PATCH /api/me/avatar
    [HttpPatch("me/avatar")]
    public async Task<IActionResult> UpdateAvatar([FromBody] UpdateAvatarRequest req)
    {
        var userId = GetUserId();
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound(new { error = "User not found" });

        user.Avatar = req.Avatar;
        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue("id") ?? "0");

    private string GetUserRole() =>
        User.FindFirstValue("role") ?? string.Empty;
}
