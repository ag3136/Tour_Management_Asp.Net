using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace Tour_Management.Application.DTOs;

public sealed class TourDtosTests
{
    [Fact]
    public void TourDto_Constructor_SetsAllPositionalProperties()
    {
        // Arrange & Act
        var dto = new TourDto(1, "Goa", "Goa", 5, 25000m, "Beach", "Desc", "goa.jpg", true);

        // Assert
        Assert.Equal(1, dto.Id);
        Assert.Equal("Goa", dto.Name);
        Assert.Equal("Goa", dto.Place);
        Assert.Equal(5, dto.Days);
        Assert.Equal(25000m, dto.Price);
        Assert.Equal("Beach", dto.Locations);
        Assert.Equal("Desc", dto.Description);
        Assert.Equal("goa.jpg", dto.ImageFileName);
        Assert.True(dto.IsActive);
    }

    [Fact]
    public void TourCreateDto_Defaults_AreInitialized()
    {
        // Arrange & Act
        var dto = new TourCreateDto();

        // Assert
        Assert.Equal(string.Empty, dto.Name);
        Assert.Equal(string.Empty, dto.Place);
        Assert.Equal(string.Empty, dto.Locations);
        Assert.Equal(string.Empty, dto.Description);
        Assert.Equal("system", dto.CreatedBy);
    }

    [Fact]
    public void TourCreateDto_InvalidBoundaryValues_FailValidation()
    {
        // Arrange
        var dto = new TourCreateDto { Name = string.Empty, Place = string.Empty, Days = 0, Price = 0m };

        // Act
        var results = Validate(dto);

        // Assert
        Assert.True(results.Count >= 4);
    }

    [Fact]
    public void TourUpdateDto_ValidValues_PassValidationAndRoundTrip()
    {
        // Arrange
        var dto = new TourUpdateDto { Name = "Goa", Place = "Goa", Days = 365, Price = 999999.99m, Locations = "A", Description = "B", IsActive = false, ModifiedBy = "admin" };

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
