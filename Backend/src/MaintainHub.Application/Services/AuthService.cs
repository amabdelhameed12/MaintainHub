using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.Auth;
using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Repositories;

namespace MaintainHub.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    private const int RefreshTokenLifetimeDays = 14;

    public AuthService(
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, string? ipAddress, CancellationToken ct = default)
    {
        var user = await _users.GetByEmailAsync(request.Email, ct);
        if (user is null || !user.IsActive || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            return Result<AuthResponse>.Failure("Invalid email or password.");

        var response = await IssueTokensAsync(user, ipAddress, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result<AuthResponse>.Success(response);
    }

    public async Task<Result<AuthResponse>> RefreshAsync(string refreshToken, string? ipAddress, CancellationToken ct = default)
    {
        var tokenHash = _jwtTokenService.HashRefreshToken(refreshToken);
        var existing = await _refreshTokens.GetByTokenHashAsync(tokenHash, ct);

        if (existing is null || !existing.IsActive)
            return Result<AuthResponse>.Failure("Invalid or expired refresh token.");

        var user = await _users.GetWithRoleAsync(existing.UserId, ct);
        if (user is null || !user.IsActive)
            return Result<AuthResponse>.Failure("Invalid or expired refresh token.");

        var newRefreshTokenPlain = _jwtTokenService.GenerateRefreshToken();
        var newRefreshTokenHash = _jwtTokenService.HashRefreshToken(newRefreshTokenPlain);
        existing.Revoke(newRefreshTokenHash);

        var accessToken = _jwtTokenService.GenerateAccessToken(user);

        _refreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = newRefreshTokenHash,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(RefreshTokenLifetimeDays),
            CreatedByIp = ipAddress
        });

        await _unitOfWork.SaveChangesAsync(ct);

        return Result<AuthResponse>.Success(new AuthResponse(
            accessToken.Token,
            accessToken.ExpiresAtUtc,
            newRefreshTokenPlain,
            ToProfile(user)));
    }

    public async Task<Result> RevokeRefreshTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        var tokenHash = _jwtTokenService.HashRefreshToken(refreshToken);
        var existing = await _refreshTokens.GetByTokenHashAsync(tokenHash, ct);
        if (existing is null || !existing.IsActive)
            return Result.Failure("Token not found.");

        existing.Revoke();
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<UserProfileDto>> GetProfileAsync(int userId, CancellationToken ct = default)
    {
        var user = await _users.GetWithRoleAsync(userId, ct);
        if (user is null)
            return Result<UserProfileDto>.Failure("User not found.");

        return Result<UserProfileDto>.Success(ToProfile(user));
    }

    private Task<AuthResponse> IssueTokensAsync(User user, string? ipAddress, CancellationToken ct)
    {
        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        var refreshTokenPlain = _jwtTokenService.GenerateRefreshToken();

        _refreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = _jwtTokenService.HashRefreshToken(refreshTokenPlain),
            ExpiresAtUtc = DateTime.UtcNow.AddDays(RefreshTokenLifetimeDays),
            CreatedByIp = ipAddress
        });

        return Task.FromResult(new AuthResponse(accessToken.Token, accessToken.ExpiresAtUtc, refreshTokenPlain, ToProfile(user)));
    }

    private static UserProfileDto ToProfile(User user) =>
        new(user.Id, user.FullName, user.Email, user.Role.Name, user.DefaultSiteId);
}
