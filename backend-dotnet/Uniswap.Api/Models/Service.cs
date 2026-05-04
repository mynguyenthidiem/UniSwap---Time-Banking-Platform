using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Uniswap.Api.Models;

[Table("services")]
public class Service
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("title")]
    [MaxLength(255)]
    public string Title { get; set; } = null!;

    [Column("description", TypeName = "nvarchar(max)")]
    public string? Description { get; set; }

    [Column("category")]
    [MaxLength(100)]
    public string? Category { get; set; }

    [Column("credits_per_hour", TypeName = "decimal(10,2)")]
    public decimal CreditsPerHour { get; set; }

    [Column("duration", TypeName = "decimal(5,2)")]
    public decimal Duration { get; set; }

    [Column("total_credits", TypeName = "decimal(10,2)")]
    public decimal TotalCredits { get; set; }

    [Column("image", TypeName = "nvarchar(max)")]
    public string? Image { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonIgnore]
    [ForeignKey("UserId")]
    public User? User { get; set; }

    [JsonIgnore]
    public ICollection<Booking> Bookings { get; set; } = [];
}
