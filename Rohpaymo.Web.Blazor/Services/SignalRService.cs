using Microsoft.AspNetCore.SignalR.Client;
using Rohpaymo.Shared.Constants;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Web.Blazor.Services;

public class BlazorSignalRService : IAsyncDisposable
{
    private HubConnection? _connection;
    private readonly string _hubUrl;

    public event Action<VehicleLocationDto>? OnLocationUpdated;
    public event Action<IEnumerable<VehicleLocationDto>>? OnActiveVehicles;
    public event Action<IEnumerable<ETADto>>? OnStopETAs;
    public event Action<string>? OnStatusChanged;

    public bool IsConnected => _connection?.State == HubConnectionState.Connected;

    public BlazorSignalRService(IConfiguration config)
    {
        var baseUrl = config["ApiBaseUrl"] ?? "https://localhost:5001";
        _hubUrl = $"{baseUrl}{AppConstants.SignalR.TrackingHubUrl}";
    }

    public async Task ConnectAsync(string? token = null)
    {
        var builder = new HubConnectionBuilder()
            .WithUrl(_hubUrl, options =>
            {
                if (!string.IsNullOrEmpty(token))
                    options.AccessTokenProvider = () => Task.FromResult<string?>(token);
            })
            .WithAutomaticReconnect();

        _connection = builder.Build();

        _connection.On<VehicleLocationDto>(AppConstants.SignalR.LocationUpdated, loc =>
        {
            OnLocationUpdated?.Invoke(loc);
        });

        _connection.On<IEnumerable<VehicleLocationDto>>("ActiveVehicles", vehicles =>
        {
            OnActiveVehicles?.Invoke(vehicles);
        });

        _connection.On<IEnumerable<ETADto>>("StopETAs", etas =>
        {
            OnStopETAs?.Invoke(etas);
        });

        _connection.Reconnecting += _ => { OnStatusChanged?.Invoke("Переподключение..."); return Task.CompletedTask; };
        _connection.Reconnected += _ => { OnStatusChanged?.Invoke("Подключено"); return Task.CompletedTask; };
        _connection.Closed += _ => { OnStatusChanged?.Invoke("Отключено"); return Task.CompletedTask; };

        await _connection.StartAsync();
        OnStatusChanged?.Invoke("Подключено");
    }

    public async Task SubscribeToRouteAsync(int routeId)
    {
        if (_connection != null)
            await _connection.InvokeAsync("SubscribeToRoute", routeId);
    }

    public async Task UnsubscribeFromRouteAsync(int routeId)
    {
        if (_connection != null)
            await _connection.InvokeAsync("UnsubscribeFromRoute", routeId);
    }

    public async Task SubscribeToStopAsync(int stopId)
    {
        if (_connection != null)
            await _connection.InvokeAsync("SubscribeToStop", stopId);
    }

    public async Task UnsubscribeFromStopAsync(int stopId)
    {
        if (_connection != null)
            await _connection.InvokeAsync("UnsubscribeFromStop", stopId);
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection != null)
            await _connection.DisposeAsync();
    }
}
