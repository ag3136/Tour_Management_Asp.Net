using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Tour_Management.Domain.Entities;
using Tour_Management.Infrastructure.Data;
using Xunit;

namespace Tour_Management.Infrastructure.Repositories;

public sealed class TourRepositoryTests
{
    [Fact]
    public void Constructor_WithDependencies_CreatesInstance()
    {
        using var context = CreateContext();
        Assert.NotNull(new TourRepository(context, NullLogger<TourRepository>.Instance));
    }

    [Fact]
    public async Task AddGetUpdateDeleteAndExistsAsync_CoverRepositoryPaths()
    {
        await using var context = CreateContext();
        var repository = new TourRepository(context, NullLogger<TourRepository>.Instance);
        var tour = await repository.AddAsync(new Tour { Name = "B", Place = "Goa", Days = 3, Price = 100m, Locations = "Beach", Description = "Desc", CreatedBy = "test" }, CancellationToken.None);
        Assert.True(tour.Id > 0);
        Assert.True(await repository.ExistsAsync(tour.Id, CancellationToken.None));
        Assert.NotNull(await repository.GetByIdAsync(tour.Id, CancellationToken.None));

        tour.Name = "A";
        await repository.UpdateAsync(tour, CancellationToken.None);
        var all = await repository.GetAllAsync(CancellationToken.None);
        Assert.Single(all);
        Assert.Equal("A", all[0].Name);

        await repository.DeleteAsync(tour.Id, CancellationToken.None);
        Assert.False(await repository.ExistsAsync(tour.Id, CancellationToken.None));
        Assert.Empty(await repository.GetAllAsync(CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_WhenMissing_DoesNotThrow()
    {
        await using var context = CreateContext();
        var repository = new TourRepository(context, NullLogger<TourRepository>.Instance);
        await repository.DeleteAsync(999, CancellationToken.None);
        Assert.Empty(await context.Tours.ToListAsync());
    }

    private static TourManagementDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<TourManagementDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        return new TourManagementDbContext(options);
    }
}
