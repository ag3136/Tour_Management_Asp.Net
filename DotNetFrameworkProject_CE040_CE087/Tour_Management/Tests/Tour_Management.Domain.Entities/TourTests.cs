using System;
using Xunit;

namespace Tour_Management.Domain.Entities;

public sealed class TourTests
{
    [Fact]
    public void Constructor_Defaults_AreInitialized()
    {
        // Arrange & Act
        var tour = new Tour();

        // Assert
        Assert.Equal(string.Empty, tour.Name);
        Assert.Equal(string.Empty, tour.Place);
        Assert.Equal(string.Empty, tour.Locations);
        Assert.Equal(string.Empty, tour.Description);
        Assert.True(tour.IsActive);
        Assert.Equal("system", tour.CreatedBy);
        Assert.NotNull(tour.Bookings);
        Assert.Empty(tour.Bookings);
    }

    [Fact]
    public void Properties_WhenAssigned_RoundTripValuesAndBookings()
    {
        // Arrange
        var booking = new Booking { Id = 3, TourName = "Goa" };
        var date = DateTime.UtcNow;

        // Act
        var tour = new Tour
        {
            Id = 10,
            Name = "Goa Escape",
            Place = "Goa",
            Days = 5,
            Price = 25000m,
            Locations = "Panaji",
            Description = "Sunny beaches",
            ImageFileName = "goa.jpg",
            CreatedDate = date,
            ModifiedDate = date,
            IsActive = false,
            CreatedBy = "seed",
            ModifiedBy = "admin"
        };
        tour.Bookings.Add(booking);

        // Assert
        Assert.Equal(10, tour.Id);
        Assert.Equal(5, tour.Days);
        Assert.Equal(25000m, tour.Price);
        Assert.False(tour.IsActive);
        Assert.Contains(booking, tour.Bookings);
    }
}
