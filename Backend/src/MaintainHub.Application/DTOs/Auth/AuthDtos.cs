namespace MaintainHub.Application.DTOs.Auth;

public record LoginRequest(string Email, string Password);

public record RefreshRequest(string RefreshToken);

public record AuthResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    UserProfileDto User);

public record UserProfileDto(
    int Id,
    string FullName,
    string Email,
    string Role,
    int? DefaultSiteId);

public record CreateUserRequest(
    string FullName,
    string Email,
    string Password,
    int RoleId,
    int? DefaultSiteId,
    string? PhoneNumber);

public record UpdateUserRequest(
    string FullName,
    int RoleId,
    int? DefaultSiteId,
    string? PhoneNumber,
    bool IsActive);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
