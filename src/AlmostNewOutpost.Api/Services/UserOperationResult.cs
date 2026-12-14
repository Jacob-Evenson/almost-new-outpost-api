using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Services;

public sealed record UserOperationResult(UserOperationStatus Status, AdminUserDto? User = null);