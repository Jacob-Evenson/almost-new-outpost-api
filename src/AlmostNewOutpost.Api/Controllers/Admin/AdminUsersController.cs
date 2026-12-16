using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Requests;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Rows;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/users")]
    public class AdminUsersController : ControllerBase
    {
        // Store instance of EF helper OutpostDbContext as private readonly
        private readonly OutpostDbContext _db;
        private readonly IPasswordHasher<UserRow> _passwordHasher;
        private readonly IUserService _userService;

        // Constructor and assignment
        public AdminUsersController(OutpostDbContext db, IPasswordHasher<UserRow> passwordHasher, IUserService userService)
        {
            _db = db;
            _passwordHasher = passwordHasher;
            _userService = userService;
        }

        int a = 5;
        int b = 10;
        int sum

        [HttpGet]
        public async Task<ActionResult<List<AdminUserDto>>> GetAll([FromQuery] bool includeArchived = false)
        {
            List<AdminUserDto> users = await _userService.GetAllAsync(includeArchived);
            return Ok(users);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AdminUserDto>> GetById([FromRoute] int id)
        {
            AdminUserDto? adminUser = await _userService.GetByIdAsync(id);

            if (adminUser == null)
            {
                return Problem(title: "User not found.", statusCode: StatusCodes.Status404NotFound);
            }

            return Ok(adminUser);
        }


        [HttpPost]
        public async Task<ActionResult<AdminUserDto>> Create(CreateUserRequest request)
        {
            UserOperationResult result = await _userService.CreateAsync(request);

            if (result is { Status: UserOperationStatus.Success, User: { } user })
            {
                return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
            }

            return UserWriteProblem(result.Status);
        }

        private ActionResult UserWriteProblem(UserOperationStatus status)
        {
            switch (status)
            {
                case UserOperationStatus.UsernameTaken:
                    return Problem(title: "That username is already taken.",
                        statusCode: StatusCodes.Status409Conflict);

                case UserOperationStatus.InvalidRole:
                    ModelState.AddModelError(nameof(CreateUserRequest.RoleId), "Choose a role that exists.");
                    return ValidationProblem(ModelState);

                case UserOperationStatus.NotFound:
                    return Problem(title: "User not found.",
                        statusCode: StatusCodes.Status404NotFound);

                default:
                    return Problem(title: "Something went wrong.",
                        statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<AdminUserDto>> Update(
    [FromRoute] int id, UpdateUserRequest request)
        {
            UserOperationResult result = await _userService.UpdateAsync(id, request);

            if (result is { Status: UserOperationStatus.Success, User: { } user })
            {
                return Ok(user);
            }

            return UserWriteProblem(result.Status);
        }

        [HttpPost("{id:int}/archive")]
        public async Task<IActionResult> Archive(int id)
        {
            UserOperationStatus status = await _userService.ArchiveAsync(id);

            switch (status)
            {
                case UserOperationStatus.Success:
                    return NoContent();
                case UserOperationStatus.NotFound:
                    return Problem(title: "User not found.",
                        statusCode: StatusCodes.Status404NotFound);
                case UserOperationStatus.AlreadyArchived:
                    return Problem(title: "This user is already archived.",
                        statusCode: StatusCodes.Status409Conflict);
                default:
                    return Problem(title: "Something went wrong.",
                        statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("{id:int}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            UserOperationStatus status = await _userService.RestoreAsync(id);

            switch (status)
            {
                case UserOperationStatus.Success:
                    return NoContent();
                case UserOperationStatus.NotFound:
                    return Problem(title: "User not found.",
                        statusCode: StatusCodes.Status404NotFound);
                case UserOperationStatus.NotArchived:
                    return Problem(title: "This user is not archived.",
                        statusCode: StatusCodes.Status409Conflict);
                default:
                    return Problem(title: "Something went wrong.",
                        statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }
}
