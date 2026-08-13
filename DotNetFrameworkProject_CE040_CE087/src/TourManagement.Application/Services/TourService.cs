using Microsoft.Extensions.Logging;
using TourManagement.Application.DTOs;
using TourManagement.Application.Interfaces;
using TourManagement.Domain.Entities;

namespace TourManagement.Application.Services;

/// <summary>
/// Service for managing tour operations
/// </summary>
public class TourService
{
    private readonly ITourRepository _tourRepository;
    private readonly ILogger<TourService> _logger;

    public TourService(ITourRepository tourRepository, ILogger<TourService> logger)
    {
        _tourRepository = tourRepository;
        _logger = logger;
    }

    public async Task<Tour?> GetTourByIdAsync(int id)
    {
        try
        {
            return await _tourRepository.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tour with ID {TourId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Tour>> GetAllToursAsync()
    {
        try
        {
            return await _tourRepository.GetAllAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all tours");
            throw;
        }
    }

    public async Task<IEnumerable<Tour>> GetActiveToursAsync()
    {
        try
        {
            return await _tourRepository.GetActiveToursAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active tours");
            throw;
        }
    }

    public async Task<Tour> CreateTourAsync(TourDto dto)
    {
        try
        {
            var tour = new Tour
            {
                TourName = dto.TourName,
                Place = dto.Place,
                Days = dto.Days,
                Price = dto.Price,
                Locations = dto.Locations,
                TourInfo = dto.TourInfo,
                PictureFileName = dto.PictureFileName,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var createdTour = await _tourRepository.CreateAsync(tour);
            _logger.LogInformation("Tour created successfully with ID {TourId}", createdTour.Id);
            return createdTour;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating tour");
            throw;
        }
    }

    public async Task<Tour> UpdateTourAsync(int id, TourDto dto)
    {
        try
        {
            var tour = await _tourRepository.GetByIdAsync(id);
            if (tour == null)
            {
                throw new InvalidOperationException("Tour not found");
            }

            tour.TourName = dto.TourName;
            tour.Place = dto.Place;
            tour.Days = dto.Days;
            tour.Price = dto.Price;
            tour.Locations = dto.Locations;
            tour.TourInfo = dto.TourInfo;
            tour.PictureFileName = dto.PictureFileName;
            tour.UpdatedAt = DateTime.UtcNow;

            var updatedTour = await _tourRepository.UpdateAsync(tour);
            _logger.LogInformation("Tour updated successfully with ID {TourId}", id);
            return updatedTour;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating tour with ID {TourId}", id);
            throw;
        }
    }

    public async Task<bool> DeleteTourAsync(int id)
    {
        try
        {
            var result = await _tourRepository.DeleteAsync(id);
            if (result)
            {
                _logger.LogInformation("Tour deleted successfully with ID {TourId}", id);
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting tour with ID {TourId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Tour>> SearchToursAsync(string searchTerm)
    {
        try
        {
            return await _tourRepository.SearchToursAsync(searchTerm);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching tours with term {SearchTerm}", searchTerm);
            throw;
        }
    }
}
