using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.Auth;

namespace MaintainHub.Application.Interfaces;

public interface IUserService
{
    Task<Result<List<UserProfileDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<UserProfileDto>> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<Result<UserProfileDto>> UpdateAsync(int id, UpdateUserRequest request, CancellationToken ct = default);
    Task<Result> ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken ct = default);
}
