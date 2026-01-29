using System.Net.Http.Headers;
using System.Net.Http.Json;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Mobile.Admin.Services;

public class AdminApiService
{
    private readonly HttpClient _http;

    public AdminApiService()
    {
        _http = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };
    }

    public void SetToken(string token)
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", dto);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        if (result != null) SetToken(result.Token);
        return result;
    }

    public async Task<IEnumerable<ShiftDto>?> GetActiveVehiclesAsync()
    {
        return await _http.GetFromJsonAsync<IEnumerable<ShiftDto>>("api/admin/vehicles/active");
    }

    public async Task<VehicleDto?> RegisterVehicleAsync(RegisterVehicleDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/admin/vehicles/register", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<VehicleDto>();
    }

    public async Task NotifyDriverAsync(int vehicleId, string message)
    {
        await _http.PostAsJsonAsync($"api/admin/vehicles/{vehicleId}/notify-driver", new NotifyDriverDto { Message = message });
    }

    public async Task<IEnumerable<RouteDto>?> GetRoutesAsync()
    {
        return await _http.GetFromJsonAsync<IEnumerable<RouteDto>>("api/routes");
    }

    public async Task<IEnumerable<VehicleDto>?> GetVehiclesAsync()
    {
        return await _http.GetFromJsonAsync<IEnumerable<VehicleDto>>("api/vehicles");
    }
}
