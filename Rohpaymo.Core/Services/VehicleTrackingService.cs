using Microsoft.Extensions.Logging;
using NetTopologySuite.Geometries;
using Rohpaymo.Core.Entities;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Shared.Helpers;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Core.Services;

public class VehicleTrackingService : IVehicleTrackingService
{
    private readonly ITrackingRepository _trackingRepo;
    private readonly IVehicleRepository _vehicleRepo;
    private readonly IStopRepository _stopRepo;
    private readonly ICachingService _cache;
    private readonly ILogger<VehicleTrackingService> _logger;

    public VehicleTrackingService(
        ITrackingRepository trackingRepo,
        IVehicleRepository vehicleRepo,
        IStopRepository stopRepo,
        ICachingService cache,
        ILogger<VehicleTrackingService> logger)
    {
        _trackingRepo = trackingRepo;
        _vehicleRepo = vehicleRepo;
        _stopRepo = stopRepo;
        _cache = cache;
        _logger = logger;
    }

    public async Task UpdateLocationAsync(LocationUpdateDto dto)
    {
        var geometryFactory = new GeometryFactory(new PrecisionModel(), 4326);
        var point = geometryFactory.CreatePoint(new Coordinate(dto.Longitude, dto.Latitude));

        var tracking = new TrackingHistory
        {
            VehicleId = dto.VehicleId,
            Location = point,
            Speed = dto.Speed,
            Accuracy = dto.Accuracy,
            Heading = dto.Heading,
            Timestamp = dto.Timestamp
        };

        await _trackingRepo.AddTrackingAsync(tracking);

        var vehicle = await _vehicleRepo.GetByIdAsync(dto.VehicleId);
        var locationDto = new VehicleLocationDto
        {
            VehicleId = dto.VehicleId,
            VehicleNumber = vehicle?.Number ?? "",
            RouteId = vehicle?.RouteId,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            Speed = dto.Speed,
            Heading = dto.Heading,
            Timestamp = dto.Timestamp
        };

        await _cache.SetVehicleLocationAsync(dto.VehicleId, locationDto);

        _logger.LogDebug("Обновлены координаты транспорта {VehicleId}: {Lat}, {Lon}", dto.VehicleId, dto.Latitude, dto.Longitude);
    }

    public async Task<VehicleLocationDto?> GetVehicleLocationAsync(int vehicleId)
    {
        var cached = await _cache.GetVehicleLocationAsync(vehicleId);
        if (cached != null) return cached;

        var latest = await _trackingRepo.GetLatestAsync(vehicleId);
        if (latest == null) return null;

        var vehicle = await _vehicleRepo.GetVehicleWithDetailsAsync(vehicleId);
        return new VehicleLocationDto
        {
            VehicleId = vehicleId,
            VehicleNumber = vehicle?.Number ?? "",
            RouteId = vehicle?.RouteId,
            RouteNumber = vehicle?.Route?.Number,
            Latitude = latest.Location.Y,
            Longitude = latest.Location.X,
            Speed = latest.Speed,
            Heading = latest.Heading,
            Timestamp = latest.Timestamp
        };
    }

    public async Task<IEnumerable<VehicleLocationDto>> GetActiveVehiclesOnRouteAsync(int routeId)
    {
        var vehicles = await _vehicleRepo.GetActiveVehiclesOnRouteAsync(routeId);
        var result = new List<VehicleLocationDto>();

        foreach (var vehicle in vehicles)
        {
            var location = await GetVehicleLocationAsync(vehicle.Id);
            if (location != null) result.Add(location);
        }

        return result;
    }

    public async Task<IEnumerable<NearbyVehicleDto>> GetNearbyVehiclesAsync(int stopId, double radiusKm = 2.0)
    {
        var stop = await _stopRepo.GetByIdAsync(stopId);
        if (stop == null) return Enumerable.Empty<NearbyVehicleDto>();

        var stopRoutes = (await _stopRepo.GetStopWithRoutesAsync(stopId))?.RouteStops
            .Select(rs => rs.Route).ToList() ?? new();

        var result = new List<NearbyVehicleDto>();
        foreach (var route in stopRoutes)
        {
            var vehicles = await GetActiveVehiclesOnRouteAsync(route.Id);
            foreach (var v in vehicles)
            {
                var dist = GeospatialHelper.CalculateDistance(stop.Location.Y, stop.Location.X, v.Latitude, v.Longitude);
                if (dist <= radiusKm)
                {
                    result.Add(new NearbyVehicleDto
                    {
                        VehicleId = v.VehicleId,
                        VehicleNumber = v.VehicleNumber,
                        RouteNumber = route.Number,
                        RouteName = route.Name,
                        DistanceKm = Math.Round(dist, 2),
                        EstimatedMinutes = GeospatialHelper.CalculateETAMinutes(dist, v.Speed ?? 20),
                        Latitude = v.Latitude,
                        Longitude = v.Longitude
                    });
                }
            }
        }

        return result.OrderBy(v => v.EstimatedMinutes);
    }
}
