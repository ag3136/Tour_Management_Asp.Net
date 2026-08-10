using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Tour_Management.Domain.Entities;
using Tour_Management.Infrastructure.Data;
using Xunit;

namespace Tour_Management.Infrastructure.Repositories;

public sealed class BookingRepositoryTests
{
    [Fact]
    public void Constructor_WithDependencies_CreatesInstance()
    {
        using var context = CreateContext();
        Assert.NotNull(new BookingRepository(context, NullLogger<BookingRepository>.Instance));
    }

    [Fact]
    public async Task AddGetByEmailUpdateDeleteAndExistsAsync_CoverRepositoryPaths()
    {
        await using var context = CreateContext();
        var repository = new BookingRepository(context, NullLogger<BookingRepository>.Instance);
        context.Tours.Add(new Tour { Id = 1, Name = "B", Place = "Goa", Days = 3, Price = 100m, CreatedBy = "test" });
        await context.SaveChangesAsync(CancellationToken.None);
        var booking = await repository.AddAsync(new Booking { TourId = 1, TourName = "B", Place = "Goa", Email = "b@example.com", FirstName = "Bee", CreatedBy = "test" }, CancellationToken.None);
        Assert.True(booking.Id > 0);
        Assert.True(await repository.ExistsAsync(booking.Id, CancellationToken.None));
        Assert.NotNull(await repository.GetByIdAsync(booking.Id, CancellationToken.None));
        Assert.Single(await repository.GetByEmailAsync("b@example.com", CancellationToken.None));

        booking.Email = "a@example.com";
        await repository.UpdateAsync(booking, CancellationToken.None);
        var all = await repository.GetAllAsync(CancellationToken.None);
        Assert.Single(all);
        Assert.Equal("a@example.com", all[0].Email);

        await repository.DeleteAsync(booking.Id, CancellationToken.None);
        Assert.False(await repository.ExistsAsync(booking.Id, CancellationToken.None));
        Assert.Empty(await repository.GetAllAsync(CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_WhenMissing_DoesNotThrow()
    {
        await using var context = CreateContext();
        var repository = new BookingRepository(context, NullLogger<BookingRepository>.Instance);
        await repository.DeleteAsync(999, CancellationToken.None);
        Assert.Empty(await context.Bookings.ToListAsync());
    }

    private static TourManagementDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<TourManagementDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        return new TourManagementDbContext(options);
    }
}
