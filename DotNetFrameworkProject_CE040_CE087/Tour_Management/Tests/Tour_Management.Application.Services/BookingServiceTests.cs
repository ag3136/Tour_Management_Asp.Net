using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Entities;
using Tour_Management.Domain.Exceptions;
using Tour_Management.Domain.Interfaces;
using Xunit;

namespace Tour_Management.Application.Services;

public sealed class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _bookings = new();
    private readonly Mock<ITourRepository> _tours = new();
    private BookingService CreateService() => new(_bookings.Object, _tours.Object, NullLogger<BookingService>.Instance);

    [Fact]
    public void Constructor_WithDependencies_CreatesInstance()
    {
        Assert.NotNull(CreateService());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedDtos()
    {
        _bookings.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { SampleBooking(1), SampleBooking(2) });
        var result = await CreateService().GetAllAsync(CancellationToken.None);
        Assert.Equal(2, result.Count);
        Assert.Equal("Tour 1", result[0].TourName);
    }

    [Fact]
    public async Task GetByEmailAsync_ReturnsMappedDtos()
    {
        _bookings.Setup(r => r.GetByEmailAsync("a@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(new[] { SampleBooking(4) });
        var result = await CreateService().GetByEmailAsync("a@example.com", CancellationToken.None);
        Assert.Single(result);
        Assert.Equal(4, result[0].Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenFound_ReturnsDto()
    {
        _bookings.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(SampleBooking(1));
        var result = await CreateService().GetByIdAsync(1, CancellationToken.None);
        Assert.NotNull(result);
        Assert.Equal("Place", result!.Place);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        _bookings.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Booking?)null);
        Assert.Null(await CreateService().GetByIdAsync(99, CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_WhenTourMissing_ThrowsEntityNotFoundException()
    {
        _tours.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync((Tour?)null);
        var ex = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateService().CreateAsync(new BookingCreateDto { TourId = 5, Email = "a@example.com", FirstName = "Ada" }, CancellationToken.None));
        Assert.Equal(nameof(Tour), ex.EntityName);
        Assert.Equal(5, ex.EntityId);
    }

    [Fact]
    public async Task CreateAsync_WhenTourFound_CopiesTourDataAndTrimsCustomerFields()
    {
        _tours.Setup(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(SampleTour(7));
        _bookings.Setup(r => r.AddAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>())).ReturnsAsync((Booking b, CancellationToken _) => { b.Id = 11; return b; });
        var dto = new BookingCreateDto { TourId = 7, Email = " ada@example.com ", FirstName = " Ada ", CreatedBy = "me" };
        var result = await CreateService().CreateAsync(dto, CancellationToken.None);
        Assert.Equal(11, result.Id);
        Assert.Equal("Tour 7", result.TourName);
        Assert.Equal("ada@example.com", result.Email);
        _bookings.Verify(r => r.AddAsync(It.Is<Booking>(b => b.IsActive && b.FirstName == "Ada" && b.Place == "Goa"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenBookingMissing_ThrowsEntityNotFoundException()
    {
        _bookings.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync((Booking?)null);
        var ex = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateService().UpdateAsync(3, ValidUpdate(), CancellationToken.None));
        Assert.Equal(nameof(Booking), ex.EntityName);
    }

    [Fact]
    public async Task UpdateAsync_WhenTourMissing_ThrowsEntityNotFoundException()
    {
        _bookings.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(SampleBooking(3));
        _tours.Setup(r => r.GetByIdAsync(8, It.IsAny<CancellationToken>())).ReturnsAsync((Tour?)null);
        var ex = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateService().UpdateAsync(3, ValidUpdate(), CancellationToken.None));
        Assert.Equal(nameof(Tour), ex.EntityName);
        Assert.Equal(8, ex.EntityId);
    }

    [Fact]
    public async Task UpdateAsync_WhenFound_UpdatesTourAndCustomerFields()
    {
        _bookings.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(SampleBooking(3));
        _tours.Setup(r => r.GetByIdAsync(8, It.IsAny<CancellationToken>())).ReturnsAsync(SampleTour(8));
        _bookings.Setup(r => r.UpdateAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>())).ReturnsAsync((Booking b, CancellationToken _) => b);
        var result = await CreateService().UpdateAsync(3, ValidUpdate(), CancellationToken.None);
        Assert.Equal("Tour 8", result.TourName);
        Assert.Equal("new@example.com", result.Email);
        Assert.False(result.IsActive);
        _bookings.Verify(r => r.UpdateAsync(It.Is<Booking>(b => b.ModifiedBy == "admin" && b.ModifiedDate.HasValue), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DelegatesToRepository()
    {
        await CreateService().DeleteAsync(6, CancellationToken.None);
        _bookings.Verify(r => r.DeleteAsync(6, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SearchAsync_WithNullSearchTerm_UsesEmptyStringAndMapsResults()
    {
        _bookings.Setup(r => r.SearchAsync(string.Empty, It.IsAny<CancellationToken>())).ReturnsAsync(new[] { SampleBooking(9) });
        var result = await CreateService().SearchAsync(null!, CancellationToken.None);
        Assert.Single(result);
        Assert.Equal(9, result[0].Id);
    }

    private static Tour SampleTour(int id) => new() { Id = id, Name = $"Tour {id}", Place = "Goa", Days = 5, Price = 100m, Locations = "Loc", Description = "Desc", IsActive = true };
    private static Booking SampleBooking(int id) => new() { Id = id, TourId = id, TourName = $"Tour {id}", Place = "Place", Email = "a@example.com", FirstName = "Ada", BookingDate = DateTime.UtcNow, IsActive = true };
    private static BookingUpdateDto ValidUpdate() => new() { TourId = 8, Email = " new@example.com ", FirstName = " New ", IsActive = false, ModifiedBy = "admin" };
}
