using Tour_Management.Application.DTOs;

namespace Tour_Management.Domain.Interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<CustomerDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<CustomerDto?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<CustomerDto> CreateAsync(CustomerCreateDto dto, CancellationToken cancellationToken);
    Task<CustomerDto> UpdateAsync(int id, CustomerUpdateDto dto, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<CustomerDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken);
}
