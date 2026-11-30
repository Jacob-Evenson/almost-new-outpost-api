using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Controllers.Admin
{
    // Attributes 
    [ApiController]
    [Route("api/admin/roles")]

    // Class and inheritance
    public class AdminRolesController : ControllerBase
    {
        // Store instance of EF helper OutpostDbContext as private readonly
        private readonly IAdminRolesService _roles;

        // Contructor and assignment
        public AdminRolesController(IAdminRolesService rolesService)
        {
           
            _roles = rolesService;
        }
        [HttpGet]
        public async Task<ActionResult<List<RoleDto>>> GetAll()
        {
            List<RoleDto> roles = await _roles.GetAll();
            return Ok(roles);
        }
    }



    }

