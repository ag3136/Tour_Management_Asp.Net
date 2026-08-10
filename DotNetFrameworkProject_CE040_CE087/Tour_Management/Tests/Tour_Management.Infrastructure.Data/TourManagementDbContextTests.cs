using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Tour_Management.Infrastructure.Data;

public sealed class TourManagementDbContextTests
{
    [Fact]
    public void Constructor_WithOptions_CreatesDbSets()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TourManagementDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        // Act
        using var context = new TourManagementDbContext(options);

        // Assert
        Assert.NotNull(context.Tours);
        Assert.NotNull(context.Bookings);
        Assert.NotNull(context.Customers);
    }

    [Fact]
    public async Task DbSets_CanPersistAndReadEntities_InMemory()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TourManagementDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new TourManagementDbContext(options);

        // Act
        context.Tours.Add(new Domain.Entities.Tour { Id = 1, Name = "Goa", Place = "Goa", Days = 5, Price = 100m, CreatedBy = "test" });
        context.Customers.Add(new Domain.Entities.Customer { Id = 2, Email = "a@example.com", FirstName = "Ada", LastName = "Lovelace", CreatedBy = "test" });
        context.Bookings.Add(new Domain.Entities.Booking { Id = 3, TourId = 1, TourName = "Goa", Place = "Goa", Email = "a@example.com", FirstName = "Ada", CreatedBy = "test" });
        await context.SaveChangesAsync();

        // Assert
        Assert.Equal(1, await context.Tours.CountAsync());
        Assert.Equal(1, await context.Customers.CountAsync());
        Assert.Equal(1, await context.Bookings.CountAsync());
    }
}
