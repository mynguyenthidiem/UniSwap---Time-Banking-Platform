namespace Uniswap.Api.DTOs;

// Auth DTOs
public record RegisterRequest(string Email, string Password, string Name);
public record LoginRequest(string Email, string Password);
public record GoogleAuthRequest(string AccessToken);
public record AuthResponse(string Message, string Token, string Role);

// Profile update DTOs
public record UpdateProfileRequest(
    string? Name,
    int? Age,
    string? Status,
    string? Bio,
    string? Avatar,
    object? SkillsOffered,
    object? SkillsNeeded);

public record UpdatePasswordRequest(string CurrentPassword, string NewPassword);
public record UpdateAvatarRequest(string Avatar);

// Service DTOs
public record CreateServiceRequest(
    string Title,
    string? Description,
    string? Category,
    decimal Duration,
    decimal CreditsPerHour,
    decimal TotalCredits,
    string? Image);

// Booking DTOs
public record CreateBookingRequest(
    int ServiceId,
    int ProviderId,
    DateTime ScheduledDate,
    string? Message,
    decimal CreditsAmount);

// Review DTOs
public record CreateReviewRequest(
    int BookingId,
    int ReviewedUserId,
    int Rating,
    string? Comment);

// Report DTOs
public record CreateReportRequest(
    int BookingId,
    int ReportedUserId,
    string Reason,
    string Detail);

public record UpdateReportStatusRequest(string Status);
