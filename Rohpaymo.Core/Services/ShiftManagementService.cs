using Microsoft.Extensions.Logging;
using Rohpaymo.Core.Entities;
using Rohpaymo.Core.Enums;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Core.Services;

public class ShiftManagementService : IShiftManagementService
{
    private readonly IShiftRepository _shiftRepo;
    private readonly IVehicleRepository _vehicleRepo;
    private readonly ICachingService _cache;
    private readonly ILogger<ShiftManagementService> _logger;

    public ShiftManagementService(
        IShiftRepository shiftRepo,
        IVehicleRepository vehicleRepo,
        ICachingService cache,
        ILogger<ShiftManagementService> logger)
    {
        _shiftRepo = shiftRepo;
        _vehicleRepo = vehicleRepo;
        _cache = cache;
        _logger = logger;
    }

    public async Task<ShiftDto> StartShiftAsync(int vehicleId, int driverId, int routeId)
    {
        var existingShift = await _shiftRepo.GetActiveShiftAsync(vehicleId);
        if (existingShift != null)
            throw new InvalidOperationException("У данного транспорта уже есть активная смена");

        var driverShift = await _shiftRepo.GetActiveShiftByDriverAsync(driverId);
        if (driverShift != null)
            throw new InvalidOperationException("У данного водителя уже есть активная смена");

        var vehicle = await _vehicleRepo.GetByIdAsync(vehicleId)
            ?? throw new InvalidOperationException("Транспорт не найден");

        vehicle.Status = VehicleStatus.OnRoute;
        vehicle.RouteId = routeId;
        vehicle.DriverId = driverId.ToString();
        await _vehicleRepo.UpdateAsync(vehicle);

        var shift = new Shift
        {
            VehicleId = vehicleId,
            DriverId = driverId,
            RouteId = routeId,
            Status = ShiftStatus.Active,
            StartTime = DateTime.UtcNow
        };

        await _shiftRepo.AddAsync(shift);
        await _cache.AddActiveVehicleToRouteAsync(routeId, vehicleId);

        _logger.LogInformation("Смена начата: транспорт {VehicleId}, водитель {DriverId}, маршрут {RouteId}", vehicleId, driverId, routeId);

        return new ShiftDto
        {
            Id = shift.Id,
            VehicleId = vehicleId,
            VehicleNumber = vehicle.Number,
            RouteNumber = routeId.ToString(),
            StartTime = shift.StartTime,
            Status = shift.Status.ToString()
        };
    }

    public async Task<ShiftDto> EndShiftAsync(int shiftId)
    {
        var shift = await _shiftRepo.GetByIdAsync(shiftId)
            ?? throw new InvalidOperationException("Смена не найдена");

        shift.Status = ShiftStatus.Completed;
        shift.EndTime = DateTime.UtcNow;
        await _shiftRepo.UpdateAsync(shift);

        var vehicle = await _vehicleRepo.GetByIdAsync(shift.VehicleId);
        if (vehicle != null)
        {
            vehicle.Status = VehicleStatus.Active;
            await _vehicleRepo.UpdateAsync(vehicle);
        }

        await _cache.RemoveActiveVehicleFromRouteAsync(shift.RouteId, shift.VehicleId);

        _logger.LogInformation("Смена завершена: {ShiftId}", shiftId);

        return new ShiftDto
        {
            Id = shift.Id,
            VehicleId = shift.VehicleId,
            StartTime = shift.StartTime,
            EndTime = shift.EndTime,
            Status = shift.Status.ToString()
        };
    }

    public async Task<IEnumerable<ShiftDto>> GetActiveShiftsAsync()
    {
        var shifts = await _shiftRepo.GetActiveShiftsAsync();
        return shifts.Select(s => new ShiftDto
        {
            Id = s.Id,
            VehicleId = s.VehicleId,
            VehicleNumber = s.Vehicle.Number,
            DriverName = $"{s.Driver.FirstName} {s.Driver.LastName}",
            RouteNumber = s.Route.Number,
            StartTime = s.StartTime,
            Status = s.Status.ToString()
        });
    }
}
