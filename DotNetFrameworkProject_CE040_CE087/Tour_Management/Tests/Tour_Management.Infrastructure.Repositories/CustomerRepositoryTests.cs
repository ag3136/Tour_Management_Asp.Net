using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Tour_Management.Domain.Entities;
using Tour_Management.Infrastructure.Data;
using Xunit;

namespace Tour_Management.Infrastructure.Repositories;

public sealed class CustomerRepositoryTests
{
    [Fact]
    public void Constructor_WithDependencies_CreatesInstance()
    {
        using var context = CreateContext();
        Assert.NotNull(new CustomerRepository(context, NullLogger<CustomerRepository>.Instance));
    }

    [Fact]
    public async Task AddGetByEmailUpdateDeleteAndExistsAsync_CoverRepositoryPaths()
    {
        await using var context = CreateContext();
        var repository = new CustomerRepository(context, NullLogger<CustomerRepository>.Instance);
        var customer = await repository.AddAsync(new Customer { Email = "b@example.com", FirstName = "Bee", LastName = "User", CreatedBy = "test" }, CancellationToken.None);
        Assert.True(customer.Id > 0);
        Assert.True(await repository.ExistsAsync(customer.Id, CancellationToken.None));
        Assert.NotNull(await repository.GetByIdAsync(customer.Id, CancellationToken.None));
        Assert.NotNull(await repository.GetByEmailAsync("b@example.com", CancellationToken.None));

        customer.Email = "a@example.com";
        await repository.UpdateAsync(customer, CancellationToken.None);
        var all = await repository.GetAllAsync(CancellationToken.None);
        Assert.Single(all);
        Assert.Equal("a@example.com", all[0].Email);

        await repository.DeleteAsync(customer.Id, CancellationToken.None);
        Assert.False(await repository.ExistsAsync(customer.Id, CancellationToken.None));
        Assert.Empty(await repository.GetAllAsync(CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_WhenMissing_DoesNotThrow()
    {
        await using var context = CreateContext();
        var repository = new CustomerRepository(context, NullLogger<CustomerRepository>.Instance);
        await repository.DeleteAsync(999, CancellationToken.None);
        Assert.Empty(await context.Customers.ToListAsync());
    }

    private static TourManagementDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<TourManagementDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        return new TourManagementDbContext(options);
    }
}
