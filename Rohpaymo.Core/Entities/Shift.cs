using Rohpaymo.Core.Enums;

namespace Rohpaymo.Core.Entities;

public class Shift
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public int DriverId { get; set; }
    public int RouteId { get; set; }
    public ShiftStatus Status { get; set; } = ShiftStatus.Active;
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public DateTime? EndTime { get; set; }

    // Navigation properties
    public Vehicle Vehicle { get; set; } = null!;
    public Driver Driver { get; set; } = null!;
    public Route Route { get; set; } = null!;
}
