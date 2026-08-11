using TourManagement.Domain.DTOs;
/// </summary>
public interface IUserInfoService
{
    Task<IEnumerable<UserInfoDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UserInfoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<UserInfoDto> CreateAsync(UserInfoCreateDto createDto, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, UserInfoUpdateDto updateDto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserInfoDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<UserInfoDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<UserInfoDto?> ValidateUserAsync(UserLoginDto loginDto, CancellationToken cancellationToken = default);
}
