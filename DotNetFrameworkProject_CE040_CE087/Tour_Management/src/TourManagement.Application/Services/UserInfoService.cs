using AutoMapper;
using Microsoft.Extensions.Logging;
using TourManagement.Domain.Entities;
using TourManagement.Domain.DTOs;
using TourManagement.Domain.Interfaces.Repositories;
using TourManagement.Domain.Interfaces.Services;

namespace TourManagement.Application.Services;

/// <summary>
/// Service for managing user information
/// </summary>
public class UserInfoService : IUserInfoService
{
    private readonly IUserInfoRepository _userInfoRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UserInfoService> _logger;

    public UserInfoService(
        IUserInfoRepository userInfoRepository,
        IMapper mapper,
        ILogger<UserInfoService> logger)
    {
        _userInfoRepository = userInfoRepository ?? throw new ArgumentNullException(nameof(userInfoRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<UserInfoDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving all users");
            var users = await _userInfoRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<UserInfoDto>>(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all users");
            throw;
        }
    }

    public async Task<UserInfoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving user with ID: {UserId}", id);
            var user = await _userInfoRepository.GetByIdAsync(id, cancellationToken);
            return user != null ? _mapper.Map<UserInfoDto>(user) : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user with ID: {UserId}", id);
            throw;
        }
    }

    public async Task<UserInfoDto> CreateAsync(UserInfoCreateDto createDto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating new user: {Email}", createDto.Email);
            
            // Check if user already exists
            var existingUser = await _userInfoRepository.GetByEmailAsync(createDto.Email, cancellationToken);
            if (existingUser != null)
            {
                _logger.LogWarning("User with email {Email} already exists", createDto.Email);
                throw new InvalidOperationException($"User with email {createDto.Email} already exists");
            }

            var user = _mapper.Map<UserInfo>(createDto);
            var createdUser = await _userInfoRepository.AddAsync(user, cancellationToken);
            _logger.LogInformation("User created successfully with ID: {UserId}", createdUser.Id);
            return _mapper.Map<UserInfoDto>(createdUser);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user: {Email}", createDto.Email);
            throw;
        }
    }

    public async Task UpdateAsync(int id, UserInfoUpdateDto updateDto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating user with ID: {UserId}", id);
            var existingUser = await _userInfoRepository.GetByIdAsync(id, cancellationToken);
            if (existingUser == null)
            {
                _logger.LogWarning("User with ID: {UserId} not found", id);
                throw new KeyNotFoundException($"User with ID {id} not found");
            }

            _mapper.Map(updateDto, existingUser);
            existingUser.ModifiedDate = DateTime.UtcNow;
            await _userInfoRepository.UpdateAsync(existingUser, cancellationToken);
            _logger.LogInformation("User with ID: {UserId} updated successfully", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID: {UserId}", id);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting user with ID: {UserId}", id);
            await _userInfoRepository.DeleteAsync(id, cancellationToken);
            _logger.LogInformation("User with ID: {UserId} deleted successfully", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user with ID: {UserId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<UserInfoDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Searching users with term: {SearchTerm}", searchTerm);
            var users = await _userInfoRepository.SearchAsync(searchTerm, cancellationToken);
            return _mapper.Map<IEnumerable<UserInfoDto>>(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching users with term: {SearchTerm}", searchTerm);
            throw;
        }
    }

    public async Task<UserInfoDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving user with email: {Email}", email);
            var user = await _userInfoRepository.GetByEmailAsync(email, cancellationToken);
            return user != null ? _mapper.Map<UserInfoDto>(user) : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user with email: {Email}", email);
            throw;
        }
    }

    public async Task<UserInfoDto?> ValidateUserAsync(UserLoginDto loginDto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Validating user: {Email}", loginDto.Email);
            var user = await _userInfoRepository.ValidateUserAsync(loginDto.Email, loginDto.Password, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("Invalid login attempt for email: {Email}", loginDto.Email);
                return null;
            }
            
            _logger.LogInformation("User validated successfully: {Email}", loginDto.Email);
            return _mapper.Map<UserInfoDto>(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating user: {Email}", loginDto.Email);
            throw;
        }
    }
}
