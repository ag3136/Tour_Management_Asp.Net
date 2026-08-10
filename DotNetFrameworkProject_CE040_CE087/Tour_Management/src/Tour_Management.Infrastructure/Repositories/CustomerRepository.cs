using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Tour_Management.Domain.Entities;
using Tour_Management.Domain.Interfaces;
using Tour_Management.Infrastructure.Data;

namespace Tour_Management.Infrastructure.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly TourManagementDbContext _context;
    private readonly ILogger<CustomerRepository> _logger;

    public CustomerRepository(TourManagementDbContext context, ILogger<CustomerRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken) =>
        await _context.Customers.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.Email).ToListAsync(cancellationToken);

    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
        _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Email == email, cancellationToken);

    public async Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created customer {CustomerId}", customer.Id);
        return customer;
    }

    public async Task<Customer> UpdateAsync(Customer customer, CancellationToken cancellationToken)
    {
        _context.Customers.Update(customer);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Updated customer {CustomerId}", customer.Id);
        return customer;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (customer is null) return;
        customer.IsActive = false;
        customer.ModifiedDate = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken) =>
        _context.Customers.AnyAsync(c => c.Id == id && c.IsActive, cancellationToken);

    public async Task<IReadOnlyList<Customer>> SearchAsync(string searchTerm, CancellationToken cancellationToken)
    {
        var term = searchTerm.Trim();
        return await _context.Customers.AsNoTracking()
            .Where(c => c.IsActive && (EF.Functions.ILike(c.Email, $"%{term}%") || EF.Functions.ILike(c.FirstName, $"%{term}%") || EF.Functions.ILike(c.LastName, $"%{term}%")))
            .OrderBy(c => c.Email)
            .ToListAsync(cancellationToken);
    }
}
