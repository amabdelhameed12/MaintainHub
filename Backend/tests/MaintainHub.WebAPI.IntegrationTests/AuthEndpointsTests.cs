using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MaintainHub.Application.DTOs.Auth;
using Xunit;

namespace MaintainHub.WebAPI.IntegrationTests;

public class AuthEndpointsTests : IClassFixture<MaintainHubApiFactory>
{
    private readonly HttpClient _client;

    public AuthEndpointsTests(MaintainHubApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_with_seeded_admin_returns_tokens()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("admin@maintainhub.demo", "Passw0rd!"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<AuthResponse>();
        body.Should().NotBeNull();
        body!.AccessToken.Should().NotBeNullOrWhiteSpace();
        body.User.Email.Should().Be("admin@maintainhub.demo");
    }

    [Fact]
    public async Task Login_with_wrong_password_returns_bad_request()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("admin@maintainhub.demo", "WrongPassword!"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Protected_endpoint_requires_authentication()
    {
        var response = await _client.GetAsync("/api/work-orders");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
