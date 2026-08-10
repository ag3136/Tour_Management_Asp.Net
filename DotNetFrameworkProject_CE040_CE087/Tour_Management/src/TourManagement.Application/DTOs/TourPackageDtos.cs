namespace TourManagement.Application.DTOs;
public sealed record TourPackageDto(int Id, string Name, string Place, int Days, decimal Price, string Locations, string Description, string? ImageFileName);
public sealed record TourPackageCreateDto(string Name, string Place, int Days, decimal Price, string Locations, string Description, string? ImageFileName);
public sealed record TourPackageUpdateDto(string Name, string Place, int Days, decimal Price, string Locations, string Description, string? ImageFileName);
