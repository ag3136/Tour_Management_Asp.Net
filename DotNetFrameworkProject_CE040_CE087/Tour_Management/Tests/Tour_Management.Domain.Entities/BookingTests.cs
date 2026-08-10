using System;
using System.Collections.Generic;
using Xunit;

namespace Tour_Management.Domain.Entities;

public sealed class BookingTests
{
    [Fact]
    public void Constructor_Defaults_AreInitialized()
    {
        // Arrange & Act
        var booking = new Booking();

        // Assert
        Assert.Equal(string.Empty, booking.TourName);
        Assert.Equal(string.Empty, booking.Place);
        Assert.Equal(string.Empty, booking.Email);
        Assert.Equal(string.Empty, booking.FirstName);
        Assert.True(booking.IsActive);
        Assert.Equal("system", booking.CreatedBy);
        Assert.True(booking.BookingDate <= DateTime.UtcNow);
        Assert.True(booking.CreatedDate <= DateTime.UtcNow);
        Assert.Null(booking.ModifiedDate);
        Assert.Null(booking.ModifiedBy);
    }

    [Fact]
    public void Properties_WhenAssigned_RoundTripValues()
    {
        // Arrange
        var tour = new Tour { Id = 7, Name = "Beach" };
        var customer = new Customer { Id = 9, Email = "user@example.com" };
        var modified = DateTime.UtcNow;

        // Act
        var booking = new Booking
        {
            Id = 1,
            TourId = 7,
            Tour = tour,
            CustomerId = 9,
            Customer = customer,
            TourName = "Goa",
            Place = "Goa",
            Email = "user@example.com",
            FirstName = "Ada",
            BookingDate = modified,
            CreatedDate = modified,
            ModifiedDate = modified,
            IsActive = false,
            CreatedBy = "creator",
            ModifiedBy = "modifier"
        };

        // Assert
        Assert.Equal(1, booking.Id);
        Assert.Same(tour, booking.Tour);
        Assert.Same(customer, booking.Customer);
        Assert.False(booking.IsActive);
        Assert.Equal("modifier", booking.ModifiedBy);
    }
}
