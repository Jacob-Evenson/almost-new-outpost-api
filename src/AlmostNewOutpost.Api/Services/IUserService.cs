using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Services;

public interface IUserService
{
    Task<List<AdminUserDto>> GetAllAsync(bool includeArchived);
    Task<UserOperationStatus> ArchiveAsync(int id);
    Task<UserOperationStatus> RestoreAsync(int id);
    Task<AdminUserDto?> GetByIdAsync(int id);
}