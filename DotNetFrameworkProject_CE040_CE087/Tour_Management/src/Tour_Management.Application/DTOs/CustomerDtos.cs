using System.ComponentModel.DataAnnotations;

namespace Tour_Management.Application.DTOs;

public sealed record CustomerDto(int Id, string Email, string FirstName, string LastName, string? Gender, DateTime? DateOfBirth, string? Street, string? City, string? State, bool IsActive);

public sealed class CustomerCreateDto
{
    [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = string.Empty;
    [Required, StringLength(100)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(100)] public string LastName { get; set; } = string.Empty;
    [StringLength(30)] public string? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    [StringLength(250)] public string? Street { get; set; }
    [StringLength(100)] public string? City { get; set; }
    [StringLength(100)] public string? State { get; set; }
    public string Password { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = "system";
}

public sealed class CustomerUpdateDto
{
    [Required, StringLength(100)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(100)] public string LastName { get; set; } = string.Empty;
    [StringLength(30)] public string? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    [StringLength(250)] public string? Street { get; set; }
    [StringLength(100)] public string? City { get; set; }
    [StringLength(100)] public string? State { get; set; }
    public bool IsActive { get; set; } = true;
    public string ModifiedBy { get; set; } = "system";
}
