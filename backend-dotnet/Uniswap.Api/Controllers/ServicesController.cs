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
public class ServicesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ServicesController(AppDbContext db) => _db = db;

    // GET /api/services
    [HttpGet("services")]
    public async Task<IActionResult> GetServices()
    {
        var bookedServiceIds = await _db.Bookings
            .Where(b => b.Status == "confirmed" || b.Status == "completed")
            .Select(b => b.ServiceId)
            .Distinct()
            .ToListAsync();

        var services = await _db.Services
            .Include(s => s.User)
            .Where(s => !bookedServiceIds.Contains(s.Id))
            .Select(s => new
            {
                s.Id,
                s.UserId,
                s.Title,
                s.Description,
                s.Category,
                s.CreditsPerHour,
                s.Duration,
                s.TotalCredits,
                s.Image,
                s.CreatedAt,
                provider_name = s.User!.Name,
                provider_avatar = s.User.Avatar,
                provider_rating = s.User.Rating,
                provider_total_reviews = s.User.TotalReviews,
                provider_status = s.User.Status,
                provider_verified = s.User.IsVerified,
                provider_credits_earned = s.User.CreditsEarned
            })
            .ToListAsync();

        return Ok(services);
    }

    // GET /api/services/{id}
    [HttpGet("services/{id:int}")]
    public async Task<IActionResult> GetService(int id)
    {
        var service = await _db.Services
            .Include(s => s.User)
            .Where(s => s.Id == id)
            .Select(s => new
            {
                s.Id,
                s.UserId,
                s.Title,
                s.Description,
                s.Category,
                s.CreditsPerHour,
                s.Duration,
                s.TotalCredits,
                s.Image,
                s.CreatedAt,
                provider_name = s.User!.Name,
                provider_avatar = s.User.Avatar,
                provider_rating = s.User.Rating,
                provider_total_reviews = s.User.TotalReviews,
                provider_status = s.User.Status,
                provider_verified = s.User.IsVerified,
                provider_credits_earned = s.User.CreditsEarned
            })
            .FirstOrDefaultAsync();

        if (service == null) return NotFound(new { error = "Service not found" });
        return Ok(service);
    }

    // GET /api/services/{id}/reviews
    [HttpGet("services/{id:int}/reviews")]
    public async Task<IActionResult> GetServiceReviews(int id)
    {
        var reviews = await _db.Reviews
            .Include(r => r.Reviewer)
            .Include(r => r.Booking)
            .Where(r => r.Booking!.ServiceId == id)
            .Select(r => new
            {
                r.Id,
                r.BookingId,
                r.ReviewerId,
                r.ReviewedUserId,
                r.Rating,
                r.Comment,
                r.CreatedAt,
                reviewer_name = r.Reviewer!.Name,
                reviewer_avatar = r.Reviewer.Avatar
            })
            .ToListAsync();

        return Ok(reviews);
    }

    // GET /api/my-services
    [HttpGet("my-services")]
    public async Task<IActionResult> GetMyServices()
    {
        var userId = GetUserId();
        var services = await _db.Services
            .Where(s => s.UserId == userId)
            .ToListAsync();
        return Ok(services);
    }

    // POST /api/services
    [HttpPost("services")]
    public async Task<IActionResult> CreateService([FromBody] CreateServiceRequest req)
    {
        var userId = GetUserId();
        var service = new Service
        {
            UserId = userId,
            Title = req.Title,
            Description = req.Description,
            Category = req.Category,
            Duration = req.Duration,
            CreditsPerHour = req.CreditsPerHour,
            TotalCredits = req.TotalCredits,
            Image = req.Image
        };

        _db.Services.Add(service);
        await _db.SaveChangesAsync();
        return StatusCode(201, new { id = service.Id });
    }

    // GET /api/users/{id}/services
    [HttpGet("users/{id:int}/services")]
    public async Task<IActionResult> GetUserServices(int id)
    {
        var services = await _db.Services
            .Include(s => s.User)
            .Where(s => s.UserId == id)
            .Select(s => new
            {
                s.Id,
                s.UserId,
                s.Title,
                s.Description,
                s.Category,
                s.CreditsPerHour,
                s.Duration,
                s.TotalCredits,
                s.Image,
                s.CreatedAt,
                provider_name = s.User!.Name,
                provider_avatar = s.User.Avatar,
                provider_rating = s.User.Rating,
                provider_total_reviews = s.User.TotalReviews
            })
            .ToListAsync();

        return Ok(services);
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue("id") ?? "0");
}
