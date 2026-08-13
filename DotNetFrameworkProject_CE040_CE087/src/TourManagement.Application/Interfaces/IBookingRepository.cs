using TourManagement.Domain.Entities;

namespace TourManagement.Application.Interfaces;

/// <summary>
/// Repository interface for Booking entity operations
/// </summary>
public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(int id);
    Task<IEnumerable<Booking>> GetAllAsync();
    Task<IEnumerable<Booking>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Booking>> GetByTourIdAsync(int tourId);
    Task<Booking> CreateAsync(Booking booking);
    Task<Booking> UpdateAsync(Booking booking);
    Task<bool> DeleteAsync(int id);
}
