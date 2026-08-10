namespace TourManagement.Domain.Entities;
public sealed class TourPackage : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Place { get; set; } = string.Empty;
    public int Days { get; set; }
    public decimal Price { get; set; }
    public string Locations { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageFileName { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
