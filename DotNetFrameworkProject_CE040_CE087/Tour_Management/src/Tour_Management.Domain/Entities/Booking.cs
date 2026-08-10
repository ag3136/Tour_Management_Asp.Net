using System.ComponentModel.DataAnnotations;

namespace Tour_Management.Domain.Entities;

/// <summary>
/// Represents a tour booking placed by a customer.
/// </summary>
public sealed class Booking
{
    public int Id { get; set; }

    public int TourId { get; set; }

    public Tour? Tour { get; set; }

    public int? CustomerId { get; set; }

    public Customer? Customer { get; set; }

    [Required, MaxLength(150)]
    public string TourName { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Place { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    public DateTime BookingDate { get; set; } = DateTime.UtcNow;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime? ModifiedDate { get; set; }

    public bool IsActive { get; set; } = true;

    [Required, MaxLength(256)]
    public string CreatedBy { get; set; } = "system";

    [MaxLength(256)]
    public string? ModifiedBy { get; set; }
}
