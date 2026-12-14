using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Services;

public interface IAdminRolesService
{
    Task<List<RoleDto>> GetAllAsync();

    Task<RoleDto?> GetByIdAsync(int id);
    Task<List<AdminUserDto>?> GetUsersAsync(int roleId);
}