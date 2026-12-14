using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Repositories
{
    public class UserAdminRepository : IUserAdminRepository
    {
        private readonly OutpostDbContext _db;

        public UserAdminRepository(OutpostDbContext db)
        {
            _db = db;
        }

        public async Task<List<AdminUserDto>> GetAllAsync(bool includeArchived)
        {
            List<AdminUserDto> users = await (
               from user in _db.Users
               join role in _db.Roles on user.RoleId equals role.RoleId
               where includeArchived || user.ArchivedAtUtc == null
               orderby user.Username
               select new AdminUserDto
               {
                   Id = user.UserId,
                   Username = user.Username,
                   RoleId = role.RoleId,
                   Role = role.RoleName,
                   ArchivedAtUtc = user.ArchivedAtUtc,
               }).ToListAsync();

            return users;
        }
        public async Task<AdminUserDto?> GetByIdAsync(int id)
        {
            return await (
                from user in _db.Users
                join role in _db.Roles on user.RoleId equals role.RoleId
                where user.UserId == id
                select new AdminUserDto
                {
                    Id = user.UserId,
                    Username = user.Username,
                    RoleId = role.RoleId,
                    Role = role.RoleName,
                    ArchivedAtUtc = user.ArchivedAtUtc,
                }).FirstOrDefaultAsync();
        }

        public async Task<User?> FindByIdAsync(int userId)
        {

            return await _db.Users.FindAsync(userId);
        }
        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
        public Task<bool> UsernameTakenAsync(string username, int? excludedUserId = null)
        {
            var matches = _db.Users.Where(user => user.Username == username);

            if (excludedUserId.HasValue)
            {
                matches = matches.Where(user => user.UserId != excludedUserId.Value);
            }

            return matches.AnyAsync();
        }

        public void Add(User user)
        {
            _db.Users.Add(user);
        }

        public async Task<bool> TrySaveUserWriteAsync()
        {
            try
            {
                await SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex)
                when (DatabaseErrors.GetErrorNumber(ex) == DatabaseErrors.DuplicateKey)
            {
                return false;
            }
        }
    }
}
