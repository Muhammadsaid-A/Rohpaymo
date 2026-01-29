using System.Net;
using System.Net.Http.Json;
using Rohpaymo.Shared.Models;
using Rohpaymo.Tests.Helpers;

namespace Rohpaymo.Tests.Integration;

public class AdminControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AdminControllerTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task RegisterVehicle_WithoutAuth_ReturnsUnauthorized()
    {
        var dto = new RegisterVehicleDto
        {
            Number = "TEST-01",
            Model = "Test Bus",
            RouteId = 1
        };

        var response = await _client.PostAsJsonAsync("/api/admin/vehicles/register", dto);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetActiveVehicles_WithoutAuth_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/admin/vehicles/active");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task NotifyDriver_WithoutAuth_ReturnsUnauthorized()
    {
        var dto = new NotifyDriverDto { Message = "Тест" };
        var response = await _client.PostAsJsonAsync("/api/admin/vehicles/1/notify-driver", dto);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task RegisterVehicle_WithPassengerRole_ReturnsForbidden()
    {
        // Регистрируем обычного пользователя (получит роль Passenger)
        var username = "passenger_" + Guid.NewGuid().ToString("N")[..8];
        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", new RegisterDto
        {
            Username = username,
            Email = $"{username}@test.com",
            Password = "Test123!",
            FullName = "Пассажир"
        });

        var auth = await registerResponse.Content.ReadFromJsonAsync<AuthResponseDto>();

        // Пробуем доступ к Admin endpoints
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/admin/vehicles/register");
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", auth!.Token);
        request.Content = JsonContent.Create(new RegisterVehicleDto
        {
            Number = "TEST-01", Model = "Test", RouteId = 1
        });

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
