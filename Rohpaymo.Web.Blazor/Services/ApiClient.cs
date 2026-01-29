using System.Net.Http.Json;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Web.Blazor.Services;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<IEnumerable<RouteDto>?> GetRoutesAsync()
        => await _http.GetFromJsonAsync<IEnumerable<RouteDto>>("api/routes");

    public async Task<RouteDetailDto?> GetRouteAsync(int routeId)
        => await _http.GetFromJsonAsync<RouteDetailDto>($"api/routes/{routeId}");

    public async Task<IEnumerable<StopDto>?> GetRouteStopsAsync(int routeId)
        => await _http.GetFromJsonAsync<IEnumerable<StopDto>>($"api/routes/{routeId}/stops");

    public async Task<StopDetailDto?> GetStopAsync(int stopId)
        => await _http.GetFromJsonAsync<StopDetailDto>($"api/stops/{stopId}");

    public async Task<IEnumerable<NearbyVehicleDto>?> GetNearbyVehiclesAsync(int stopId, double radius = 2.0)
        => await _http.GetFromJsonAsync<IEnumerable<NearbyVehicleDto>>($"api/stops/{stopId}/nearby-vehicles?radius={radius}");

    public async Task<IEnumerable<ETADto>?> GetETAForStopAsync(int stopId)
        => await _http.GetFromJsonAsync<IEnumerable<ETADto>>($"api/stops/{stopId}/eta");

    public async Task<IEnumerable<VehicleLocationDto>?> GetActiveVehiclesOnRouteAsync(int routeId)
        => await _http.GetFromJsonAsync<IEnumerable<VehicleLocationDto>>($"api/tracking/route/{routeId}/vehicles");
}
