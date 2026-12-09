using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Mvc;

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
    [ProducesResponseType<List<RoleDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RoleDto>>> GetAllAsync()
    {
        List<RoleDto> roles = await _roles.GetAllAsync();

        return Ok(roles);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<RoleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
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
}