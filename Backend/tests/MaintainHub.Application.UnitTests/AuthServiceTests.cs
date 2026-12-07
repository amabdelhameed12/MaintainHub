using FluentAssertions;
using MaintainHub.Application.DTOs.Auth;
using MaintainHub.Application.Interfaces;
using MaintainHub.Application.Services;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Repositories;
using Moq;
using Xunit;

namespace MaintainHub.Application.UnitTests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokens = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtTokenService> _jwtTokenService = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _sut = new AuthService(_users.Object, _refreshTokens.Object, _unitOfWork.Object,
            _passwordHasher.Object, _jwtTokenService.Object);
    }

    private static User SampleUser() => new()
    {
        Id = 1,
        Email = "tech@maintainhub.demo",
        FullName = "Tech",
        PasswordHash = "hashed",
        Role = new Role { Name = "Technician" }
    };

    [Fact]
    public async Task LoginAsync_fails_for_unknown_email()
    {
        _users.Setup(u => u.GetByEmailAsync("missing@maintainhub.demo", default)).ReturnsAsync((User?)null);

        var result = await _sut.LoginAsync(new LoginRequest("missing@maintainhub.demo", "whatever"), null);

        result.Succeeded.Should().BeFalse();
    }

    [Fact]
    public async Task LoginAsync_fails_for_wrong_password()
    {
        var user = SampleUser();
        _users.Setup(u => u.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
        _passwordHasher.Setup(p => p.Verify("wrong", user.PasswordHash)).Returns(false);

        var result = await _sut.LoginAsync(new LoginRequest(user.Email, "wrong"), null);

        result.Succeeded.Should().BeFalse();
    }

    [Fact]
    public async Task LoginAsync_succeeds_and_issues_tokens()
    {
        var user = SampleUser();
        _users.Setup(u => u.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);
        _passwordHasher.Setup(p => p.Verify("correct", user.PasswordHash)).Returns(true);
        _jwtTokenService.Setup(j => j.GenerateAccessToken(user))
            .Returns(new AccessTokenResult("access-token", DateTime.UtcNow.AddMinutes(30)));
        _jwtTokenService.Setup(j => j.GenerateRefreshToken()).Returns("refresh-token");
        _jwtTokenService.Setup(j => j.HashRefreshToken("refresh-token")).Returns("hashed-refresh-token");

        var result = await _sut.LoginAsync(new LoginRequest(user.Email, "correct"), "127.0.0.1");

        result.Succeeded.Should().BeTrue();
        result.Value!.AccessToken.Should().Be("access-token");
        result.Value.User.Email.Should().Be(user.Email);
        _refreshTokens.Verify(r => r.Add(It.Is<RefreshToken>(t => t.TokenHash == "hashed-refresh-token")), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_fails_for_inactive_user()
    {
        var user = SampleUser();
        user.Deactivate();
        _users.Setup(u => u.GetByEmailAsync(user.Email, default)).ReturnsAsync(user);

        var result = await _sut.LoginAsync(new LoginRequest(user.Email, "correct"), null);

        result.Succeeded.Should().BeFalse();
    }
}
