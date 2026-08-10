using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Tour_Management.Domain.Entities;
using Tour_Management.Domain.Interfaces;
using Tour_Management.Infrastructure.Data;

namespace Tour_Management.Infrastructure.Repositories;

public sealed class TourRepository : ITourRepository
{
    private readonly TourManagementDbContext _context;
    private readonly ILogger<TourRepository> _logger;

    public TourRepository(TourManagementDbContext context, ILogger<TourRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Tour>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Tours.AsNoTracking().Where(t => t.IsActive).OrderBy(t => t.Name).ToListAsync(cancellationToken);
    }

    public async Task<Tour?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Tours.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<Tour> AddAsync(Tour tour, CancellationToken cancellationToken)
    {
        _context.Tours.Add(tour);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created tour {TourId}", tour.Id);
        return tour;
    }

    public async Task<Tour> UpdateAsync(Tour tour, CancellationToken cancellationToken)
    {
        _context.Tours.Update(tour);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Updated tour {TourId}", tour.Id);
        return tour;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var tour = await _context.Tours.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (tour is null) return;
        tour.IsActive = false;
        tour.ModifiedDate = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Soft-deleted tour {TourId}", id);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
    {
        return _context.Tours.AnyAsync(t => t.Id == id && t.IsActive, cancellationToken);
    }

    public async Task<IReadOnlyList<Tour>> SearchAsync(string searchTerm, CancellationToken cancellationToken)
    {
        var term = searchTerm.Trim();
        return await _context.Tours.AsNoTracking()
            .Where(t => t.IsActive && (EF.Functions.ILike(t.Name, $"%{term}%") || EF.Functions.ILike(t.Place, $"%{term}%") || EF.Functions.ILike(t.Locations, $"%{term}%")))
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);
    }
}
