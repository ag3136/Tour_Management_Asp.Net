using Microsoft.Extensions.Logging;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Entities;
using Tour_Management.Domain.Exceptions;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Application.Services;

public sealed class TourService : ITourService
{
    private readonly ITourRepository _repository;
    private readonly ILogger<TourService> _logger;

    public TourService(ITourRepository repository, ILogger<TourService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IReadOnlyList<TourDto>> GetAllAsync(CancellationToken cancellationToken) =>
        (await _repository.GetAllAsync(cancellationToken)).Select(ToDto).ToList();

    public async Task<TourDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var tour = await _repository.GetByIdAsync(id, cancellationToken);
        return tour is null ? null : ToDto(tour);
    }

    public async Task<TourDto> CreateAsync(TourCreateDto dto, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var tour = new Tour
        {
            Name = dto.Name.Trim(),
            Place = dto.Place.Trim(),
            Days = dto.Days,
            Price = dto.Price,
            Locations = dto.Locations.Trim(),
            Description = dto.Description.Trim(),
            ImageFileName = dto.ImageFileName,
            CreatedBy = dto.CreatedBy,
            CreatedDate = DateTime.UtcNow,
            IsActive = true
        };
        return ToDto(await _repository.AddAsync(tour, cancellationToken));
    }

    public async Task<TourDto> UpdateAsync(int id, TourUpdateDto dto, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var existing = await _repository.GetByIdAsync(id, cancellationToken) ?? throw new EntityNotFoundException(nameof(Tour), id);
        existing.Name = dto.Name.Trim();
        existing.Place = dto.Place.Trim();
        existing.Days = dto.Days;
        existing.Price = dto.Price;
        existing.Locations = dto.Locations.Trim();
        existing.Description = dto.Description.Trim();
        existing.ImageFileName = dto.ImageFileName;
        existing.IsActive = dto.IsActive;
        existing.ModifiedBy = dto.ModifiedBy;
        existing.ModifiedDate = DateTime.UtcNow;
        _logger.LogInformation("Updating tour {TourId}", id);
        return ToDto(await _repository.UpdateAsync(existing, cancellationToken));
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken) => _repository.DeleteAsync(id, cancellationToken);

    public async Task<IReadOnlyList<TourDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken) =>
        (await _repository.SearchAsync(searchTerm ?? string.Empty, cancellationToken)).Select(ToDto).ToList();

    private static TourDto ToDto(Tour tour) => new(tour.Id, tour.Name, tour.Place, tour.Days, tour.Price, tour.Locations, tour.Description, tour.ImageFileName, tour.IsActive);
}
