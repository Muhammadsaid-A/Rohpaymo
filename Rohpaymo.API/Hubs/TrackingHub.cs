using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Shared.Constants;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.API.Hubs;

[Authorize]
public class TrackingHub : Hub
{
    private readonly IVehicleTrackingService _trackingService;
    private readonly IETACalculationService _etaService;
    private readonly ILogger<TrackingHub> _logger;

    public TrackingHub(
        IVehicleTrackingService trackingService,
        IETACalculationService etaService,
        ILogger<TrackingHub> logger)
    {
        _trackingService = trackingService;
        _etaService = etaService;
        _logger = logger;
    }

    /// <summary>
    /// Водитель отправляет обновление координат
    /// </summary>
    public async Task UpdateLocation(LocationUpdateDto location)
    {
        await _trackingService.UpdateLocationAsync(location);

        var vehicleLocation = await _trackingService.GetVehicleLocationAsync(location.VehicleId);
        if (vehicleLocation?.RouteId != null)
        {
            await Clients.Group($"route_{vehicleLocation.RouteId}")
                .SendAsync(AppConstants.SignalR.LocationUpdated, vehicleLocation);
        }
    }

    /// <summary>
    /// Пассажир подписывается на обновления маршрута
    /// </summary>
    public async Task SubscribeToRoute(int routeId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"route_{routeId}");
        _logger.LogDebug("Клиент {ConnectionId} подписался на маршрут {RouteId}", Context.ConnectionId, routeId);

        var vehicles = await _trackingService.GetActiveVehiclesOnRouteAsync(routeId);
        await Clients.Caller.SendAsync("ActiveVehicles", vehicles);
    }

    /// <summary>
    /// Отписка от обновлений маршрута
    /// </summary>
    public async Task UnsubscribeFromRoute(int routeId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"route_{routeId}");
    }

    /// <summary>
    /// Подписка на конкретную остановку
    /// </summary>
    public async Task SubscribeToStop(int stopId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"stop_{stopId}");

        var etas = await _etaService.CalculateETAForStopAsync(stopId);
        await Clients.Caller.SendAsync("StopETAs", etas);
    }

    public async Task UnsubscribeFromStop(int stopId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"stop_{stopId}");
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogDebug("Клиент отключился: {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
