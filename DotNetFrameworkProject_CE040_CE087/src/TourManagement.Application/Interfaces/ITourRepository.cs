using TourManagement.Domain.Entities;

namespace TourManagement.Application.Interfaces;

/// <summary>
/// Repository interface for Tour entity operations
/// </summary>
public interface ITourRepository
{
    Task<Tour?> GetByIdAsync(int id);
    Task<IEnumerable<Tour>> GetAllAsync();
    Task<IEnumerable<Tour>> GetActiveToursAsync();
    Task<Tour> CreateAsync(Tour tour);
    Task<Tour> UpdateAsync(Tour tour);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Tour>> SearchToursAsync(string searchTerm);
}
