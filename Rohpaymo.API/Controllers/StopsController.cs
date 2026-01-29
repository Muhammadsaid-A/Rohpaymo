using Microsoft.AspNetCore.Mvc;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StopsController : ControllerBase
{
    private readonly IStopRepository _stopRepo;
    private readonly IVehicleTrackingService _trackingService;
    private readonly IETACalculationService _etaService;

    public StopsController(
        IStopRepository stopRepo,
        IVehicleTrackingService trackingService,
        IETACalculationService etaService)
    {
        _stopRepo = stopRepo;
        _trackingService = trackingService;
        _etaService = etaService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StopDto>>> GetStops()
    {
        var stops = await _stopRepo.GetAllAsync();
        var result = stops.Select(s => new StopDto
        {
            Id = s.Id,
            Name = s.Name,
            Address = s.Address,
            Latitude = s.Location.Y,
            Longitude = s.Location.X,
            QRCode = s.QRCode
        });
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StopDetailDto>> GetStop(int id)
    {
        var stop = await _stopRepo.GetStopWithRoutesAsync(id);
        if (stop == null) return NotFound();

        var nearbyVehicles = await _trackingService.GetNearbyVehiclesAsync(id);

        var result = new StopDetailDto
        {
            Id = stop.Id,
            Name = stop.Name,
            Address = stop.Address,
            Latitude = stop.Location.Y,
            Longitude = stop.Location.X,
            QRCode = stop.QRCode,
            Routes = stop.RouteStops.Select(rs => new RouteDto
            {
                Id = rs.Route.Id,
                Number = rs.Route.Number,
                Name = rs.Route.Name,
                IsActive = rs.Route.IsActive
            }).ToList(),
            NearbyVehicles = nearbyVehicles.ToList()
        };

        return Ok(result);
    }

    [HttpGet("{id}/nearby-vehicles")]
    public async Task<ActionResult<IEnumerable<NearbyVehicleDto>>> GetNearbyVehicles(int id, [FromQuery] double radius = 2.0)
    {
        var vehicles = await _trackingService.GetNearbyVehiclesAsync(id, radius);
        return Ok(vehicles);
    }

    [HttpGet("{id}/eta")]
    public async Task<ActionResult<IEnumerable<ETADto>>> GetETAForStop(int id)
    {
        var etas = await _etaService.CalculateETAForStopAsync(id);
        return Ok(etas);
    }
}
