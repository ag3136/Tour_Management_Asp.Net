using Tour_Management.Application.DTOs;

namespace Tour_Management.Domain.Interfaces;

public interface IBookingService
{
    Task<IReadOnlyList<BookingDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<BookingDto>> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<BookingDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<BookingDto> CreateAsync(BookingCreateDto dto, CancellationToken cancellationToken);
    Task<BookingDto> UpdateAsync(int id, BookingUpdateDto dto, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<BookingDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken);
}
