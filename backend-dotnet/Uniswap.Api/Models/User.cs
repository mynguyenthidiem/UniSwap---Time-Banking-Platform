using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Uniswap.Api.Models;

[Table("users")]
public class User
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("email")]
    [MaxLength(255)]
    public string Email { get; set; } = null!;

    [Column("name")]
    [MaxLength(255)]
    public string Name { get; set; } = null!;

    [Column("role")]
    [MaxLength(20)]
    public string Role { get; set; } = "client";

    [Column("age")]
    public int? Age { get; set; }

    [Column("status")]
    [MaxLength(255)]
    public string? Status { get; set; }

    [Column("avatar", TypeName = "nvarchar(max)")]
    public string? Avatar { get; set; }

    [Column("rating", TypeName = "decimal(3,2)")]
    public decimal Rating { get; set; } = 0m;

    [Column("total_reviews")]
    public int TotalReviews { get; set; } = 0;

    [Column("credits_earned", TypeName = "decimal(10,2)")]
    public decimal CreditsEarned { get; set; } = 5m;

    [Column("credits_spent", TypeName = "decimal(10,2)")]
    public decimal CreditsSpent { get; set; } = 0m;

    [Column("skills_offered", TypeName = "nvarchar(max)")]
    public string? SkillsOffered { get; set; }

    [Column("skills_needed", TypeName = "nvarchar(max)")]
    public string? SkillsNeeded { get; set; }

    [Column("bio", TypeName = "nvarchar(max)")]
    public string? Bio { get; set; }

    [Column("is_verified")]
    public bool IsVerified { get; set; } = false;

    [JsonIgnore]
    [Column("password_hash")]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = "$2b$10$vI8aWBnW3fID.ZQ4/zo1G.q1lRps.9cGLcZEiGDMVr5yUP1KUOYTa";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonIgnore]
    public ICollection<Service> Services { get; set; } = [];
    [JsonIgnore]
    public ICollection<Booking> ProvidedBookings { get; set; } = [];
    [JsonIgnore]
    public ICollection<Booking> RequestedBookings { get; set; } = [];
    [JsonIgnore]
    public ICollection<Review> ReviewsGiven { get; set; } = [];
    [JsonIgnore]
    public ICollection<Review> ReviewsReceived { get; set; } = [];
    [JsonIgnore]
    public ICollection<Report> ReportsFiled { get; set; } = [];
    [JsonIgnore]
    public ICollection<Report> ReportsAgainst { get; set; } = [];
}
