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
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _db;

    public BookingsController(AppDbContext db) => _db = db;

    // GET /api/bookings/my-requests
    [HttpGet("bookings/my-requests")]
    public async Task<IActionResult> GetMyRequests()
    {
        var userId = GetUserId();

        var bookings = await _db.Bookings
            .Include(b => b.Service)
            .Include(b => b.Provider)
            .Where(b => b.RequesterId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new
            {
                b.Id,
                b.ServiceId,
                b.ProviderId,
                b.RequesterId,
                b.Status,
                b.ScheduledDate,
                b.Message,
                b.CreditsAmount,
                b.CreditsSettled,
                b.CreatedAt,
                service_title = b.Service!.Title,
                service_image = b.Service.Image,
                service_category = b.Service.Category,
                other_user_name = b.Provider!.Name,
                other_user_avatar = b.Provider.Avatar,
                has_reviewed = b.Reviews.Any(r => r.ReviewerId == userId) ? 1 : 0
            })
            .ToListAsync();

        return Ok(bookings);
    }

    // GET /api/bookings/my-offers
    [HttpGet("bookings/my-offers")]
    public async Task<IActionResult> GetMyOffers()
    {
        var userId = GetUserId();

        var bookings = await _db.Bookings
            .Include(b => b.Service)
            .Include(b => b.Requester)
            .Where(b => b.ProviderId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new
            {
                b.Id,
                b.ServiceId,
                b.ProviderId,
                b.RequesterId,
                b.Status,
                b.ScheduledDate,
                b.Message,
                b.CreditsAmount,
                b.CreditsSettled,
                b.CreatedAt,
                service_title = b.Service!.Title,
                service_image = b.Service.Image,
                service_category = b.Service.Category,
                other_user_name = b.Requester!.Name,
                other_user_avatar = b.Requester.Avatar,
                has_reviewed = b.Reviews.Any(r => r.ReviewerId == userId) ? 1 : 0
            })
            .ToListAsync();

        return Ok(bookings);
    }

    // POST /api/bookings
    [HttpPost("bookings")]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequest req)
    {
        var userId = GetUserId();
        var booking = new Booking
        {
            ServiceId = req.ServiceId,
            ProviderId = req.ProviderId,
            RequesterId = userId,
            ScheduledDate = req.ScheduledDate,
            Message = req.Message,
            CreditsAmount = req.CreditsAmount
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        return StatusCode(201, new { id = booking.Id });
    }

    // PATCH /api/bookings/{id}/{action}
    [HttpPatch("bookings/{id:int}/{action}")]
    public async Task<IActionResult> UpdateBookingStatus(int id, string action)
    {
        var statusMap = new Dictionary<string, string>
        {
            { "confirm", "confirmed" },
            { "cancel", "cancelled" },
            { "complete", "completed" }
        };

        if (!statusMap.TryGetValue(action, out var newStatus))
        {
            return BadRequest(new { error = "Invalid action" });
        }

        var booking = await _db.Bookings.FindAsync(id);
        if (booking == null) return NotFound(new { error = "Booking not found" });

        var oldStatus = booking.Status;
        booking.Status = newStatus;

        // ESCROW 1: confirm → hold credits from requester
        if (newStatus == "confirmed" && oldStatus == "pending")
        {
            var requester = await _db.Users.FindAsync(booking.RequesterId);
            if (requester != null)
            {
                requester.CreditsSpent += booking.CreditsAmount;
            }
        }

        // ESCROW 2: complete → credits_earned for provider (handled in reviews endpoint)
        // Left as no-op to match Node behavior (commented out in original)

        // ESCROW 3: cancel after confirmed → refund requester
        if (newStatus == "cancelled" && oldStatus == "confirmed")
        {
            var requester = await _db.Users.FindAsync(booking.RequesterId);
            if (requester != null)
            {
                requester.CreditsSpent -= booking.CreditsAmount;
            }
        }

        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue("id") ?? "0");
}
