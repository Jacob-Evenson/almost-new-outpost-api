using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Repositories;

public class AdminRolesRepository : IAdminRolesRepository
{
    private readonly OutpostDbContext _db;

    public AdminRolesRepository(OutpostDbContext db)
    {
        _db = db;
    }

    public async Task<List<Role>> GetAllAsync()
    {
        return await _db.Roles
            .OrderBy(role => role.RoleId)
            .ToListAsync();
    }

    public async Task<Role?> GetByIdAsync(int id)
    {
        return await _db.Roles
            .FirstOrDefaultAsync(role => role.RoleId == id);
    }
    public async Task<List<User>> GetActiveUsersByRoleIdAsync(int roleId)
    {
        return await _db.Users
            .Where(user => user.RoleId == roleId
                && user.ArchivedAtUtc == null)
            .OrderBy(user => user.UserId)
            .ToListAsync();
    }
}