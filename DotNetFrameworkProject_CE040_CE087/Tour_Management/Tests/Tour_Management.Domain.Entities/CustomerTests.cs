using System;
using Xunit;

namespace Tour_Management.Domain.Entities;

public sealed class CustomerTests
{
    [Fact]
    public void Constructor_Defaults_AreInitialized()
    {
        // Arrange & Act
        var customer = new Customer();

        // Assert
        Assert.Equal(string.Empty, customer.Email);
        Assert.Equal(string.Empty, customer.FirstName);
        Assert.Equal(string.Empty, customer.LastName);
        Assert.True(customer.IsActive);
        Assert.Equal("system", customer.CreatedBy);
        Assert.NotNull(customer.Bookings);
        Assert.Empty(customer.Bookings);
    }

    [Fact]
    public void Properties_WhenAssigned_RoundTripValuesAndBookings()
    {
        // Arrange
        var dob = new DateTime(1990, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var booking = new Booking { Id = 5, Email = "ada@example.com" };

        // Act
        var customer = new Customer
        {
            Id = 2,
            Email = "ada@example.com",
            FirstName = "Ada",
            LastName = "Lovelace",
            Gender = "Female",
            DateOfBirth = dob,
            Street = "1 Main St",
            City = "London",
            State = "LDN",
            ModifiedDate = dob,
            IsActive = false,
            CreatedBy = "test",
            ModifiedBy = "admin"
        };
        customer.Bookings.Add(booking);

        // Assert
        Assert.Equal("Ada", customer.FirstName);
        Assert.Equal(dob, customer.DateOfBirth);
        Assert.False(customer.IsActive);
        Assert.Contains(booking, customer.Bookings);
    }
}
