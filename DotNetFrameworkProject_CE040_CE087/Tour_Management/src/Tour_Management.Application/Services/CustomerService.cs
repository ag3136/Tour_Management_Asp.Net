using Microsoft.Extensions.Logging;
using Tour_Management.Application.DTOs;
using Tour_Management.Domain.Entities;
using Tour_Management.Domain.Exceptions;
using Tour_Management.Domain.Interfaces;

namespace Tour_Management.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(ICustomerRepository repository, ILogger<CustomerService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken) =>
        (await _repository.GetAllAsync(cancellationToken)).Select(ToDto).ToList();

    public async Task<CustomerDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(id, cancellationToken);
        return customer is null ? null : ToDto(customer);
    }

    public async Task<CustomerDto?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByEmailAsync(email, cancellationToken);
        return customer is null ? null : ToDto(customer);
    }

    public async Task<CustomerDto> CreateAsync(CustomerCreateDto dto, CancellationToken cancellationToken)
    {
        var customer = new Customer
        {
            Email = dto.Email.Trim(),
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Gender = dto.Gender,
            DateOfBirth = dto.DateOfBirth,
            Street = dto.Street,
            City = dto.City,
            State = dto.State,
            CreatedBy = dto.CreatedBy,
            CreatedDate = DateTime.UtcNow,
            IsActive = true
        };
        _logger.LogInformation("Creating customer profile for {Email}", customer.Email);
        return ToDto(await _repository.AddAsync(customer, cancellationToken));
    }

    public async Task<CustomerDto> UpdateAsync(int id, CustomerUpdateDto dto, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken) ?? throw new EntityNotFoundException(nameof(Customer), id);
        existing.FirstName = dto.FirstName.Trim();
        existing.LastName = dto.LastName.Trim();
        existing.Gender = dto.Gender;
        existing.DateOfBirth = dto.DateOfBirth;
        existing.Street = dto.Street;
        existing.City = dto.City;
        existing.State = dto.State;
        existing.IsActive = dto.IsActive;
        existing.ModifiedBy = dto.ModifiedBy;
        existing.ModifiedDate = DateTime.UtcNow;
        return ToDto(await _repository.UpdateAsync(existing, cancellationToken));
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken) => _repository.DeleteAsync(id, cancellationToken);

    public async Task<IReadOnlyList<CustomerDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken) =>
        (await _repository.SearchAsync(searchTerm ?? string.Empty, cancellationToken)).Select(ToDto).ToList();

    private static CustomerDto ToDto(Customer customer) => new(customer.Id, customer.Email, customer.FirstName, customer.LastName, customer.Gender, customer.DateOfBirth, customer.Street, customer.City, customer.State, customer.IsActive);
}
