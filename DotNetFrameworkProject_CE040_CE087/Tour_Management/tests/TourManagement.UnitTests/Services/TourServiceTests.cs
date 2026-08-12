using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using TourManagement.Application.Services;
using TourManagement.Domain.Entities;
using TourManagement.Domain.Interfaces.Repositories;
using TourManagement.Domain.DTOs;

namespace TourManagement.UnitTests.Services;

public class TourServiceTests
{
    private readonly Mock<ITourRepository> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILogger<TourService>> _mockLogger;
    private readonly TourService _service;

    public TourServiceTests()
    {
        _mockRepository = new Mock<ITourRepository>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<TourService>>();
        _service = new TourService(_mockRepository.Object, _mockMapper.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllTours()
    {
        // Arrange
        var tours = new List<Tour>
        {
            new Tour { Id = 1, TourName = "Tour 1", Place = "Place 1", Days = 5, Price = 1000 },
            new Tour { Id = 2, TourName = "Tour 2", Place = "Place 2", Days = 7, Price = 1500 }
        };
        var tourDtos = new List<TourDto>
        {
            new TourDto { Id = 1, TourName = "Tour 1", Place = "Place 1", Days = 5, Price = 1000 },
            new TourDto { Id = 2, TourName = "Tour 2", Place = "Place 2", Days = 7, Price = 1500 }
        };

        _mockRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(tours);
        _mockMapper.Setup(m => m.Map<IEnumerable<TourDto>>(tours))
            .Returns(tourDtos);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(tourDtos);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnTour()
    {
        // Arrange
        var tour = new Tour { Id = 1, TourName = "Tour 1", Place = "Place 1", Days = 5, Price = 1000 };
        var tourDto = new TourDto { Id = 1, TourName = "Tour 1", Place = "Place 1", Days = 5, Price = 1000 };

        _mockRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tour);
        _mockMapper.Setup(m => m.Map<TourDto>(tour))
            .Returns(tourDto);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(tourDto);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldCreateTour()
    {
        // Arrange
        var createDto = new TourCreateDto
        {
            TourName = "New Tour",
            Place = "New Place",
            Days = 5,
            Price = 1000,
            Locations = "Location 1, Location 2",
            TourInfo = "Tour information"
        };
        var tour = new Tour
        {
            TourName = "New Tour",
            Place = "New Place",
            Days = 5,
            Price = 1000,
            Locations = "Location 1, Location 2",
            TourInfo = "Tour information"
        };
        var createdTour = new Tour
        {
            Id = 1,
            TourName = "New Tour",
            Place = "New Place",
            Days = 5,
            Price = 1000,
            Locations = "Location 1, Location 2",
            TourInfo = "Tour information"
        };
        var tourDto = new TourDto
        {
            Id = 1,
            TourName = "New Tour",
            Place = "New Place",
            Days = 5,
            Price = 1000
        };

        _mockMapper.Setup(m => m.Map<Tour>(createDto))
            .Returns(tour);
        _mockRepository.Setup(r => r.AddAsync(tour, It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdTour);
        _mockMapper.Setup(m => m.Map<TourDto>(createdTour))
            .Returns(tourDto);

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.TourName.Should().Be("New Tour");
    }
}
