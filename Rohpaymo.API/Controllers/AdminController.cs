using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rohpaymo.Core.Entities;
using Rohpaymo.Core.Enums;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IVehicleRepository _vehicleRepo;
    private readonly IShiftManagementService _shiftService;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        IVehicleRepository vehicleRepo,
        IShiftManagementService shiftService,
        ILogger<AdminController> logger)
    {
        _vehicleRepo = vehicleRepo;
        _shiftService = shiftService;
        _logger = logger;
    }

    [HttpPost("vehicles/register")]
    public async Task<ActionResult<VehicleDto>> RegisterVehicle([FromBody] RegisterVehicleDto dto)
    {
        var vehicle = new Vehicle
        {
            Number = dto.Number,
            Model = dto.Model,
            RouteId = dto.RouteId,
            Status = VehicleStatus.Active,
            IsActive = true
        };

        var created = await _vehicleRepo.AddAsync(vehicle);
        _logger.LogInformation("Зарегистрирован транспорт: {Number}", dto.Number);

        return Ok(new VehicleDto
        {
            Id = created.Id,
            Number = created.Number,
            Model = created.Model,
            Status = created.Status.ToString(),
            IsActive = created.IsActive,
            RouteId = created.RouteId
        });
    }

    [HttpGet("vehicles/active")]
    public async Task<ActionResult<IEnumerable<ShiftDto>>> GetActiveVehicles()
    {
        var shifts = await _shiftService.GetActiveShiftsAsync();
        return Ok(shifts);
    }

    [HttpPost("vehicles/{id}/notify-driver")]
    public async Task<IActionResult> NotifyDriver(int id, [FromBody] NotifyDriverDto dto)
    {
        var vehicle = await _vehicleRepo.GetVehicleWithDetailsAsync(id);
        if (vehicle == null) return NotFound();

        // TODO: интеграция с push-уведомлениями
        _logger.LogInformation("Уведомление водителю транспорта {VehicleId}: {Message}", id, dto.Message);

        return Ok(new { message = "Уведомление отправлено" });
    }
}
