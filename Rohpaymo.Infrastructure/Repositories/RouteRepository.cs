using Microsoft.EntityFrameworkCore;
using Rohpaymo.Core.Entities;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Infrastructure.Data;

namespace Rohpaymo.Infrastructure.Repositories;

public class RouteRepository : Repository<Route>, IRouteRepository
{
    public RouteRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Route?> GetRouteWithStopsAsync(int routeId)
    {
        return await _context.Routes
            .Include(r => r.RouteStops.OrderBy(rs => rs.Order))
                .ThenInclude(rs => rs.Stop)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == routeId);
    }

    public async Task<IEnumerable<Route>> GetActiveRoutesAsync()
    {
        return await _context.Routes
            .Where(r => r.IsActive)
            .AsNoTracking()
            .ToListAsync();
    }
}

public class StopRepository : Repository<Stop>, IStopRepository
{
    public StopRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Stop?> GetStopWithRoutesAsync(int stopId)
    {
        return await _context.Stops
            .Include(s => s.RouteStops)
                .ThenInclude(rs => rs.Route)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == stopId);
    }

    public async Task<IEnumerable<Stop>> GetStopsByRouteAsync(int routeId)
    {
        return await _context.RouteStops
            .Where(rs => rs.RouteId == routeId)
            .OrderBy(rs => rs.Order)
            .Select(rs => rs.Stop)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Stop>> GetNearbyStopsAsync(double latitude, double longitude, double radiusKm)
    {
        var geometryFactory = NetTopologySuite.NtsGeometryServices.Instance.CreateGeometryFactory(4326);
        var userLocation = geometryFactory.CreatePoint(new NetTopologySuite.Geometries.Coordinate(longitude, latitude));

        return await _context.Stops
            .Where(s => s.IsActive && s.Location.IsWithinDistance(userLocation, radiusKm * 1000))
            .AsNoTracking()
            .ToListAsync();
    }
}

public class VehicleRepository : Repository<Vehicle>, IVehicleRepository
{
    public VehicleRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Vehicle>> GetActiveVehiclesOnRouteAsync(int routeId)
    {
        return await _context.Vehicles
            .Where(v => v.RouteId == routeId && v.Status == Core.Enums.VehicleStatus.OnRoute)
            .Include(v => v.Driver)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Vehicle?> GetVehicleWithDetailsAsync(int vehicleId)
    {
        return await _context.Vehicles
            .Include(v => v.Route)
            .Include(v => v.Driver)
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == vehicleId);
    }
}

public class DriverRepository : Repository<Driver>, IDriverRepository
{
    public DriverRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Driver?> GetDriverByUserIdAsync(string userId)
    {
        return await _context.Drivers
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.UserId == userId);
    }
}

public class TrackingRepository : ITrackingRepository
{
    private readonly ApplicationDbContext _context;

    public TrackingRepository(ApplicationDbContext context) => _context = context;

    public async Task AddTrackingAsync(TrackingHistory tracking)
    {
        await _context.TrackingHistories.AddAsync(tracking);
        await _context.SaveChangesAsync();
    }

    public async Task<TrackingHistory?> GetLatestAsync(int vehicleId)
    {
        return await _context.TrackingHistories
            .Where(t => t.VehicleId == vehicleId)
            .OrderByDescending(t => t.Timestamp)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<TrackingHistory>> GetHistoryAsync(int vehicleId, DateTime from, DateTime to)
    {
        return await _context.TrackingHistories
            .Where(t => t.VehicleId == vehicleId && t.Timestamp >= from && t.Timestamp <= to)
            .OrderBy(t => t.Timestamp)
            .AsNoTracking()
            .ToListAsync();
    }
}

public class ShiftRepository : Repository<Shift>, IShiftRepository
{
    public ShiftRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Shift?> GetActiveShiftAsync(int vehicleId)
    {
        return await _context.Shifts
            .Include(s => s.Driver)
            .Include(s => s.Vehicle)
            .Include(s => s.Route)
            .FirstOrDefaultAsync(s => s.VehicleId == vehicleId && s.Status == Core.Enums.ShiftStatus.Active);
    }

    public async Task<Shift?> GetActiveShiftByDriverAsync(int driverId)
    {
        return await _context.Shifts
            .Include(s => s.Vehicle)
            .Include(s => s.Route)
            .FirstOrDefaultAsync(s => s.DriverId == driverId && s.Status == Core.Enums.ShiftStatus.Active);
    }

    public async Task<IEnumerable<Shift>> GetActiveShiftsAsync()
    {
        return await _context.Shifts
            .Where(s => s.Status == Core.Enums.ShiftStatus.Active)
            .Include(s => s.Driver)
            .Include(s => s.Vehicle)
            .Include(s => s.Route)
            .AsNoTracking()
            .ToListAsync();
    }
}
