namespace TourManagement.Application.DTOs;

/// <summary>
/// Data Transfer Object for user login
/// </summary>
public class UserLoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
