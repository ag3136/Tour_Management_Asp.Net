using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace Tour_Management.Application.DTOs;

public sealed class BookingDtosTests
{
    [Fact]
    public void BookingDto_Constructor_SetsAllPositionalProperties()
    {
        // Arrange
        var date = DateTime.UtcNow;

        // Act
        var dto = new BookingDto(1, 2, "Tour", "Place", "a@example.com", "Ada", date, true);

        // Assert
        Assert.Equal(1, dto.Id);
        Assert.Equal(2, dto.TourId);
        Assert.Equal("Tour", dto.TourName);
        Assert.Equal("Place", dto.Place);
        Assert.Equal("a@example.com", dto.Email);
        Assert.Equal("Ada", dto.FirstName);
        Assert.Equal(date, dto.BookingDate);
        Assert.True(dto.IsActive);
    }

    [Fact]
    public void BookingCreateDto_Defaults_AreInitialized()
    {
        // Arrange & Act
        var dto = new BookingCreateDto();

        // Assert
        Assert.Equal(0, dto.TourId);
        Assert.Equal(string.Empty, dto.Email);
        Assert.Equal(string.Empty, dto.FirstName);
        Assert.Equal("system", dto.CreatedBy);
    }

    [Fact]
    public void BookingCreateDto_InvalidValues_FailValidation()
    {
        // Arrange
        var dto = new BookingCreateDto { TourId = 0, Email = "not-email", FirstName = string.Empty };

        // Act
        var results = Validate(dto);

        // Assert
        Assert.True(results.Count >= 3);
    }

    [Fact]
    public void BookingUpdateDto_ValidValues_PassValidationAndRoundTrip()
    {
        // Arrange
        var dto = new BookingUpdateDto { TourId = 1, Email = "valid@example.com", FirstName = "Ada", IsActive = false, ModifiedBy = "admin" };

        // Act
        var results = Validate(dto);

        // Assert
        Assert.Empty(results);
        Assert.False(dto.IsActive);
        Assert.Equal("admin", dto.ModifiedBy);
    }

    private static List<ValidationResult> Validate(object instance)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(instance, new ValidationContext(instance), results, true);
        return results;
    }
}
