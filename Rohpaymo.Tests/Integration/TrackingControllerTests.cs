using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Rohpaymo.Shared.Models;
using Rohpaymo.Tests.Helpers;

namespace Rohpaymo.Tests.Integration;

public class TrackingControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public TrackingControllerTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task UpdateLocation_WithoutAuth_ReturnsUnauthorized()
    {
        var dto = new LocationUpdateDto
        {
            VehicleId = 1,
            Latitude = 38.56,
            Longitude = 68.77,
            Speed = 30,
            Timestamp = DateTime.UtcNow
        };

        var response = await _client.PostAsJsonAsync("/api/tracking/update-location", dto);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetVehicleLocation_NonExisting_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/tracking/vehicle/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetVehicleHistory_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/tracking/vehicle/1/history");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetActiveVehiclesOnRoute_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/tracking/route/1/vehicles");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task<string> GetDriverTokenAsync()
    {
        // Регистрируем пользователя
        var username = "driver_" + Guid.NewGuid().ToString("N")[..8];
        var registerDto = new RegisterDto
        {
            Username = username,
            Email = $"{username}@test.com",
            Password = "Test123!",
            FullName = "Водитель Тест"
        };

        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", registerDto);
        var result = await registerResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
        return result?.Token ?? "";
    }
}
