using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace Tour_Management.Application.DTOs;

public sealed class CustomerDtosTests
{
    [Fact]
    public void CustomerDto_Constructor_SetsAllPositionalProperties()
    {
        // Arrange
        var dob = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Act
        var dto = new CustomerDto(1, "a@example.com", "Ada", "Lovelace", "F", dob, "Street", "City", "State", true);

        // Assert
        Assert.Equal(1, dto.Id);
        Assert.Equal("a@example.com", dto.Email);
        Assert.Equal("Ada", dto.FirstName);
        Assert.Equal("Lovelace", dto.LastName);
        Assert.Equal("F", dto.Gender);
        Assert.Equal(dob, dto.DateOfBirth);
        Assert.True(dto.IsActive);
    }

    [Fact]
    public void CustomerCreateDto_Defaults_AreInitialized()
    {
        // Arrange & Act
        var dto = new CustomerCreateDto();

        // Assert
        Assert.Equal(string.Empty, dto.Email);
        Assert.Equal(string.Empty, dto.FirstName);
        Assert.Equal(string.Empty, dto.LastName);
        Assert.Equal(string.Empty, dto.Password);
        Assert.Equal("system", dto.CreatedBy);
    }

    [Fact]
    public void CustomerCreateDto_InvalidRequiredAndEmailValues_FailValidation()
    {
        // Arrange
        var dto = new CustomerCreateDto { Email = "bad", FirstName = string.Empty, LastName = string.Empty };

        // Act
        var results = Validate(dto);

        // Assert
        Assert.True(results.Count >= 3);
    }

    [Fact]
    public void CustomerUpdateDto_ValidValues_PassValidationAndRoundTrip()
    {
        // Arrange
        var dto = new CustomerUpdateDto { FirstName = "Ada", LastName = "Lovelace", Gender = "F", City = "London", IsActive = false, ModifiedBy = "admin" };

        // Act
        var results = Validate(dto);

        // Assert
        Assert.Empty(results);
        Assert.False(dto.IsActive);
        Assert.Equal("London", dto.City);
    }

    private static List<ValidationResult> Validate(object instance)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(instance, new ValidationContext(instance), results, true);
        return results;
    }
}
