using Microsoft.EntityFrameworkCore;
using TourManagement.Application.Interfaces;
using TourManagement.Domain.Entities;
using TourManagement.Infrastructure.Data;

namespace TourManagement.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Admin entity
/// </summary>
public class AdminRepository : IAdminRepository
{
    private readonly TourManagementDbContext _context;

    public AdminRepository(TourManagementDbContext context)
    {
        _context = context;
    }

    public async Task<Admin?> GetByIdAsync(int id)
    {
        return await _context.Admins.FindAsync(id);
    }

    public async Task<Admin?> GetByUsernameAsync(string username)
    {
        return await _context.Admins
            .FirstOrDefaultAsync(a => a.Username == username);
    }

    public async Task<IEnumerable<Admin>> GetAllAsync()
    {
        return await _context.Admins.ToListAsync();
    }

    public async Task<Admin> CreateAsync(Admin admin)
    {
        _context.Admins.Add(admin);
        await _context.SaveChangesAsync();
        return admin;
    }

    public async Task<Admin> UpdateAsync(Admin admin)
    {
        _context.Admins.Update(admin);
        await _context.SaveChangesAsync();
        return admin;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var admin = await _context.Admins.FindAsync(id);
        if (admin == null)
        {
            return false;
        }

        _context.Admins.Remove(admin);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ValidateCredentialsAsync(string username, string password)
    {
        var admin = await _context.Admins
            .FirstOrDefaultAsync(a => a.Username == username && a.Password == password);
        return admin != null;
    }
}
