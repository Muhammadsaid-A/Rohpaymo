using Microsoft.Extensions.Logging;
using Moq;
using NetTopologySuite.Geometries;
using Rohpaymo.Core.Entities;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Core.Services;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Tests.Unit;

public class VehicleTrackingServiceTests
{
    private readonly Mock<ITrackingRepository> _trackingRepoMock;
    private readonly Mock<IVehicleRepository> _vehicleRepoMock;
    private readonly Mock<IStopRepository> _stopRepoMock;
    private readonly Mock<ICachingService> _cacheMock;
    private readonly Mock<ILogger<VehicleTrackingService>> _loggerMock;
    private readonly VehicleTrackingService _service;
    private readonly GeometryFactory _geometryFactory;

    public VehicleTrackingServiceTests()
    {
        _trackingRepoMock = new Mock<ITrackingRepository>();
        _vehicleRepoMock = new Mock<IVehicleRepository>();
        _stopRepoMock = new Mock<IStopRepository>();
        _cacheMock = new Mock<ICachingService>();
        _loggerMock = new Mock<ILogger<VehicleTrackingService>>();

        _service = new VehicleTrackingService(
            _trackingRepoMock.Object,
            _vehicleRepoMock.Object,
            _stopRepoMock.Object,
            _cacheMock.Object,
            _loggerMock.Object);

        _geometryFactory = new GeometryFactory(new PrecisionModel(), 4326);
    }

    [Fact]
    public async Task UpdateLocation_SavesTrackingAndUpdatesCache()
    {
        // Arrange
        var dto = new LocationUpdateDto
        {
            VehicleId = 1,
            Latitude = 38.5601,
            Longitude = 68.7738,
            Speed = 25.0,
            Accuracy = 10.0,
            Timestamp = DateTime.UtcNow
        };

        _vehicleRepoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Vehicle { Id = 1, Number = "01-01 ДШ", RouteId = 1 });

        // Act
        await _service.UpdateLocationAsync(dto);

        // Assert
        _trackingRepoMock.Verify(r => r.AddTrackingAsync(It.Is<TrackingHistory>(
            t => t.VehicleId == 1 && t.Speed == 25.0)), Times.Once);

        _cacheMock.Verify(c => c.SetVehicleLocationAsync(1, It.Is<VehicleLocationDto>(
            v => v.VehicleId == 1 && v.Latitude == 38.5601)), Times.Once);
    }

    [Fact]
    public async Task GetVehicleLocation_ReturnsCachedFirst()
    {
        // Arrange
        var cached = new VehicleLocationDto
        {
            VehicleId = 1,
            Latitude = 38.56,
            Longitude = 68.77,
            Timestamp = DateTime.UtcNow
        };

        _cacheMock.Setup(c => c.GetVehicleLocationAsync(1)).ReturnsAsync(cached);

        // Act
        var result = await _service.GetVehicleLocationAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.VehicleId);
        Assert.Equal(38.56, result.Latitude);
        _trackingRepoMock.Verify(r => r.GetLatestAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetVehicleLocation_FallsBackToDatabase()
    {
        // Arrange
        _cacheMock.Setup(c => c.GetVehicleLocationAsync(1)).ReturnsAsync((VehicleLocationDto?)null);

        var tracking = new TrackingHistory
        {
            VehicleId = 1,
            Location = _geometryFactory.CreatePoint(new Coordinate(68.77, 38.56)),
            Speed = 20.0,
            Timestamp = DateTime.UtcNow
        };
        _trackingRepoMock.Setup(r => r.GetLatestAsync(1)).ReturnsAsync(tracking);

        _vehicleRepoMock.Setup(r => r.GetVehicleWithDetailsAsync(1))
            .ReturnsAsync(new Vehicle
            {
                Id = 1,
                Number = "01-01 ДШ",
                RouteId = 1,
                Route = new Route { Number = "1" }
            });

        // Act
        var result = await _service.GetVehicleLocationAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("01-01 ДШ", result.VehicleNumber);
        Assert.Equal("1", result.RouteNumber);
    }

    [Fact]
    public async Task GetVehicleLocation_NoData_ReturnsNull()
    {
        // Arrange
        _cacheMock.Setup(c => c.GetVehicleLocationAsync(99)).ReturnsAsync((VehicleLocationDto?)null);
        _trackingRepoMock.Setup(r => r.GetLatestAsync(99)).ReturnsAsync((TrackingHistory?)null);

        // Act
        var result = await _service.GetVehicleLocationAsync(99);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetActiveVehiclesOnRoute_ReturnsLocationsForAllActive()
    {
        // Arrange
        var vehicles = new List<Vehicle>
        {
            new() { Id = 1, Number = "01-01 ДШ" },
            new() { Id = 2, Number = "01-02 ДШ" }
        };

        _vehicleRepoMock.Setup(r => r.GetActiveVehiclesOnRouteAsync(1)).ReturnsAsync(vehicles);

        _cacheMock.Setup(c => c.GetVehicleLocationAsync(1)).ReturnsAsync(new VehicleLocationDto
        {
            VehicleId = 1, Latitude = 38.56, Longitude = 68.77
        });
        _cacheMock.Setup(c => c.GetVehicleLocationAsync(2)).ReturnsAsync(new VehicleLocationDto
        {
            VehicleId = 2, Latitude = 38.55, Longitude = 68.78
        });

        // Act
        var result = (await _service.GetActiveVehiclesOnRouteAsync(1)).ToList();

        // Assert
        Assert.Equal(2, result.Count);
    }
}
