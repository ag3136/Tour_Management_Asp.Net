using Microsoft.Extensions.Logging;
using TourManagement.Application.DTOs;
using TourManagement.Domain.Entities;
using TourManagement.Domain.Exceptions;
using TourManagement.Domain.Interfaces.Repositories;
using TourManagement.Domain.Interfaces.Services;
namespace TourManagement.Application.Services;
public sealed class BookingService(IBookingRepository repository, ILogger<BookingService> logger) : IBookingService
{
    public async Task<IReadOnlyList<BookingDto>> GetAllAsync(CancellationToken cancellationToken = default) => (await repository.GetAllAsync(cancellationToken)).Select(Map).ToList();
    public async Task<BookingDto> GetByIdAsync(int id, CancellationToken cancellationToken = default) => Map(await repository.GetByIdAsync(id, cancellationToken) ?? throw new EntityNotFoundException(nameof(Booking), id));
    public async Task<BookingDto> CreateAsync(BookingCreateDto dto, CancellationToken cancellationToken = default) { logger.LogInformation("Creating booking for {Email}", dto.Email); var entity = new Booking { TourPackageId = dto.TourPackageId, CustomerId = dto.CustomerId, TourName = dto.TourName, Place = dto.Place, Email = dto.Email, FirstName = dto.FirstName }; return Map(await repository.AddAsync(entity, cancellationToken)); }
    public async Task UpdateAsync(int id, BookingUpdateDto dto, CancellationToken cancellationToken = default) { var entity = await repository.GetByIdAsync(id, cancellationToken) ?? throw new EntityNotFoundException(nameof(Booking), id); entity.TourPackageId = dto.TourPackageId; entity.CustomerId = dto.CustomerId; entity.TourName = dto.TourName; entity.Place = dto.Place; entity.Email = dto.Email; entity.FirstName = dto.FirstName; entity.ModifiedDate = DateTime.UtcNow; await repository.UpdateAsync(entity, cancellationToken); }
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => repository.DeleteAsync(id, cancellationToken);
    public async Task<IReadOnlyList<BookingDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default) => (await repository.SearchAsync(searchTerm, cancellationToken)).Select(Map).ToList();
    private static BookingDto Map(Booking e) => new(e.Id, e.TourPackageId, e.CustomerId, e.TourName, e.Place, e.Email, e.FirstName, e.BookingDate);
}
