using AlmostNewOutpost.Api.Models.Entities;

namespace AlmostNewOutpost.Api.Repositories;

public interface IAdminRolesRepository
{
    Task<List<Role>> GetAllAsync();

    Task<Role?> GetByIdAsync(int id);
    Task<List<User>> GetActiveUsersByRoleIdAsync(int roleId);
}