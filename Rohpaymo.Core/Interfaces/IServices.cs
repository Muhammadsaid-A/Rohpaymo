using Rohpaymo.Shared.Models;

namespace Rohpaymo.Core.Interfaces;

public interface IVehicleTrackingService
{
    Task UpdateLocationAsync(LocationUpdateDto location);
    Task<VehicleLocationDto?> GetVehicleLocationAsync(int vehicleId);
    Task<IEnumerable<VehicleLocationDto>> GetActiveVehiclesOnRouteAsync(int routeId);
    Task<IEnumerable<NearbyVehicleDto>> GetNearbyVehiclesAsync(int stopId, double radiusKm = 2.0);
}

public interface IETACalculationService
{
    Task<ETADto> CalculateETAAsync(int vehicleId, int stopId);
    Task<IEnumerable<ETADto>> CalculateETAForStopAsync(int stopId);
}

public interface IShiftManagementService
{
    Task<ShiftDto> StartShiftAsync(int vehicleId, int driverId, int routeId);
    Task<ShiftDto> EndShiftAsync(int shiftId);
    Task<IEnumerable<ShiftDto>> GetActiveShiftsAsync();
}

public interface ICachingService
{
    Task SetVehicleLocationAsync(int vehicleId, VehicleLocationDto location);
    Task<VehicleLocationDto?> GetVehicleLocationAsync(int vehicleId);
    Task<List<int>> GetActiveVehicleIdsOnRouteAsync(int routeId);
    Task AddActiveVehicleToRouteAsync(int routeId, int vehicleId);
    Task RemoveActiveVehicleFromRouteAsync(int routeId, int vehicleId);
}

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
}
