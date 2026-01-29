using Rohpaymo.Core.Interfaces;
using Rohpaymo.Shared.Helpers;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Core.Services;

public class ETACalculationService : IETACalculationService
{
    private readonly IVehicleTrackingService _trackingService;
    private readonly IStopRepository _stopRepo;
    private readonly IVehicleRepository _vehicleRepo;

    public ETACalculationService(
        IVehicleTrackingService trackingService,
        IStopRepository stopRepo,
        IVehicleRepository vehicleRepo)
    {
        _trackingService = trackingService;
        _stopRepo = stopRepo;
        _vehicleRepo = vehicleRepo;
    }

    public async Task<ETADto> CalculateETAAsync(int vehicleId, int stopId)
    {
        var vehicleLocation = await _trackingService.GetVehicleLocationAsync(vehicleId);
        var stop = await _stopRepo.GetByIdAsync(stopId);

        if (vehicleLocation == null || stop == null)
        {
            return new ETADto { VehicleId = vehicleId, StopId = stopId, EstimatedMinutes = -1 };
        }

        var distance = GeospatialHelper.CalculateDistance(
            vehicleLocation.Latitude, vehicleLocation.Longitude,
            stop.Location.Y, stop.Location.X);

        var avgSpeed = vehicleLocation.Speed > 0 ? vehicleLocation.Speed.Value : 20.0;
        var eta = GeospatialHelper.CalculateETAMinutes(distance, avgSpeed);

        return new ETADto
        {
            VehicleId = vehicleId,
            StopId = stopId,
            EstimatedMinutes = eta,
            DistanceKm = Math.Round(distance, 2)
        };
    }

    public async Task<IEnumerable<ETADto>> CalculateETAForStopAsync(int stopId)
    {
        var stop = await _stopRepo.GetStopWithRoutesAsync(stopId);
        if (stop == null) return Enumerable.Empty<ETADto>();

        var result = new List<ETADto>();
        foreach (var rs in stop.RouteStops)
        {
            var vehicles = await _vehicleRepo.GetActiveVehiclesOnRouteAsync(rs.RouteId);
            foreach (var vehicle in vehicles)
            {
                var eta = await CalculateETAAsync(vehicle.Id, stopId);
                if (eta.EstimatedMinutes >= 0)
                    result.Add(eta);
            }
        }

        return result.OrderBy(e => e.EstimatedMinutes);
    }
}
