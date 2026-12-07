using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.Auth;

namespace MaintainHub.Application.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request, string? ipAddress, CancellationToken ct = default);
    Task<Result<AuthResponse>> RefreshAsync(string refreshToken, string? ipAddress, CancellationToken ct = default);
    Task<Result> RevokeRefreshTokenAsync(string refreshToken, CancellationToken ct = default);
    Task<Result<UserProfileDto>> GetProfileAsync(int userId, CancellationToken ct = default);
}
