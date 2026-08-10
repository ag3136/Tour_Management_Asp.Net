using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TourManagement.Application.DTOs;
using TourManagement.Application.Services;
using TourManagement.Domain.Entities;
using TourManagement.Domain.Interfaces.Repositories;
namespace TourManagement.UnitTests.Services;
public sealed class TourPackageServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldReturnCreatedTour()
    {
        var repository = new Mock<ITourPackageRepository>();
        repository.Setup(x => x.AddAsync(It.IsAny<TourPackage>(), It.IsAny<CancellationToken>())).ReturnsAsync((TourPackage e, CancellationToken _) => { e.Id = 1; return e; });
        var service = new TourPackageService(repository.Object, NullLogger<TourPackageService>.Instance);
        var result = await service.CreateAsync(new TourPackageCreateDto("Goa", "Goa", 3, 1200m, "Beach", "Sea tour", null));
        result.Id.Should().Be(1); result.Name.Should().Be("Goa");
    }
}
