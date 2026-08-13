using TourManagement.Domain.Entities;

namespace TourManagement.Application.Interfaces;

/// <summary>
/// Repository interface for Admin entity operations
/// </summary>
public interface IAdminRepository
{
    Task<Admin?> GetByIdAsync(int id);
    Task<Admin?> GetByUsernameAsync(string username);
    Task<IEnumerable<Admin>> GetAllAsync();
    Task<Admin> CreateAsync(Admin admin);
    Task<Admin> UpdateAsync(Admin admin);
    Task<bool> DeleteAsync(int id);
    Task<bool> ValidateCredentialsAsync(string username, string password);
}
