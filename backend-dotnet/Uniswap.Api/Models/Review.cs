using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Uniswap.Api.Models;

[Table("reviews")]
public class Review
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("booking_id")]
    public int BookingId { get; set; }

    [Column("reviewer_id")]
    public int ReviewerId { get; set; }

    [Column("reviewed_user_id")]
    public int ReviewedUserId { get; set; }

    [Column("rating")]
    public int Rating { get; set; }

    [Column("comment", TypeName = "nvarchar(max)")]
    public string? Comment { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("BookingId")]
    public Booking? Booking { get; set; }

    [ForeignKey("ReviewerId")]
    public User? Reviewer { get; set; }

    [ForeignKey("ReviewedUserId")]
    public User? ReviewedUser { get; set; }
}
