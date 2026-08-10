namespace TourManagement.Domain.Entities;
public sealed class Booking : BaseEntity
{
    public int TourPackageId { get; set; }
    public TourPackage? TourPackage { get; set; }
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public string TourName { get; set; } = string.Empty;
    public string Place { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;
}
