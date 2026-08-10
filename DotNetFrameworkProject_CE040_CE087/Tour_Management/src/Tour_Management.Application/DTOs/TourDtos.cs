using System.ComponentModel.DataAnnotations;

namespace Tour_Management.Application.DTOs;

public sealed record TourDto(int Id, string Name, string Place, int Days, decimal Price, string Locations, string Description, string? ImageFileName, bool IsActive);

public sealed class TourCreateDto
{
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(120)] public string Place { get; set; } = string.Empty;
    [Range(1, 365)] public int Days { get; set; }
    [Range(0.01, 999999.99)] public decimal Price { get; set; }
    [StringLength(500)] public string Locations { get; set; } = string.Empty;
    [StringLength(4000)] public string Description { get; set; } = string.Empty;
    [StringLength(260)] public string? ImageFileName { get; set; }
    public string CreatedBy { get; set; } = "system";
}

public sealed class TourUpdateDto
{
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(120)] public string Place { get; set; } = string.Empty;
    [Range(1, 365)] public int Days { get; set; }
    [Range(0.01, 999999.99)] public decimal Price { get; set; }
    [StringLength(500)] public string Locations { get; set; } = string.Empty;
    [StringLength(4000)] public string Description { get; set; } = string.Empty;
    [StringLength(260)] public string? ImageFileName { get; set; }
    public bool IsActive { get; set; } = true;
    public string ModifiedBy { get; set; } = "system";
}
