namespace TourManagement.Application.DTOs;

/// <summary>
/// Data Transfer Object for creating/updating tours
/// </summary>
public class TourDto
{
    public int Id { get; set; }
    public string TourName { get; set; } = string.Empty;
    public string Place { get; set; } = string.Empty;
    public int Days { get; set; }
    public decimal Price { get; set; }
    public string Locations { get; set; } = string.Empty;
    public string TourInfo { get; set; } = string.Empty;
    public string PictureFileName { get; set; } = string.Empty;
}
