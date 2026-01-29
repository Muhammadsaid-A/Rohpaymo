using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrackingController : ControllerBase
{
    private readonly IVehicleTrackingService _trackingService;
    private readonly ITrackingRepository _trackingRepo;

    public TrackingController(IVehicleTrackingService trackingService, ITrackingRepository trackingRepo)
    {
        _trackingService = trackingService;
        _trackingRepo = trackingRepo;
    }

    [Authorize(Roles = "Driver")]
    [HttpPost("update-location")]
    public async Task<IActionResult> UpdateLocation([FromBody] LocationUpdateDto dto)
    {
        await _trackingService.UpdateLocationAsync(dto);
        return Ok(new { message = "Координаты обновлены" });
    }

    [HttpGet("vehicle/{vehicleId}")]
    public async Task<ActionResult<VehicleLocationDto>> GetVehicleLocation(int vehicleId)
    {
        var location = await _trackingService.GetVehicleLocationAsync(vehicleId);
        if (location == null) return NotFound();
        return Ok(location);
    }

    [HttpGet("vehicle/{vehicleId}/history")]
    public async Task<IActionResult> GetHistory(int vehicleId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var fromDate = from ?? DateTime.UtcNow.AddHours(-1);
        var toDate = to ?? DateTime.UtcNow;

        var history = await _trackingRepo.GetHistoryAsync(vehicleId, fromDate, toDate);
        var result = history.Select(h => new
        {
            h.Id,
            h.VehicleId,
            Latitude = h.Location.Y,
            Longitude = h.Location.X,
            h.Speed,
            h.Heading,
            h.Timestamp
        });

        return Ok(result);
    }

    [HttpGet("route/{routeId}/vehicles")]
    public async Task<ActionResult<IEnumerable<VehicleLocationDto>>> GetActiveVehiclesOnRoute(int routeId)
    {
        var vehicles = await _trackingService.GetActiveVehiclesOnRouteAsync(routeId);
        return Ok(vehicles);
    }
}
