using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Repositories;
using AlmostNewOutpost.Api.Models.Requests;
using AlmostNewOutpost.Api.Models.Rows;
using Microsoft.AspNetCore.Identity;

namespace AlmostNewOutpost.Api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserAdminRepository _users;
        private readonly IAdminRolesRepository _roles;
        private readonly IPasswordHasher<UserRow> _passwordHasher;

        public UserService(
            IUserAdminRepository users,
            IAdminRolesRepository roles,
            IPasswordHasher<UserRow> passwordHasher)
        {
            _users = users;
            _roles = roles;
            _passwordHasher = passwordHasher;
        }
        public Task<List<AdminUserDto>> GetAllAsync(bool includeArchived)
        {
            return _users.GetAllAsync(includeArchived);
        }

        public async Task<UserOperationStatus> ArchiveAsync(int userId)
        {
            User? user = await _users.FindByIdAsync(userId);

            if (user == null)
            {
                return UserOperationStatus.NotFound;
            }

            if (user.ArchivedAtUtc != null)
            {
                return UserOperationStatus.AlreadyArchived;
            }

            user.ArchivedAtUtc = DateTime.UtcNow;
            await _users.SaveChangesAsync();

            return UserOperationStatus.Success;
        }

        public async Task<UserOperationStatus> RestoreAsync(int userId)
        {
            User? user = await _users.FindByIdAsync(userId);

            if (user == null)
            {
                return UserOperationStatus.NotFound;
            }

            if (user.ArchivedAtUtc == null)
            {
                return UserOperationStatus.NotArchived;
            }

            user.ArchivedAtUtc = null;
            await _users.SaveChangesAsync();

            return UserOperationStatus.Success;
        }
        public Task<AdminUserDto?> GetByIdAsync(int id)
        {
            return _users.GetByIdAsync(id);
        }
        public async Task<UserOperationResult> CreateAsync(CreateUserRequest request)
        {
            string username = request.Username.Trim();

            if (await _users.UsernameTakenAsync(username))
            {
                return new UserOperationResult(UserOperationStatus.UsernameTaken);
            }

            if (request.RoleId is not int roleId || await _roles.GetByIdAsync(roleId) is null)
            {
                return new UserOperationResult(UserOperationStatus.InvalidRole);
            }

            var user = new User
            {
                Username = username,
                PasswordHash = _passwordHasher.HashPassword(new UserRow(), request.Password),
                RoleId = roleId
            };

            _users.Add(user);
            return await SaveUserAsync(user);
        }

        private async Task<UserOperationResult> SaveUserAsync(User user)
        {
            if (!await _users.TrySaveUserWriteAsync())
            {
                return new UserOperationResult(UserOperationStatus.UsernameTaken);
            }

            AdminUserDto saved = await _users.GetByIdAsync(user.UserId)
                ?? throw new InvalidOperationException("Could not load the saved user.");

            return new UserOperationResult(UserOperationStatus.Success, saved);
        }
        public async Task<UserOperationResult> UpdateAsync(int id, UpdateUserRequest request)
        {
            User? user = await _users.FindByIdAsync(id);
            if (user is null)
            {
                return new UserOperationResult(UserOperationStatus.NotFound);
            }

            string username = request.Username.Trim();
            if (await _users.UsernameTakenAsync(username, excludedUserId: id))
            {
                return new UserOperationResult(UserOperationStatus.UsernameTaken);
            }

            if (request.RoleId is not int roleId || await _roles.GetByIdAsync(roleId) is null)
            {
                return new UserOperationResult(UserOperationStatus.InvalidRole);
            }

            user.Username = username;
            user.RoleId = roleId;
            return await SaveUserAsync(user);
        }
    }
}
