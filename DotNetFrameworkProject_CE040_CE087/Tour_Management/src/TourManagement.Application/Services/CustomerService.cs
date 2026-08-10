using Microsoft.Extensions.Logging;
using TourManagement.Application.DTOs;
using TourManagement.Domain.Entities;
using TourManagement.Domain.Exceptions;
using TourManagement.Domain.Interfaces.Repositories;
using TourManagement.Domain.Interfaces.Services;
namespace TourManagement.Application.Services;
public sealed class CustomerService(ICustomerRepository repository, ILogger<CustomerService> logger) : ICustomerService
{
    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default) => (await repository.GetAllAsync(cancellationToken)).Select(Map).ToList();
    public async Task<CustomerDto> GetByIdAsync(int id, CancellationToken cancellationToken = default) => Map(await repository.GetByIdAsync(id, cancellationToken) ?? throw new EntityNotFoundException(nameof(Customer), id));
    public async Task<CustomerDto> CreateAsync(CustomerCreateDto dto, CancellationToken cancellationToken = default) { logger.LogInformation("Creating customer {Email}", dto.Email); var entity = new Customer { Email = dto.Email, FirstName = dto.FirstName, LastName = dto.LastName, Gender = dto.Gender, DateOfBirth = dto.DateOfBirth, Street = dto.Street, City = dto.City, State = dto.State }; return Map(await repository.AddAsync(entity, cancellationToken)); }
    public async Task UpdateAsync(int id, CustomerUpdateDto dto, CancellationToken cancellationToken = default) { var entity = await repository.GetByIdAsync(id, cancellationToken) ?? throw new EntityNotFoundException(nameof(Customer), id); entity.Email = dto.Email; entity.FirstName = dto.FirstName; entity.LastName = dto.LastName; entity.Gender = dto.Gender; entity.DateOfBirth = dto.DateOfBirth; entity.Street = dto.Street; entity.City = dto.City; entity.State = dto.State; entity.ModifiedDate = DateTime.UtcNow; await repository.UpdateAsync(entity, cancellationToken); }
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => repository.DeleteAsync(id, cancellationToken);
    public async Task<IReadOnlyList<CustomerDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default) => (await repository.SearchAsync(searchTerm, cancellationToken)).Select(Map).ToList();
    private static CustomerDto Map(Customer e) => new(e.Id, e.Email, e.FirstName, e.LastName, e.Gender, e.DateOfBirth, e.Street, e.City, e.State);
}
