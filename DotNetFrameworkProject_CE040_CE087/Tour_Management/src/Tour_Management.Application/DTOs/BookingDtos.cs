using System.ComponentModel.DataAnnotations;

namespace Tour_Management.Application.DTOs;

public sealed record BookingDto(int Id, int TourId, string TourName, string Place, string Email, string FirstName, DateTime BookingDate, bool IsActive);

public sealed class BookingCreateDto
{
    [Range(1, int.MaxValue)] public int TourId { get; set; }
    [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = string.Empty;
    [Required, StringLength(100)] public string FirstName { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = "system";
}

public sealed class BookingUpdateDto
{
    [Range(1, int.MaxValue)] public int TourId { get; set; }
    [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = string.Empty;
    [Required, StringLength(100)] public string FirstName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string ModifiedBy { get; set; } = "system";
}
