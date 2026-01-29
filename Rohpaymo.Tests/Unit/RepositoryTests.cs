using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Rohpaymo.Core.Entities;
using Rohpaymo.Core.Enums;
using Rohpaymo.Infrastructure.Data;
using Rohpaymo.Infrastructure.Repositories;

namespace Rohpaymo.Tests.Unit;

public class RepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly GeometryFactory _gf;

    public RepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _gf = new GeometryFactory(new PrecisionModel(), 4326);

        SeedTestData();
    }

    private void SeedTestData()
    {
        var route = new Route { Id = 1, Number = "1", Name = "Тест маршрут", IsActive = true };
        var route2 = new Route { Id = 2, Number = "2", Name = "Неактивный", IsActive = false };
        _context.Routes.AddRange(route, route2);

        var stop1 = new Stop { Id = 1, Name = "Остановка 1", Location = _gf.CreatePoint(new Coordinate(68.77, 38.56)) };
        var stop2 = new Stop { Id = 2, Name = "Остановка 2", Location = _gf.CreatePoint(new Coordinate(68.78, 38.55)) };
        _context.Stops.AddRange(stop1, stop2);

        _context.RouteStops.AddRange(
            new RouteStop { RouteId = 1, StopId = 1, Order = 1 },
            new RouteStop { RouteId = 1, StopId = 2, Order = 2 });

        _context.Vehicles.AddRange(
            new Vehicle { Id = 1, Number = "01-01", Status = VehicleStatus.OnRoute, RouteId = 1 },
            new Vehicle { Id = 2, Number = "01-02", Status = VehicleStatus.Active, RouteId = 1 },
            new Vehicle { Id = 3, Number = "02-01", Status = VehicleStatus.Inactive, RouteId = 2 });

        _context.Shifts.Add(new Shift
        {
            Id = 1, VehicleId = 1, DriverId = 1, RouteId = 1,
            Status = ShiftStatus.Active, StartTime = DateTime.UtcNow
        });

        _context.SaveChanges();
    }

    [Fact]
    public async Task RouteRepository_GetActiveRoutes_ReturnsOnlyActive()
    {
        var repo = new RouteRepository(_context);

        var routes = (await repo.GetActiveRoutesAsync()).ToList();

        Assert.Single(routes);
        Assert.Equal("1", routes[0].Number);
    }

    [Fact]
    public async Task RouteRepository_GetRouteWithStops_IncludesStops()
    {
        var repo = new RouteRepository(_context);

        var route = await repo.GetRouteWithStopsAsync(1);

        Assert.NotNull(route);
        Assert.Equal(2, route.RouteStops.Count);
        Assert.Equal("Остановка 1", route.RouteStops.First(rs => rs.Order == 1).Stop.Name);
    }

    [Fact]
    public async Task VehicleRepository_GetActiveOnRoute_ReturnsOnlyOnRoute()
    {
        var repo = new VehicleRepository(_context);

        var vehicles = (await repo.GetActiveVehiclesOnRouteAsync(1)).ToList();

        Assert.Single(vehicles);
        Assert.Equal("01-01", vehicles[0].Number);
    }

    [Fact]
    public async Task VehicleRepository_GetWithDetails_IncludesRoute()
    {
        var repo = new VehicleRepository(_context);

        var vehicle = await repo.GetVehicleWithDetailsAsync(1);

        Assert.NotNull(vehicle);
        Assert.NotNull(vehicle.Route);
        Assert.Equal("1", vehicle.Route.Number);
    }

    [Fact]
    public async Task ShiftRepository_GetActiveShift_ReturnsCorrect()
    {
        var repo = new ShiftRepository(_context);

        var shift = await repo.GetActiveShiftAsync(1);

        Assert.NotNull(shift);
        Assert.Equal(ShiftStatus.Active, shift.Status);
    }

    [Fact]
    public async Task ShiftRepository_GetActiveShift_NoActiveReturnsNull()
    {
        var repo = new ShiftRepository(_context);

        var shift = await repo.GetActiveShiftAsync(2);

        Assert.Null(shift);
    }

    [Fact]
    public async Task TrackingRepository_AddAndGetLatest()
    {
        var repo = new TrackingRepository(_context);

        var tracking = new TrackingHistory
        {
            VehicleId = 1,
            Location = _gf.CreatePoint(new Coordinate(68.77, 38.56)),
            Speed = 30,
            Timestamp = DateTime.UtcNow
        };

        await repo.AddTrackingAsync(tracking);
        var latest = await repo.GetLatestAsync(1);

        Assert.NotNull(latest);
        Assert.Equal(30, latest.Speed);
    }

    [Fact]
    public async Task TrackingRepository_GetHistory_ReturnsInRange()
    {
        var repo = new TrackingRepository(_context);
        var now = DateTime.UtcNow;

        for (int i = 0; i < 5; i++)
        {
            await repo.AddTrackingAsync(new TrackingHistory
            {
                VehicleId = 1,
                Location = _gf.CreatePoint(new Coordinate(68.77 + i * 0.001, 38.56)),
                Speed = 20 + i,
                Timestamp = now.AddMinutes(-10 + i)
            });
        }

        var history = (await repo.GetHistoryAsync(1, now.AddMinutes(-15), now)).ToList();

        Assert.Equal(5, history.Count);
        Assert.True(history[0].Timestamp <= history[1].Timestamp); // ordered by time
    }

    [Fact]
    public async Task Repository_GenericCRUD()
    {
        var repo = new Repository<Route>(_context);

        // Create
        var newRoute = new Route { Number = "99", Name = "Новый маршрут" };
        var created = await repo.AddAsync(newRoute);
        Assert.True(created.Id > 0);

        // Read
        var found = await repo.GetByIdAsync(created.Id);
        Assert.NotNull(found);
        Assert.Equal("Новый маршрут", found.Name);

        // Update
        found.Name = "Обновлённый маршрут";
        await repo.UpdateAsync(found);
        var updated = await repo.GetByIdAsync(found.Id);
        Assert.Equal("Обновлённый маршрут", updated!.Name);

        // Exists
        Assert.True(await repo.ExistsAsync(found.Id));

        // Delete
        await repo.DeleteAsync(found);
        var deleted = await repo.GetByIdAsync(found.Id);
        Assert.Null(deleted);
    }

    public void Dispose() => _context.Dispose();
}
