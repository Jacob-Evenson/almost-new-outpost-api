using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Repositories;

namespace AlmostNewOutpost.Api.Services;

public class AdminRolesService : IAdminRolesService
{
    private readonly IAdminRolesRepository _roles;

    public AdminRolesService(IAdminRolesRepository roles)
    {
        _roles = roles;
    }

    public async Task<List<RoleDto>> GetAllAsync()
    {
        List<Role> roles = await _roles.GetAllAsync();

        return roles.Select(ToDto).ToList();
    }

    public async Task<RoleDto?> GetByIdAsync(int id)
    {
        Role? role = await _roles.GetByIdAsync(id);

        if (role == null)
        {
            return null;
        }

        return ToDto(role);
    }

    private static RoleDto ToDto(Role role)
    {
        return new RoleDto
        {
            RoleId = role.RoleId,
            RoleName = role.RoleName
        };
    }
}