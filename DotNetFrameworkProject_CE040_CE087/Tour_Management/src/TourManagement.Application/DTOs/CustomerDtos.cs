namespace TourManagement.Application.DTOs;
public sealed record CustomerDto(int Id, string Email, string FirstName, string LastName, string? Gender, DateOnly? DateOfBirth, string? Street, string? City, string? State);
public sealed record CustomerCreateDto(string Email, string FirstName, string LastName, string? Gender, DateOnly? DateOfBirth, string? Street, string? City, string? State);
public sealed record CustomerUpdateDto(string Email, string FirstName, string LastName, string? Gender, DateOnly? DateOfBirth, string? Street, string? City, string? State);
