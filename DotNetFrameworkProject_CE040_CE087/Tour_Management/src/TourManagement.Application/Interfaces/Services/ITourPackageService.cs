using TourManagement.Application.DTOs;
namespace TourManagement.Domain.Interfaces.Services;
public interface ITourPackageService
{
    Task<IReadOnlyList<TourPackageDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TourPackageDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TourPackageDto> CreateAsync(TourPackageCreateDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, TourPackageUpdateDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TourPackageDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
}
