using MaintainHub.Application.Common;
using MaintainHub.Application.DTOs.Auth;
using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Repositories;

namespace MaintainHub.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IUserRepository users, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
    {
        _users = users;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<List<UserProfileDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await _users.FindAsync(u => !u.IsDeleted, ct);
        return Result<List<UserProfileDto>>.Success(
            users.Select(u => new UserProfileDto(u.Id, u.FullName, u.Email, u.Role.Name, u.DefaultSiteId)).ToList());
    }

    public async Task<Result<UserProfileDto>> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        if (await _users.AnyAsync(u => u.Email == request.Email, ct))
            return Result<UserProfileDto>.Failure("A user with this email already exists.");

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = _passwordHasher.Hash(request.Password),
            RoleId = request.RoleId,
            DefaultSiteId = request.DefaultSiteId,
            PhoneNumber = request.PhoneNumber
        };

        _users.Add(user);
        await _unitOfWork.SaveChangesAsync(ct);

        var withRole = await _users.GetWithRoleAsync(user.Id, ct);
        return Result<UserProfileDto>.Success(
            new UserProfileDto(user.Id, user.FullName, user.Email, withRole!.Role.Name, user.DefaultSiteId));
    }

    public async Task<Result<UserProfileDto>> UpdateAsync(int id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var user = await _users.GetWithRoleAsync(id, ct);
        if (user is null)
            return Result<UserProfileDto>.Failure("User not found.");

        user.FullName = request.FullName;
        user.RoleId = request.RoleId;
        user.DefaultSiteId = request.DefaultSiteId;
        user.PhoneNumber = request.PhoneNumber;
        if (request.IsActive) user.Activate(); else user.Deactivate();

        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(ct);

        var refreshed = await _users.GetWithRoleAsync(id, ct);
        return Result<UserProfileDto>.Success(
            new UserProfileDto(refreshed!.Id, refreshed.FullName, refreshed.Email, refreshed.Role.Name, refreshed.DefaultSiteId));
    }

    public async Task<Result> ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(userId, ct);
        if (user is null)
            return Result.Failure("User not found.");

        if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
            return Result.Failure("Current password is incorrect.");

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
