using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tour_Management.Domain.Entities;

/// <summary>
/// Represents a tour booking placed by a customer.
/// </summary>
[Table("bookings", Schema = "public")]
public sealed class Booking
{
    [Column("id", TypeName = "integer")]
    public int Id { get; set; }

    [Column("tour_id", TypeName = "integer")]
    public int TourId { get; set; }

    [ForeignKey(nameof(TourId))]
    public Tour? Tour { get; set; }

    [Column("customer_id", TypeName = "integer")]
    public int? CustomerId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public Customer? Customer { get; set; }

    [Required, MaxLength(150)]
    [Column("tour_name", TypeName = "character varying(150)")]
    public string TourName { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    [Column("place", TypeName = "character varying(120)")]
    public string Place { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(256)]
    [Column("email", TypeName = "character varying(256)")]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    [Column("first_name", TypeName = "character varying(100)")]
    public string FirstName { get; set; } = string.Empty;

    [Column("booking_date", TypeName = "timestamp with time zone")]
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;

    [Column("created_date", TypeName = "timestamp with time zone")]
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [Column("modified_date", TypeName = "timestamp with time zone")]
    public DateTime? ModifiedDate { get; set; }

    [Column("is_active", TypeName = "boolean")]
    public bool IsActive { get; set; } = true;

    [Required, MaxLength(256)]
    [Column("created_by", TypeName = "character varying(256)")]
    public string CreatedBy { get; set; } = "system";

    [MaxLength(256)]
    [Column("modified_by", TypeName = "character varying(256)")]
    public string? ModifiedBy { get; set; }
}
