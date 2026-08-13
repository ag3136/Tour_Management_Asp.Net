using Microsoft.EntityFrameworkCore;
using TourManagement.Application.Interfaces;
using TourManagement.Domain.Entities;
using TourManagement.Infrastructure.Data;

namespace TourManagement.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Tour entity
/// </summary>
public class TourRepository : ITourRepository
{
    private readonly TourManagementDbContext _context;

    public TourRepository(TourManagementDbContext context)
    {
        _context = context;
    }

    public async Task<Tour?> GetByIdAsync(int id)
    {
        return await _context.Tours
            .Include(t => t.Bookings)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<Tour>> GetAllAsync()
    {
        return await _context.Tours
            .Include(t => t.Bookings)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tour>> GetActiveToursAsync()
    {
        return await _context.Tours
            .Where(t => t.IsActive)
            .Include(t => t.Bookings)
            .ToListAsync();
    }

    public async Task<Tour> CreateAsync(Tour tour)
    {
        _context.Tours.Add(tour);
        await _context.SaveChangesAsync();
        return tour;
    }

    public async Task<Tour> UpdateAsync(Tour tour)
    {
        _context.Tours.Update(tour);
        await _context.SaveChangesAsync();
        return tour;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var tour = await _context.Tours.FindAsync(id);
        if (tour == null)
        {
            return false;
        }

        _context.Tours.Remove(tour);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Tour>> SearchToursAsync(string searchTerm)
    {
        return await _context.Tours
            .Where(t => t.TourName.Contains(searchTerm) || 
                       t.Place.Contains(searchTerm) ||
                       t.Locations.Contains(searchTerm))
            .Include(t => t.Bookings)
            .ToListAsync();
    }
}
