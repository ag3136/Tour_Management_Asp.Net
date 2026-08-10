using Microsoft.Extensions.Logging;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Entities;
using Tour_Management.Domain.Exceptions;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Application.Services;

public sealed class BookingService : IBookingService
{
    private readonly IBookingRepository _bookings;
    private readonly ITourRepository _tours;
    private readonly ILogger<BookingService> _logger;

    public BookingService(IBookingRepository bookings, ITourRepository tours, ILogger<BookingService> logger)
    {
        _bookings = bookings;
        _tours = tours;
        _logger = logger;
    }

    public async Task<IReadOnlyList<BookingDto>> GetAllAsync(CancellationToken cancellationToken) =>
        (await _bookings.GetAllAsync(cancellationToken)).Select(ToDto).ToList();

    public async Task<IReadOnlyList<BookingDto>> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
        (await _bookings.GetByEmailAsync(email, cancellationToken)).Select(ToDto).ToList();

    public async Task<BookingDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var booking = await _bookings.GetByIdAsync(id, cancellationToken);
        return booking is null ? null : ToDto(booking);
    }

    public async Task<BookingDto> CreateAsync(BookingCreateDto dto, CancellationToken cancellationToken)
    {
        var tour = await _tours.GetByIdAsync(dto.TourId, cancellationToken) ?? throw new EntityNotFoundException(nameof(Tour), dto.TourId);
        var booking = new Booking
        {
            TourId = tour.Id,
            TourName = tour.Name,
            Place = tour.Place,
            Email = dto.Email.Trim(),
            FirstName = dto.FirstName.Trim(),
            BookingDate = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy,
            CreatedDate = DateTime.UtcNow,
            IsActive = true
        };
        _logger.LogInformation("Creating booking for tour {TourId} and email {Email}", dto.TourId, dto.Email);
        return ToDto(await _bookings.AddAsync(booking, cancellationToken));
    }

    public async Task<BookingDto> UpdateAsync(int id, BookingUpdateDto dto, CancellationToken cancellationToken)
    {
        var existing = await _bookings.GetByIdAsync(id, cancellationToken) ?? throw new EntityNotFoundException(nameof(Booking), id);
        var tour = await _tours.GetByIdAsync(dto.TourId, cancellationToken) ?? throw new EntityNotFoundException(nameof(Tour), dto.TourId);
        existing.TourId = tour.Id;
        existing.TourName = tour.Name;
        existing.Place = tour.Place;
        existing.Email = dto.Email.Trim();
        existing.FirstName = dto.FirstName.Trim();
        existing.IsActive = dto.IsActive;
        existing.ModifiedBy = dto.ModifiedBy;
        existing.ModifiedDate = DateTime.UtcNow;
        return ToDto(await _bookings.UpdateAsync(existing, cancellationToken));
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken) => _bookings.DeleteAsync(id, cancellationToken);

    public async Task<IReadOnlyList<BookingDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken) =>
        (await _bookings.SearchAsync(searchTerm ?? string.Empty, cancellationToken)).Select(ToDto).ToList();

    private static BookingDto ToDto(Booking booking) => new(booking.Id, booking.TourId, booking.TourName, booking.Place, booking.Email, booking.FirstName, booking.BookingDate, booking.IsActive);
}
