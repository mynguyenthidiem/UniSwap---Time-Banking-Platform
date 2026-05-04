using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Uniswap.Api.Models;

[Table("bookings")]
public class Booking
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("service_id")]
    public int ServiceId { get; set; }

    [Column("provider_id")]
    public int ProviderId { get; set; }

    [Column("requester_id")]
    public int RequesterId { get; set; }

    [Column("status")]
    [MaxLength(20)]
    public string Status { get; set; } = "pending";

    [Column("scheduled_date")]
    public DateTime ScheduledDate { get; set; }

    [Column("message", TypeName = "nvarchar(max)")]
    public string? Message { get; set; }

    [Column("credits_amount", TypeName = "decimal(10,2)")]
    public decimal CreditsAmount { get; set; }

    [Column("credits_settled")]
    public bool CreditsSettled { get; set; } = false;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("ServiceId")]
    public Service? Service { get; set; }

    [ForeignKey("ProviderId")]
    public User? Provider { get; set; }

    [ForeignKey("RequesterId")]
    public User? Requester { get; set; }

    public ICollection<Review> Reviews { get; set; } = [];
    public ICollection<Report> Reports { get; set; } = [];
}
