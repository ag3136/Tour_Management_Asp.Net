using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Tour_Management.Application.DTOs;
using Tour_Management.Application.Services;
using Tour_Management.Domain.Entities;
using Tour_Management.Domain.Interfaces;
using Xunit;

namespace Tour_Management.UnitTests;

public sealed class TourServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldCreateTourWithTrimmedValues()
    {
        var repository = new Mock<ITourRepository>();
        repository.Setup(r => r.AddAsync(It.IsAny<Tour>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tour tour, CancellationToken _) => { tour.Id = 1; return tour; });
        var service = new TourService(repository.Object, NullLogger<TourService>.Instance);

        var result = await service.CreateAsync(new TourCreateDto
        {
            Name = " Goa ",
            Place = " Goa ",
            Days = 3,
            Price = 1000m,
            Locations = " Beach ",
            Description = " Description ",
            CreatedBy = "test"
        }, CancellationToken.None);

        result.Id.Should().Be(1);
        result.Name.Should().Be("Goa");
        repository.Verify(r => r.AddAsync(It.Is<Tour>(t => t.Name == "Goa" && t.Place == "Goa"), It.IsAny<CancellationToken>()), Times.Once);
    }
}
