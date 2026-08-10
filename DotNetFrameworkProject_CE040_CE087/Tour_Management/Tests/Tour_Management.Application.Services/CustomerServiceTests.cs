using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Entities;
using Tour_Management.Domain.Exceptions;
using Tour_Management.Domain.Interfaces;
using Xunit;

namespace Tour_Management.Application.Services;

public sealed class CustomerServiceTests
{
    private readonly Mock<ICustomerRepository> _repository = new();
    private CustomerService CreateService() => new(_repository.Object, NullLogger<CustomerService>.Instance);

    [Fact]
    public void Constructor_WithDependencies_CreatesInstance()
    {
        Assert.NotNull(CreateService());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedDtos()
    {
        _repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new[] { SampleCustomer(1), SampleCustomer(2) });
        var result = await CreateService().GetAllAsync(CancellationToken.None);
        Assert.Equal(2, result.Count);
        Assert.Equal("user1@example.com", result[0].Email);
    }

    [Fact]
    public async Task GetByIdAsync_WhenFound_ReturnsDto()
    {
        _repository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(SampleCustomer(1));
        var result = await CreateService().GetByIdAsync(1, CancellationToken.None);
        Assert.NotNull(result);
        Assert.Equal("First1", result!.FirstName);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        _repository.Setup(r => r.GetByIdAsync(404, It.IsAny<CancellationToken>())).ReturnsAsync((Customer?)null);
        Assert.Null(await CreateService().GetByIdAsync(404, CancellationToken.None));
    }

    [Fact]
    public async Task GetByEmailAsync_WhenFound_ReturnsDto()
    {
        _repository.Setup(r => r.GetByEmailAsync("a@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(SampleCustomer(7));
        var result = await CreateService().GetByEmailAsync("a@example.com", CancellationToken.None);
        Assert.NotNull(result);
        Assert.Equal(7, result!.Id);
    }

    [Fact]
    public async Task GetByEmailAsync_WhenMissing_ReturnsNull()
    {
        _repository.Setup(r => r.GetByEmailAsync("missing@example.com", It.IsAny<CancellationToken>())).ReturnsAsync((Customer?)null);
        Assert.Null(await CreateService().GetByEmailAsync("missing@example.com", CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_TrimsNamesAndEmailAndPersistsActiveCustomer()
    {
        _repository.Setup(r => r.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>())).ReturnsAsync((Customer c, CancellationToken _) => { c.Id = 12; return c; });
        var dto = new CustomerCreateDto { Email = " ada@example.com ", FirstName = " Ada ", LastName = " Lovelace ", Gender = "F", City = "London", CreatedBy = "me" };
        var result = await CreateService().CreateAsync(dto, CancellationToken.None);
        Assert.Equal(12, result.Id);
        Assert.Equal("ada@example.com", result.Email);
        Assert.Equal("Ada", result.FirstName);
        _repository.Verify(r => r.AddAsync(It.Is<Customer>(c => c.IsActive && c.LastName == "Lovelace" && c.CreatedBy == "me"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenMissing_ThrowsEntityNotFoundException()
    {
        _repository.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync((Customer?)null);
        var ex = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateService().UpdateAsync(5, ValidUpdate(), CancellationToken.None));
        Assert.Equal(nameof(Customer), ex.EntityName);
        Assert.Equal(5, ex.EntityId);
    }

    [Fact]
    public async Task UpdateAsync_WhenFound_UpdatesMutableFieldsAndSetsModifiedDate()
    {
        _repository.Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(SampleCustomer(2));
        _repository.Setup(r => r.UpdateAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>())).ReturnsAsync((Customer c, CancellationToken _) => c);
        var result = await CreateService().UpdateAsync(2, ValidUpdate(), CancellationToken.None);
        Assert.Equal("Updated", result.FirstName);
        Assert.False(result.IsActive);
        _repository.Verify(r => r.UpdateAsync(It.Is<Customer>(c => c.ModifiedBy == "admin" && c.ModifiedDate.HasValue), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DelegatesToRepository()
    {
        await CreateService().DeleteAsync(8, CancellationToken.None);
        _repository.Verify(r => r.DeleteAsync(8, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SearchAsync_WithNullSearchTerm_UsesEmptyStringAndMapsResults()
    {
        _repository.Setup(r => r.SearchAsync(string.Empty, It.IsAny<CancellationToken>())).ReturnsAsync(new[] { SampleCustomer(3) });
        var result = await CreateService().SearchAsync(null!, CancellationToken.None);
        Assert.Single(result);
        Assert.Equal(3, result[0].Id);
    }

    private static Customer SampleCustomer(int id) => new() { Id = id, Email = $"user{id}@example.com", FirstName = $"First{id}", LastName = "Last", Gender = "F", DateOfBirth = DateTime.UtcNow.Date, Street = "Street", City = "City", State = "State", IsActive = true };
    private static CustomerUpdateDto ValidUpdate() => new() { FirstName = " Updated ", LastName = " Person ", Gender = "X", DateOfBirth = DateTime.UtcNow.Date, Street = "S", City = "C", State = "ST", IsActive = false, ModifiedBy = "admin" };
}
