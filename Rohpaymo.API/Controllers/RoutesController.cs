using Microsoft.AspNetCore.Mvc;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoutesController : ControllerBase
{
    private readonly IRouteRepository _routeRepo;
    private readonly IVehicleTrackingService _trackingService;

    public RoutesController(IRouteRepository routeRepo, IVehicleTrackingService trackingService)
    {
        _routeRepo = routeRepo;
        _trackingService = trackingService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RouteDto>>> GetRoutes()
    {
        var routes = await _routeRepo.GetActiveRoutesAsync();
        var result = routes.Select(r => new RouteDto
        {
            Id = r.Id,
            Number = r.Number,
            Name = r.Name,
            Description = r.Description,
            IsActive = r.IsActive,
            StopCount = r.RouteStops?.Count ?? 0
        });
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RouteDetailDto>> GetRoute(int id)
    {
        var route = await _routeRepo.GetRouteWithStopsAsync(id);
        if (route == null) return NotFound();

        var activeVehicles = await _trackingService.GetActiveVehiclesOnRouteAsync(id);

        var result = new RouteDetailDto
        {
            Id = route.Id,
            Number = route.Number,
            Name = route.Name,
            Description = route.Description,
            IsActive = route.IsActive,
            StopCount = route.RouteStops.Count,
            Stops = route.RouteStops.OrderBy(rs => rs.Order).Select(rs => new StopDto
            {
                Id = rs.Stop.Id,
                Name = rs.Stop.Name,
                Address = rs.Stop.Address,
                Latitude = rs.Stop.Location.Y,
                Longitude = rs.Stop.Location.X,
                Order = rs.Order
            }).ToList(),
            ActiveVehicles = activeVehicles.ToList()
        };

        return Ok(result);
    }

    [HttpGet("{id}/stops")]
    public async Task<ActionResult<IEnumerable<StopDto>>> GetRouteStops(int id)
    {
        var route = await _routeRepo.GetRouteWithStopsAsync(id);
        if (route == null) return NotFound();

        var stops = route.RouteStops.OrderBy(rs => rs.Order).Select(rs => new StopDto
        {
            Id = rs.Stop.Id,
            Name = rs.Stop.Name,
            Address = rs.Stop.Address,
            Latitude = rs.Stop.Location.Y,
            Longitude = rs.Stop.Location.X,
            QRCode = rs.Stop.QRCode,
            Order = rs.Order
        });

        return Ok(stops);
    }
}
