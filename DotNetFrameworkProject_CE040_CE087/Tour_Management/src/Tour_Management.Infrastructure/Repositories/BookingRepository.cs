using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Tour_Management.Domain.Entities;
using Tour_Management.Domain.Interfaces;
using Tour_Management.Infrastructure.Data;

namespace Tour_Management.Infrastructure.Repositories;

public sealed class BookingRepository : IBookingRepository
{
    private readonly TourManagementDbContext _context;
    private readonly ILogger<BookingRepository> _logger;

    public BookingRepository(TourManagementDbContext context, ILogger<BookingRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Booking>> GetAllAsync(CancellationToken cancellationToken) =>
        await _context.Bookings.AsNoTracking().Include(b => b.Tour).Where(b => b.IsActive).OrderByDescending(b => b.BookingDate).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Booking>> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
        await _context.Bookings.AsNoTracking().Where(b => b.IsActive && b.Email == email).OrderByDescending(b => b.BookingDate).ToListAsync(cancellationToken);

    public Task<Booking?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _context.Bookings.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<Booking> AddAsync(Booking booking, CancellationToken cancellationToken)
    {
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created booking {BookingId}", booking.Id);
        return booking;
    }

    public async Task<Booking> UpdateAsync(Booking booking, CancellationToken cancellationToken)
    {
        _context.Bookings.Update(booking);
        await _context.SaveChangesAsync(cancellationToken);
        return booking;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (booking is null) return;
        booking.IsActive = false;
        booking.ModifiedDate = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken) =>
        _context.Bookings.AnyAsync(b => b.Id == id && b.IsActive, cancellationToken);

    public async Task<IReadOnlyList<Booking>> SearchAsync(string searchTerm, CancellationToken cancellationToken)
    {
        var term = searchTerm.Trim();
        return await _context.Bookings.AsNoTracking()
            .Where(b => b.IsActive && (EF.Functions.ILike(b.TourName, $"%{term}%") || EF.Functions.ILike(b.Place, $"%{term}%") || EF.Functions.ILike(b.Email, $"%{term}%") || EF.Functions.ILike(b.FirstName, $"%{term}%")))
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync(cancellationToken);
    }
}
