using System.Net.Http.Headers;
using System.Net.Http.Json;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Mobile.Driver.Services;

public class ApiService
{
    private readonly HttpClient _http;
    private string? _token;

    public ApiService()
    {
        _http = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };
    }

    public void SetBaseUrl(string url)
    {
        _http.BaseAddress = new Uri(url);
    }

    public void SetToken(string token)
    {
        _token = token;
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

    public async Task<IEnumerable<RouteDto>?> GetRoutesAsync()
    {
        return await _http.GetFromJsonAsync<IEnumerable<RouteDto>>("api/routes");
    }

    public async Task<RouteDetailDto?> GetRouteAsync(int routeId)
    {
        return await _http.GetFromJsonAsync<RouteDetailDto>($"api/routes/{routeId}");
    }

    public async Task<ShiftDto?> StartShiftAsync(int vehicleId, StartShiftDto dto)
    {
        var response = await _http.PostAsJsonAsync($"api/vehicles/{vehicleId}/start-shift", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ShiftDto>();
    }

    public async Task<ShiftDto?> EndShiftAsync(int shiftId)
    {
        var response = await _http.PostAsync($"api/vehicles/{shiftId}/end-shift", null);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ShiftDto>();
    }

    public async Task UpdateLocationAsync(LocationUpdateDto dto)
    {
        await _http.PostAsJsonAsync("api/tracking/update-location", dto);
    }
}
