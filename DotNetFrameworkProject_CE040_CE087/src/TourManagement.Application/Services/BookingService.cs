using Microsoft.Extensions.Logging;
using TourManagement.Application.DTOs;
using TourManagement.Application.Interfaces;
using TourManagement.Domain.Entities;

namespace TourManagement.Application.Services;

/// <summary>
/// Service for managing booking operations
/// </summary>
public class BookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly ITourRepository _tourRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<BookingService> _logger;

    public BookingService(
        IBookingRepository bookingRepository,
        ITourRepository tourRepository,
        IUserRepository userRepository,
        ILogger<BookingService> logger)
    {
        _bookingRepository = bookingRepository;
        _tourRepository = tourRepository;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<Booking?> GetBookingByIdAsync(int id)
    {
        try
        {
            return await _bookingRepository.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving booking with ID {BookingId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
    {
        try
        {
            return await _bookingRepository.GetAllAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all bookings");
            throw;
        }
    }

    public async Task<IEnumerable<Booking>> GetUserBookingsAsync(int userId)
    {
        try
        {
            return await _bookingRepository.GetByUserIdAsync(userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving bookings for user {UserId}", userId);
            throw;
        }
    }

    public async Task<IEnumerable<Booking>> GetTourBookingsAsync(int tourId)
    {
        try
        {
            return await _bookingRepository.GetByTourIdAsync(tourId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving bookings for tour {TourId}", tourId);
            throw;
        }
    }

    public async Task<Booking> CreateBookingAsync(BookingDto dto)
    {
        try
        {
            // Validate user exists
            var user = await _userRepository.GetByIdAsync(dto.UserId);
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            // Validate tour exists
            var tour = await _tourRepository.GetByIdAsync(dto.TourId);
            if (tour == null)
            {
                throw new InvalidOperationException("Tour not found");
            }

            var booking = new Booking
            {
                UserId = dto.UserId,
                TourId = dto.TourId,
                NumberOfPeople = dto.NumberOfPeople,
                TotalAmount = dto.TotalAmount,
                Status = dto.Status,
                Notes = dto.Notes,
                BookingDate = DateTime.UtcNow
            };

            var createdBooking = await _bookingRepository.CreateAsync(booking);
            _logger.LogInformation("Booking created successfully with ID {BookingId}", createdBooking.Id);
            return createdBooking;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating booking");
            throw;
        }
    }

    public async Task<Booking> UpdateBookingAsync(int id, BookingDto dto)
    {
        try
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                throw new InvalidOperationException("Booking not found");
            }

            booking.NumberOfPeople = dto.NumberOfPeople;
            booking.TotalAmount = dto.TotalAmount;
            booking.Status = dto.Status;
            booking.Notes = dto.Notes;

            var updatedBooking = await _bookingRepository.UpdateAsync(booking);
            _logger.LogInformation("Booking updated successfully with ID {BookingId}", id);
            return updatedBooking;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating booking with ID {BookingId}", id);
            throw;
        }
    }

    public async Task<bool> DeleteBookingAsync(int id)
    {
        try
        {
            var result = await _bookingRepository.DeleteAsync(id);
            if (result)
            {
                _logger.LogInformation("Booking deleted successfully with ID {BookingId}", id);
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting booking with ID {BookingId}", id);
            throw;
        }
    }
}
