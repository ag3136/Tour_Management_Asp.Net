using System.ComponentModel.DataAnnotations;

namespace Tour_Management.Domain.Entities;

/// <summary>
/// Represents a registered customer migrated from the legacy UserInfo table.
/// </summary>
public sealed class Customer
{
    public int Id { get; set; }

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Gender { get; set; }

    public DateTime? DateOfBirth { get; set; }

    [MaxLength(250)]
    public string? Street { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(100)]
    public string? State { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime? ModifiedDate { get; set; }

    public bool IsActive { get; set; } = true;

    [Required, MaxLength(256)]
    public string CreatedBy { get; set; } = "system";

    [MaxLength(256)]
    public string? ModifiedBy { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
