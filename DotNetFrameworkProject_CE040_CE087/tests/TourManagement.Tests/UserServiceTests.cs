using Microsoft.Extensions.Logging;
using Moq;
using TourManagement.Application.DTOs;
using TourManagement.Application.Interfaces;
using TourManagement.Application.Services;
using TourManagement.Domain.Entities;
using Xunit;

namespace TourManagement.Tests;

/// <summary>
/// Unit tests for UserService
/// </summary>
public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly Mock<ILogger<UserService>> _mockLogger;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _mockLogger = new Mock<ILogger<UserService>>();
        _userService = new UserService(_mockUserRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetUserByIdAsync_ReturnsUser_WhenUserExists()
    {
        // Arrange
        var userId = 1;
        var expectedUser = new User { Id = userId, Email = "test@example.com" };
        _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId))
            .ReturnsAsync(expectedUser);

        // Act
        var result = await _userService.GetUserByIdAsync(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(userId, result.Id);
        Assert.Equal("test@example.com", result.Email);
    }

    [Fact]
    public async Task RegisterUserAsync_CreatesUser_WhenEmailIsUnique()
    {
        // Arrange
        var dto = new UserRegistrationDto
        {
            Email = "newuser@example.com",
            FirstName = "John",
            LastName = "Doe",
            Password = "password123"
        };

        _mockUserRepository.Setup(repo => repo.GetByEmailAsync(dto.Email))
            .ReturnsAsync((User?)null);
        
        _mockUserRepository.Setup(repo => repo.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User user) => user);

        // Act
        var result = await _userService.RegisterUserAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.Email, result.Email);
        Assert.Equal(dto.FirstName, result.FirstName);
    }

    [Fact]
    public async Task RegisterUserAsync_ThrowsException_WhenEmailExists()
    {
        // Arrange
        var dto = new UserRegistrationDto
        {
            Email = "existing@example.com",
            FirstName = "John",
            LastName = "Doe"
        };

        var existingUser = new User { Id = 1, Email = dto.Email };
        _mockUserRepository.Setup(repo => repo.GetByEmailAsync(dto.Email))
            .ReturnsAsync(existingUser);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _userService.RegisterUserAsync(dto));
    }

    [Fact]
    public async Task ValidateUserCredentialsAsync_ReturnsTrue_WhenCredentialsAreValid()
    {
        // Arrange
        var email = "test@example.com";
        var password = "password123";
        _mockUserRepository.Setup(repo => repo.ValidateCredentialsAsync(email, password))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.ValidateUserCredentialsAsync(email, password);

        // Assert
        Assert.True(result);
    }
}
