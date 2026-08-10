using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TourManagement.Domain.Entities;
using TourManagement.Domain.Interfaces.Repositories;
using TourManagement.Infrastructure.Data;
namespace TourManagement.Infrastructure.Repositories;
public sealed class TourPackageRepository(ApplicationDbContext dbContext, ILogger<Repository<TourPackage>> logger) : Repository<TourPackage>(dbContext, logger), ITourPackageRepository
{
    public override async Task<IReadOnlyList<TourPackage>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default) => await DbContext.TourPackages.AsNoTracking().Where(x => x.IsActive && (x.Name.Contains(searchTerm) || x.Place.Contains(searchTerm) || x.Locations.Contains(searchTerm))).ToListAsync(cancellationToken);
}
