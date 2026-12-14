using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Requests;
namespace AlmostNewOutpost.Api.Services;

public interface IUserService
{
    Task<List<AdminUserDto>> GetAllAsync(bool includeArchived);
    Task<UserOperationStatus> ArchiveAsync(int id);
    Task<UserOperationStatus> RestoreAsync(int id);
    Task<AdminUserDto?> GetByIdAsync(int id);
    Task<UserOperationResult> CreateAsync(CreateUserRequest request);
    Task<UserOperationResult> UpdateAsync(int id, UpdateUserRequest request);
}