using Rohpaymo.Core.Entities;

namespace Rohpaymo.Core.Interfaces;

public interface IRouteRepository : IRepository<Route>
{
    Task<Route?> GetRouteWithStopsAsync(int routeId);
    Task<IEnumerable<Route>> GetActiveRoutesAsync();
}

public interface IStopRepository : IRepository<Stop>
{
    Task<Stop?> GetStopWithRoutesAsync(int stopId);
    Task<IEnumerable<Stop>> GetStopsByRouteAsync(int routeId);
    Task<IEnumerable<Stop>> GetNearbyStopsAsync(double latitude, double longitude, double radiusKm);
}

public interface IVehicleRepository : IRepository<Vehicle>
{
    Task<IEnumerable<Vehicle>> GetActiveVehiclesOnRouteAsync(int routeId);
    Task<Vehicle?> GetVehicleWithDetailsAsync(int vehicleId);
}

public interface IDriverRepository : IRepository<Driver>
{
    Task<Driver?> GetDriverByUserIdAsync(string userId);
}

public interface ITrackingRepository
{
    Task AddTrackingAsync(TrackingHistory tracking);
    Task<TrackingHistory?> GetLatestAsync(int vehicleId);
    Task<IEnumerable<TrackingHistory>> GetHistoryAsync(int vehicleId, DateTime from, DateTime to);
}

public interface IShiftRepository : IRepository<Shift>
{
    Task<Shift?> GetActiveShiftAsync(int vehicleId);
    Task<Shift?> GetActiveShiftByDriverAsync(int driverId);
    Task<IEnumerable<Shift>> GetActiveShiftsAsync();
}
