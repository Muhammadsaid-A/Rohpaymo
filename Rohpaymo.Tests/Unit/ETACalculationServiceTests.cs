using Moq;
using NetTopologySuite.Geometries;
using Rohpaymo.Core.Entities;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Core.Services;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Tests.Unit;

public class ETACalculationServiceTests
{
    private readonly Mock<IVehicleTrackingService> _trackingServiceMock;
    private readonly Mock<IStopRepository> _stopRepoMock;
    private readonly Mock<IVehicleRepository> _vehicleRepoMock;
    private readonly ETACalculationService _service;
    private readonly GeometryFactory _geometryFactory;

    public ETACalculationServiceTests()
    {
        _trackingServiceMock = new Mock<IVehicleTrackingService>();
        _stopRepoMock = new Mock<IStopRepository>();
        _vehicleRepoMock = new Mock<IVehicleRepository>();
        _service = new ETACalculationService(
            _trackingServiceMock.Object,
            _stopRepoMock.Object,
            _vehicleRepoMock.Object);
        _geometryFactory = new GeometryFactory(new PrecisionModel(), 4326);
    }

    [Fact]
    public async Task CalculateETA_WithValidData_ReturnsPositiveETA()
    {
        // Arrange
        var vehicleLocation = new VehicleLocationDto
        {
            VehicleId = 1,
            Latitude = 38.5601,
            Longitude = 68.7738,
            Speed = 30.0
        };
        var stop = new Stop
        {
            Id = 5,
            Name = "ЦУМ",
            Location = _geometryFactory.CreatePoint(new Coordinate(68.7810, 38.5520))
        };

        _trackingServiceMock.Setup(s => s.GetVehicleLocationAsync(1))
            .ReturnsAsync(vehicleLocation);
        _stopRepoMock.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(stop);

        // Act
        var eta = await _service.CalculateETAAsync(1, 5);

        // Assert
        Assert.Equal(1, eta.VehicleId);
        Assert.Equal(5, eta.StopId);
        Assert.True(eta.EstimatedMinutes > 0);
        Assert.True(eta.DistanceKm > 0);
    }

    [Fact]
    public async Task CalculateETA_WithNoVehicleLocation_ReturnsNegativeETA()
    {
        // Arrange
        _trackingServiceMock.Setup(s => s.GetVehicleLocationAsync(1))
            .ReturnsAsync((VehicleLocationDto?)null);
        _stopRepoMock.Setup(r => r.GetByIdAsync(5))
            .ReturnsAsync(new Stop
            {
                Id = 5,
                Location = _geometryFactory.CreatePoint(new Coordinate(68.78, 38.55))
            });

        // Act
        var eta = await _service.CalculateETAAsync(1, 5);

        // Assert
        Assert.Equal(-1, eta.EstimatedMinutes);
    }

    [Fact]
    public async Task CalculateETA_WithNoStop_ReturnsNegativeETA()
    {
        // Arrange
        _trackingServiceMock.Setup(s => s.GetVehicleLocationAsync(1))
            .ReturnsAsync(new VehicleLocationDto { VehicleId = 1, Latitude = 38.56, Longitude = 68.77 });
        _stopRepoMock.Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Stop?)null);

        // Act
        var eta = await _service.CalculateETAAsync(1, 99);

        // Assert
        Assert.Equal(-1, eta.EstimatedMinutes);
    }

    [Fact]
    public async Task CalculateETA_ReasonableTimeRange()
    {
        // Arrange - транспорт в 1 км от остановки при 30 км/ч
        var vehicleLocation = new VehicleLocationDto
        {
            VehicleId = 1,
            Latitude = 38.5601,
            Longitude = 68.7738,
            Speed = 30.0
        };
        var stop = new Stop
        {
            Id = 5,
            Location = _geometryFactory.CreatePoint(new Coordinate(68.7810, 38.5520))
        };

        _trackingServiceMock.Setup(s => s.GetVehicleLocationAsync(1)).ReturnsAsync(vehicleLocation);
        _stopRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(stop);

        // Act
        var eta = await _service.CalculateETAAsync(1, 5);

        // Assert - ETA должно быть от 1 до 60 минут на городских расстояниях
        Assert.InRange(eta.EstimatedMinutes, 1, 60);
    }

    [Fact]
    public async Task CalculateETAForStop_WithMultipleRoutes_ReturnsOrderedList()
    {
        // Arrange
        var stop = new Stop
        {
            Id = 1,
            Location = _geometryFactory.CreatePoint(new Coordinate(68.78, 38.55)),
            RouteStops = new List<RouteStop>
            {
                new() { RouteId = 1 },
                new() { RouteId = 2 }
            }
        };

        _stopRepoMock.Setup(r => r.GetStopWithRoutesAsync(1)).ReturnsAsync(stop);
        _vehicleRepoMock.Setup(r => r.GetActiveVehiclesOnRouteAsync(It.IsAny<int>()))
            .ReturnsAsync(new List<Vehicle>());

        // Act
        var etas = await _service.CalculateETAForStopAsync(1);

        // Assert
        Assert.NotNull(etas);
    }
}
