using System.ComponentModel.DataAnnotations;

namespace Tour_Management.Domain.Entities;

/// <summary>
/// Represents a travel tour offered by the system.
/// </summary>
public sealed class Tour
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Place { get; set; } = string.Empty;

    [Range(1, 365)]
    public int Days { get; set; }

    [Range(0.01, 999999.99)]
    public decimal Price { get; set; }

    [MaxLength(500)]
    public string Locations { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(260)]
    public string? ImageFileName { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime? ModifiedDate { get; set; }

    public bool IsActive { get; set; } = true;

    [Required, MaxLength(256)]
    public string CreatedBy { get; set; } = "system";

    [MaxLength(256)]
    public string? ModifiedBy { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
