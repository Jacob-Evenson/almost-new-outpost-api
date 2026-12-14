using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Mvc;
using AlmostNewOutpost.Api.Models.Constants;
using Microsoft.AspNetCore.Authorization;

namespace AlmostNewOutpost.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/roles")]
public class AdminRolesController : ControllerBase
{
    private readonly IAdminRolesService _roles;

    public AdminRolesController(IAdminRolesService roles)
    {
        _roles = roles;
    }

    [HttpGet]
    public async Task<ActionResult<List<RoleDto>>> GetAllAsync()
    {
        List<RoleDto> roles = await _roles.GetAllAsync();

        return Ok(roles);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoleDto>> GetByIdAsync(int id)
    {
        RoleDto? role = await _roles.GetByIdAsync(id);

        if (role == null)
        {
            return Problem(
                title: "Role not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(role);
    }
    [HttpGet("{id:int}/users")]
    public async Task<ActionResult<List<AdminUserDto>>> GetUsersAsync(int id)
    {
        List<AdminUserDto>? users = await _roles.GetUsersAsync(id);

        if (users == null)
        {
            return Problem(
                title: "Role not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(users);
    }
}