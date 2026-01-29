using System.Net;
using System.Net.Http.Json;
using Rohpaymo.Shared.Models;
using Rohpaymo.Tests.Helpers;

namespace Rohpaymo.Tests.Integration;

public class AuthControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_WithValidData_ReturnsToken()
    {
        // Arrange
        var dto = new RegisterDto
        {
            Username = "testuser_" + Guid.NewGuid().ToString("N")[..8],
            Email = $"test{Guid.NewGuid():N}@test.com",
            Password = "Test123!",
            FullName = "Тест Пользователь"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", dto);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(result);
        Assert.False(string.IsNullOrEmpty(result.Token));
        Assert.False(string.IsNullOrEmpty(result.RefreshToken));
        Assert.Equal(dto.Username, result.UserName);
        Assert.Contains("Passenger", result.Roles);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        // Arrange
        var dto = new LoginDto
        {
            Username = "nonexistent",
            Password = "wrong123"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", dto);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_ThenLogin_Succeeds()
    {
        // Arrange
        var username = "logintest_" + Guid.NewGuid().ToString("N")[..8];
        var registerDto = new RegisterDto
        {
            Username = username,
            Email = $"{username}@test.com",
            Password = "Test123!",
            FullName = "Логин Тест"
        };

        // Register
        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", registerDto);
        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        // Login
        var loginDto = new LoginDto { Username = username, Password = "Test123!" };
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

        // Assert
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        var result = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(result);
        Assert.Equal(username, result.UserName);
    }

    [Fact]
    public async Task Register_DuplicateUsername_ReturnsBadRequest()
    {
        // Arrange
        var username = "duplicate_" + Guid.NewGuid().ToString("N")[..8];
        var dto = new RegisterDto
        {
            Username = username,
            Email = $"{username}@test.com",
            Password = "Test123!",
            FullName = "Дубль"
        };

        // First registration
        await _client.PostAsJsonAsync("/api/auth/register", dto);

        // Second registration with same username
        dto.Email = $"{username}2@test.com";
        var response = await _client.PostAsJsonAsync("/api/auth/register", dto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
