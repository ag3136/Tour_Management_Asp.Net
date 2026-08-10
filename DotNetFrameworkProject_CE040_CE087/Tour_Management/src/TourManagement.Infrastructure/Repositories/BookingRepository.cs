using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TourManagement.Domain.Entities;
using TourManagement.Domain.Interfaces.Repositories;
using TourManagement.Infrastructure.Data;
namespace TourManagement.Infrastructure.Repositories;
public sealed class BookingRepository(ApplicationDbContext dbContext, ILogger<Repository<Booking>> logger) : Repository<Booking>(dbContext, logger), IBookingRepository
{
    public override async Task<IReadOnlyList<Booking>> GetAllAsync(CancellationToken cancellationToken = default) => await DbContext.Bookings.AsNoTracking().Include(x => x.TourPackage).Include(x => x.Customer).Where(x => x.IsActive).ToListAsync(cancellationToken);
    public override async Task<IReadOnlyList<Booking>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default) => await DbContext.Bookings.AsNoTracking().Where(x => x.IsActive && (x.Email.Contains(searchTerm) || x.FirstName.Contains(searchTerm) || x.TourName.Contains(searchTerm))).ToListAsync(cancellationToken);
}
