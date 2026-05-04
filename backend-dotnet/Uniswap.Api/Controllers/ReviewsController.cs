using System.Security.Claims;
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
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReviewsController(AppDbContext db) => _db = db;

    // POST /api/reviews
    [HttpPost("reviews")]
    public async Task<IActionResult> CreateReview([FromBody] CreateReviewRequest req)
    {
        var userId = GetUserId();

        // Check already reviewed
        var existing = await _db.Reviews
            .AnyAsync(r => r.BookingId == req.BookingId && r.ReviewerId == userId);
        if (existing) return BadRequest(new { error = "Đã đánh giá rồi" });

        var review = new Review
        {
            BookingId = req.BookingId,
            ReviewerId = userId,
            ReviewedUserId = req.ReviewedUserId,
            Rating = req.Rating,
            Comment = req.Comment
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();

        // Update reviewer's rating aggregate
        var stats = await _db.Reviews
            .Where(r => r.ReviewedUserId == req.ReviewedUserId)
            .GroupBy(_ => 1)
            .Select(g => new { Avg = g.Average(r => (double)r.Rating), Count = g.Count() })
            .FirstOrDefaultAsync();

        if (stats != null)
        {
            var reviewedUser = await _db.Users.FindAsync(req.ReviewedUserId);
            if (reviewedUser != null)
            {
                reviewedUser.Rating = Math.Round((decimal)stats.Avg, 2);
                reviewedUser.TotalReviews = stats.Count;
                await _db.SaveChangesAsync();
            }
        }

        // Escrow settlement: if both sides reviewed → credit provider
        var booking = await _db.Bookings.FindAsync(req.BookingId);
        bool bothReviewed = false;
        if (booking != null)
        {
            var reviewerIds = await _db.Reviews
                .Where(r => r.BookingId == req.BookingId)
                .Select(r => r.ReviewerId)
                .ToListAsync();

            bothReviewed = reviewerIds.Contains(booking.RequesterId) &&
                           reviewerIds.Contains(booking.ProviderId);

            if (bothReviewed && !booking.CreditsSettled)
            {
                var provider = await _db.Users.FindAsync(booking.ProviderId);
                if (provider != null)
                {
                    provider.CreditsEarned += booking.CreditsAmount;
                }
                booking.CreditsSettled = true;
                await _db.SaveChangesAsync();
            }
        }

        return StatusCode(201, new
        {
            success = true,
            bothReviewed,
            message = bothReviewed ? "Credits đã cập nhật!" : "Đang chờ đối phương đánh giá..."
        });
    }

    // GET /api/users/{id}/reviews
    [HttpGet("users/{id:int}/reviews")]
    public async Task<IActionResult> GetUserReviews(int id)
    {
        var reviews = await _db.Reviews
            .Include(r => r.Reviewer)
            .Where(r => r.ReviewedUserId == id)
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

    // GET /api/my-reviews
    [HttpGet("my-reviews")]
    public async Task<IActionResult> GetMyReviews()
    {
        var userId = GetUserId();
        var reviews = await _db.Reviews
            .Include(r => r.Reviewer)
            .Where(r => r.ReviewedUserId == userId)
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

    private int GetUserId() =>
        int.Parse(User.FindFirstValue("id") ?? "0");
}
