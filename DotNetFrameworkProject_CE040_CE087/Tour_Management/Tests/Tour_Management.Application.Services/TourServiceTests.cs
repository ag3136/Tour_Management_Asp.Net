using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Entities;
using Tour_Management.Domain.Exceptions;
using Tour_Management.Domain.Interfaces;
using Xunit;

namespace Tour_Management.Application.Services;

public sealed class TourServiceTests
{
    private readonly Mock<ITourRepository> _repository = new();
    private TourService CreateService() => new(_repository.Object, NullLogger<TourService>.Instance);

    [Fact]
    public async Task Constructor_WithDependencies_CreatesInstance()
    {
        var service = CreateService();
        Assert.NotNull(service);
        await Task.CompletedTask;
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedDtos()
    {
        _repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { SampleTour(1), SampleTour(2) });
        var result = await CreateService().GetAllAsync(CancellationToken.None);
        Assert.Equal(2, result.Count);
        Assert.Equal("Tour 1", result[0].Name);
    }

    [Fact]
    public async Task GetByIdAsync_WhenFound_ReturnsDto()
    {
        _repository.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(SampleTour(5));
        var result = await CreateService().GetByIdAsync(5, CancellationToken.None);
        Assert.NotNull(result);
        Assert.Equal(5, result!.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        _repository.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Tour?)null);
        var result = await CreateService().GetByIdAsync(99, CancellationToken.None);
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_WithNullDto_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateService().CreateAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_TrimsValuesAndPersistsActiveTour()
    {
        _repository.Setup(r => r.AddAsync(It.IsAny<Tour>(), It.IsAny<CancellationToken>())).ReturnsAsync((Tour t, CancellationToken _) => { t.Id = 10; return t; });
        var dto = new TourCreateDto { Name = " Goa ", Place = " India ", Days = 3, Price = 9.5m, Locations = " Beach ", Description = " Nice ", ImageFileName = "a.jpg", CreatedBy = "me" };
        var result = await CreateService().CreateAsync(dto, CancellationToken.None);
        Assert.Equal(10, result.Id);
        Assert.Equal("Goa", result.Name);
        Assert.Equal("India", result.Place);
        _repository.Verify(r => r.AddAsync(It.Is<Tour>(t => t.IsActive && t.Locations == "Beach" && t.Description == "Nice"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithNullDto_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateService().UpdateAsync(1, null!, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_WhenTourMissing_ThrowsEntityNotFoundException()
    {
        _repository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Tour?)null);
        var ex = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateService().UpdateAsync(1, ValidUpdate(), CancellationToken.None));
        Assert.Equal(nameof(Tour), ex.EntityName);
        Assert.Equal(1, ex.EntityId);
    }

    [Fact]
    public async Task UpdateAsync_WhenFound_UpdatesAllMutableFields()
    {
        _repository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(SampleTour(1));
        _repository.Setup(r => r.UpdateAsync(It.IsAny<Tour>(), It.IsAny<CancellationToken>())).ReturnsAsync((Tour t, CancellationToken _) => t);
        var dto = ValidUpdate();
        var result = await CreateService().UpdateAsync(1, dto, CancellationToken.None);
        Assert.Equal("Updated", result.Name);
        Assert.False(result.IsActive);
        _repository.Verify(r => r.UpdateAsync(It.Is<Tour>(t => t.ModifiedBy == "admin" && t.ModifiedDate.HasValue), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DelegatesToRepository()
    {
        await CreateService().DeleteAsync(4, CancellationToken.None);
        _repository.Verify(r => r.DeleteAsync(4, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SearchAsync_WithNullSearchTerm_UsesEmptyStringAndMapsResults()
    {
        _repository.Setup(r => r.SearchAsync(string.Empty, It.IsAny<CancellationToken>())).ReturnsAsync(new[] { SampleTour(3) });
        var result = await CreateService().SearchAsync(null!, CancellationToken.None);
        Assert.Single(result);
        Assert.Equal(3, result[0].Id);
    }

    private static Tour SampleTour(int id) => new() { Id = id, Name = $"Tour {id}", Place = "Place", Days = 2, Price = 100m, Locations = "Loc", Description = "Desc", ImageFileName = "img.jpg", IsActive = true };
    private static TourUpdateDto ValidUpdate() => new() { Name = " Updated ", Place = " New ", Days = 4, Price = 200m, Locations = " L ", Description = " D ", ImageFileName = "new.jpg", IsActive = false, ModifiedBy = "admin" };
}
