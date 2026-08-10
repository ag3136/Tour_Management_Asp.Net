using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TourManagement.Domain.Entities;
using TourManagement.Domain.Interfaces.Repositories;
using TourManagement.Infrastructure.Data;
namespace TourManagement.Infrastructure.Repositories;
public sealed class CustomerRepository(ApplicationDbContext dbContext, ILogger<Repository<Customer>> logger) : Repository<Customer>(dbContext, logger), ICustomerRepository
{
    public override async Task<IReadOnlyList<Customer>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default) => await DbContext.Customers.AsNoTracking().Where(x => x.IsActive && (x.Email.Contains(searchTerm) || x.FirstName.Contains(searchTerm) || x.LastName.Contains(searchTerm))).ToListAsync(cancellationToken);
}
