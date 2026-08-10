using Microsoft.Extensions.Logging;
using TourManagement.Application.DTOs;
using TourManagement.Domain.Entities;
using TourManagement.Domain.Exceptions;
using TourManagement.Domain.Interfaces.Repositories;
using TourManagement.Domain.Interfaces.Services;
namespace TourManagement.Application.Services;
public sealed class TourPackageService(ITourPackageRepository repository, ILogger<TourPackageService> logger) : ITourPackageService
{
    public async Task<IReadOnlyList<TourPackageDto>> GetAllAsync(CancellationToken cancellationToken = default) => (await repository.GetAllAsync(cancellationToken)).Select(Map).ToList();
    public async Task<TourPackageDto> GetByIdAsync(int id, CancellationToken cancellationToken = default) => Map(await repository.GetByIdAsync(id, cancellationToken) ?? throw new EntityNotFoundException(nameof(TourPackage), id));
    public async Task<TourPackageDto> CreateAsync(TourPackageCreateDto dto, CancellationToken cancellationToken = default) { logger.LogInformation("Creating tour {Name}", dto.Name); var entity = new TourPackage { Name = dto.Name, Place = dto.Place, Days = dto.Days, Price = dto.Price, Locations = dto.Locations, Description = dto.Description, ImageFileName = dto.ImageFileName }; return Map(await repository.AddAsync(entity, cancellationToken)); }
    public async Task UpdateAsync(int id, TourPackageUpdateDto dto, CancellationToken cancellationToken = default) { var entity = await repository.GetByIdAsync(id, cancellationToken) ?? throw new EntityNotFoundException(nameof(TourPackage), id); entity.Name = dto.Name; entity.Place = dto.Place; entity.Days = dto.Days; entity.Price = dto.Price; entity.Locations = dto.Locations; entity.Description = dto.Description; entity.ImageFileName = dto.ImageFileName; entity.ModifiedDate = DateTime.UtcNow; await repository.UpdateAsync(entity, cancellationToken); }
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => repository.DeleteAsync(id, cancellationToken);
    public async Task<IReadOnlyList<TourPackageDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default) => (await repository.SearchAsync(searchTerm, cancellationToken)).Select(Map).ToList();
    private static TourPackageDto Map(TourPackage e) => new(e.Id, e.Name, e.Place, e.Days, e.Price, e.Locations, e.Description, e.ImageFileName);
}
