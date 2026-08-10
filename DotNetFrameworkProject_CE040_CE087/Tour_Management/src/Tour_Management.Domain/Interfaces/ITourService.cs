using Tour_Management.Application.DTOs;

namespace Tour_Management.Domain.Interfaces;

public interface ITourService
{
    Task<IReadOnlyList<TourDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<TourDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<TourDto> CreateAsync(TourCreateDto dto, CancellationToken cancellationToken);
    Task<TourDto> UpdateAsync(int id, TourUpdateDto dto, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<TourDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken);
}
