using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly IVehicleRepository _vehicleRepo;
    private readonly IShiftManagementService _shiftService;
    private readonly IDriverRepository _driverRepo;

    public VehiclesController(
        IVehicleRepository vehicleRepo,
        IShiftManagementService shiftService,
        IDriverRepository driverRepo)
    {
        _vehicleRepo = vehicleRepo;
        _shiftService = shiftService;
        _driverRepo = driverRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VehicleDto>>> GetVehicles()
    {
        var vehicles = await _vehicleRepo.GetAllAsync();
        var result = vehicles.Select(v => new VehicleDto
        {
            Id = v.Id,
            Number = v.Number,
            Model = v.Model,
            Status = v.Status.ToString(),
            IsActive = v.IsActive,
            RouteId = v.RouteId
        });
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VehicleDto>> GetVehicle(int id)
    {
        var vehicle = await _vehicleRepo.GetVehicleWithDetailsAsync(id);
        if (vehicle == null) return NotFound();

        return Ok(new VehicleDto
        {
            Id = vehicle.Id,
            Number = vehicle.Number,
            Model = vehicle.Model,
            Status = vehicle.Status.ToString(),
            IsActive = vehicle.IsActive,
            RouteId = vehicle.RouteId,
            RouteNumber = vehicle.Route?.Number,
            DriverName = vehicle.Driver != null ? $"{vehicle.Driver.FirstName} {vehicle.Driver.LastName}" : null
        });
    }

    [Authorize(Roles = "Driver")]
    [HttpPost("{id}/start-shift")]
    public async Task<ActionResult<ShiftDto>> StartShift(int id, [FromBody] StartShiftDto dto)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var driver = await _driverRepo.GetDriverByUserIdAsync(userId);
        if (driver == null) return BadRequest(new { message = "Водитель не найден" });

        try
        {
            var shift = await _shiftService.StartShiftAsync(id, driver.Id, dto.RouteId);
            return Ok(shift);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Driver")]
    [HttpPost("{id}/end-shift")]
    public async Task<ActionResult<ShiftDto>> EndShift(int id)
    {
        try
        {
            var shift = await _shiftService.EndShiftAsync(id);
            return Ok(shift);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
