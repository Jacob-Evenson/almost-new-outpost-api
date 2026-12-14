using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Repositories
{
    public interface IUserAdminRepository
    {
        Task<List<AdminUserDto>> GetAllAsync(bool includeArchived);
        Task<User?> FindByIdAsync(int userId);
        Task SaveChangesAsync();
        Task<AdminUserDto?> GetByIdAsync(int id);
        Task<bool> UsernameTakenAsync(string username, int? excludedUserId = null);
        void Add(User user);
        Task<bool> TrySaveUserWriteAsync();

    }
}
