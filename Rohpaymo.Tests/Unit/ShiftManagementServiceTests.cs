using Microsoft.Extensions.Logging;
using Moq;
using Rohpaymo.Core.Entities;
using Rohpaymo.Core.Enums;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Core.Services;

namespace Rohpaymo.Tests.Unit;

public class ShiftManagementServiceTests
{
    private readonly Mock<IShiftRepository> _shiftRepoMock;
    private readonly Mock<IVehicleRepository> _vehicleRepoMock;
    private readonly Mock<ICachingService> _cacheMock;
    private readonly Mock<ILogger<ShiftManagementService>> _loggerMock;
    private readonly ShiftManagementService _service;

    public ShiftManagementServiceTests()
    {
        _shiftRepoMock = new Mock<IShiftRepository>();
        _vehicleRepoMock = new Mock<IVehicleRepository>();
        _cacheMock = new Mock<ICachingService>();
        _loggerMock = new Mock<ILogger<ShiftManagementService>>();

        _service = new ShiftManagementService(
            _shiftRepoMock.Object,
            _vehicleRepoMock.Object,
            _cacheMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task StartShift_ValidData_CreatesShiftAndUpdatesVehicle()
    {
        // Arrange
        _shiftRepoMock.Setup(r => r.GetActiveShiftAsync(1)).ReturnsAsync((Shift?)null);
        _shiftRepoMock.Setup(r => r.GetActiveShiftByDriverAsync(1)).ReturnsAsync((Shift?)null);
        _vehicleRepoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Vehicle { Id = 1, Number = "01-01 ДШ", Status = VehicleStatus.Active });
        _shiftRepoMock.Setup(r => r.AddAsync(It.IsAny<Shift>()))
            .ReturnsAsync((Shift s) => { s.Id = 10; return s; });

        // Act
        var result = await _service.StartShiftAsync(1, 1, 1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.VehicleId);
        _vehicleRepoMock.Verify(r => r.UpdateAsync(It.Is<Vehicle>(
            v => v.Status == VehicleStatus.OnRoute)), Times.Once);
        _cacheMock.Verify(c => c.AddActiveVehicleToRouteAsync(1, 1), Times.Once);
    }

    [Fact]
    public async Task StartShift_VehicleAlreadyHasActiveShift_ThrowsException()
    {
        // Arrange
        _shiftRepoMock.Setup(r => r.GetActiveShiftAsync(1))
            .ReturnsAsync(new Shift { Id = 5, VehicleId = 1 });

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.StartShiftAsync(1, 1, 1));
    }

    [Fact]
    public async Task StartShift_DriverAlreadyHasActiveShift_ThrowsException()
    {
        // Arrange
        _shiftRepoMock.Setup(r => r.GetActiveShiftAsync(1)).ReturnsAsync((Shift?)null);
        _shiftRepoMock.Setup(r => r.GetActiveShiftByDriverAsync(1))
            .ReturnsAsync(new Shift { Id = 5, DriverId = 1 });

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.StartShiftAsync(1, 1, 1));
    }

    [Fact]
    public async Task StartShift_VehicleNotFound_ThrowsException()
    {
        // Arrange
        _shiftRepoMock.Setup(r => r.GetActiveShiftAsync(99)).ReturnsAsync((Shift?)null);
        _shiftRepoMock.Setup(r => r.GetActiveShiftByDriverAsync(1)).ReturnsAsync((Shift?)null);
        _vehicleRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Vehicle?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.StartShiftAsync(99, 1, 1));
    }

    [Fact]
    public async Task EndShift_ValidShift_CompletesShiftAndUpdatesVehicle()
    {
        // Arrange
        var shift = new Shift
        {
            Id = 10,
            VehicleId = 1,
            DriverId = 1,
            RouteId = 1,
            Status = ShiftStatus.Active,
            StartTime = DateTime.UtcNow.AddHours(-2)
        };

        _shiftRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(shift);
        _vehicleRepoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Vehicle { Id = 1, Status = VehicleStatus.OnRoute });

        // Act
        var result = await _service.EndShiftAsync(10);

        // Assert
        Assert.Equal("Completed", result.Status);
        Assert.NotNull(result.EndTime);
        _vehicleRepoMock.Verify(r => r.UpdateAsync(It.Is<Vehicle>(
            v => v.Status == VehicleStatus.Active)), Times.Once);
        _cacheMock.Verify(c => c.RemoveActiveVehicleFromRouteAsync(1, 1), Times.Once);
    }

    [Fact]
    public async Task EndShift_ShiftNotFound_ThrowsException()
    {
        // Arrange
        _shiftRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Shift?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.EndShiftAsync(999));
    }

    [Fact]
    public async Task GetActiveShifts_ReturnsFormattedList()
    {
        // Arrange
        var shifts = new List<Shift>
        {
            new()
            {
                Id = 1,
                VehicleId = 1,
                Vehicle = new Vehicle { Number = "01-01 ДШ" },
                Driver = new Driver { FirstName = "Иван", LastName = "Иванов" },
                Route = new Route { Number = "1" },
                Status = ShiftStatus.Active,
                StartTime = DateTime.UtcNow
            }
        };

        _shiftRepoMock.Setup(r => r.GetActiveShiftsAsync()).ReturnsAsync(shifts);

        // Act
        var result = (await _service.GetActiveShiftsAsync()).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal("01-01 ДШ", result[0].VehicleNumber);
        Assert.Equal("Иван Иванов", result[0].DriverName);
        Assert.Equal("1", result[0].RouteNumber);
    }
}
