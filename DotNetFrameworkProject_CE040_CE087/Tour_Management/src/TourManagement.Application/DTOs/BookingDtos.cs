namespace TourManagement.Application.DTOs;
public sealed record BookingDto(int Id, int TourPackageId, int? CustomerId, string TourName, string Place, string Email, string FirstName, DateTime BookingDate);
public sealed record BookingCreateDto(int TourPackageId, int? CustomerId, string TourName, string Place, string Email, string FirstName);
public sealed record BookingUpdateDto(int TourPackageId, int? CustomerId, string TourName, string Place, string Email, string FirstName);
