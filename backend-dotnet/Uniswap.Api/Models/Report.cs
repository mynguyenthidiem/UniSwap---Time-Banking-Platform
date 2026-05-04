using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Uniswap.Api.Models;

[Table("reports")]
public class Report
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("booking_id")]
    public int BookingId { get; set; }

    [Column("reporter_id")]
    public int ReporterId { get; set; }

    [Column("reported_user_id")]
    public int ReportedUserId { get; set; }

    [Column("reason")]
    [MaxLength(50)]
    public string Reason { get; set; } = null!;

    [Column("detail", TypeName = "nvarchar(max)")]
    public string Detail { get; set; } = null!;

    [Column("status")]
    [MaxLength(20)]
    public string Status { get; set; } = "pending";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("BookingId")]
    public Booking? Booking { get; set; }

    [ForeignKey("ReporterId")]
    public User? Reporter { get; set; }

    [ForeignKey("ReportedUserId")]
    public User? ReportedUser { get; set; }
}
