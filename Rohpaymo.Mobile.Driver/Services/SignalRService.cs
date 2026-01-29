using Microsoft.AspNetCore.SignalR.Client;
using Rohpaymo.Shared.Constants;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Mobile.Driver.Services;

public class SignalRService : IAsyncDisposable
{
    private HubConnection? _connection;
    private string _baseUrl = "https://localhost:5001";

    public event Action<VehicleLocationDto>? OnLocationUpdated;
    public event Action<string>? OnConnectionStateChanged;

    public bool IsConnected => _connection?.State == HubConnectionState.Connected;

    public void SetBaseUrl(string url) => _baseUrl = url;

    public async Task ConnectAsync(string token)
    {
        _connection = new HubConnectionBuilder()
            .WithUrl($"{_baseUrl}{AppConstants.SignalR.TrackingHubUrl}", options =>
            {
                options.AccessTokenProvider = () => Task.FromResult<string?>(token);
            })
            .WithAutomaticReconnect(new[] { TimeSpan.Zero, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10) })
            .Build();

        _connection.On<VehicleLocationDto>(AppConstants.SignalR.LocationUpdated, location =>
        {
            OnLocationUpdated?.Invoke(location);
        });

        _connection.Reconnecting += _ =>
        {
            OnConnectionStateChanged?.Invoke("Переподключение...");
            return Task.CompletedTask;
        };

        _connection.Reconnected += _ =>
        {
            OnConnectionStateChanged?.Invoke("Подключено");
            return Task.CompletedTask;
        };

        _connection.Closed += _ =>
        {
            OnConnectionStateChanged?.Invoke("Отключено");
            return Task.CompletedTask;
        };

        await _connection.StartAsync();
        OnConnectionStateChanged?.Invoke("Подключено");
    }

    public async Task SendLocationAsync(LocationUpdateDto location)
    {
        if (_connection?.State == HubConnectionState.Connected)
        {
            await _connection.InvokeAsync("UpdateLocation", location);
        }
    }

    public async Task DisconnectAsync()
    {
        if (_connection != null)
        {
            await _connection.StopAsync();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection != null)
        {
            await _connection.DisposeAsync();
        }
    }
}
