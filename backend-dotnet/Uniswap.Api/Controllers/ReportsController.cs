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
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReportsController(AppDbContext db) => _db = db;

    // POST /api/reports
    [HttpPost("reports")]
    public async Task<IActionResult> CreateReport([FromBody] CreateReportRequest req)
    {
        var userId = GetUserId();

        if (req.ReportedUserId == userId)
        {
            return BadRequest(new { error = "Không thể tự báo cáo chính mình" });
        }

        var existing = await _db.Reports
            .AnyAsync(r => r.BookingId == req.BookingId && r.ReporterId == userId);
        if (existing) return BadRequest(new { error = "Bạn đã báo cáo booking này rồi" });

        var report = new Report
        {
            BookingId = req.BookingId,
            ReporterId = userId,
            ReportedUserId = req.ReportedUserId,
            Reason = req.Reason,
            Detail = req.Detail
        };

        _db.Reports.Add(report);
        await _db.SaveChangesAsync();
        return StatusCode(201, new { success = true });
    }

    // GET /api/reports (admin only)
    [HttpGet("reports")]
    public async Task<IActionResult> GetReports()
    {
        if (GetUserRole() != "admin")
        {
            return StatusCode(403, new { error = "Không có quyền truy cập" });
        }

        var reports = await _db.Reports
            .Include(r => r.Reporter)
            .Include(r => r.ReportedUser)
            .Include(r => r.Booking)
                .ThenInclude(b => b!.Service)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new
            {
                r.Id,
                r.BookingId,
                r.ReporterId,
                r.ReportedUserId,
                r.Reason,
                r.Detail,
                r.Status,
                r.CreatedAt,
                reporter_name = r.Reporter!.Name,
                reporter_email = r.Reporter.Email,
                reporter_avatar = r.Reporter.Avatar,
                reported_name = r.ReportedUser!.Name,
                reported_email = r.ReportedUser.Email,
                reported_avatar = r.ReportedUser.Avatar,
                booking_credits = r.Booking!.CreditsAmount,
                service_title = r.Booking.Service!.Title,
                service_category = r.Booking.Service.Category
            })
            .ToListAsync();

        return Ok(reports);
    }

    // PATCH /api/reports/{id} (admin only)
    [HttpPatch("reports/{id:int}")]
    public async Task<IActionResult> UpdateReportStatus(int id, [FromBody] UpdateReportStatusRequest req)
    {
        if (GetUserRole() != "admin")
        {
            return StatusCode(403, new { error = "Không có quyền truy cập" });
        }

        var validStatuses = new[] { "pending", "reviewed", "resolved" };
        if (!validStatuses.Contains(req.Status))
        {
            return BadRequest(new { error = "Status không hợp lệ" });
        }

        var report = await _db.Reports.FindAsync(id);
        if (report == null) return NotFound(new { error = "Report not found" });

        report.Status = req.Status;
        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue("id") ?? "0");

    private string GetUserRole() =>
        User.FindFirstValue("role") ?? string.Empty;
}
