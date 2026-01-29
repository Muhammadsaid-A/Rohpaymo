using Rohpaymo.Core.Enums;

namespace Rohpaymo.Core.Entities;

public class Vehicle
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string? Model { get; set; }
    public VehicleStatus Status { get; set; } = VehicleStatus.Inactive;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Foreign keys
    public int? RouteId { get; set; }
    public string? DriverId { get; set; }

    // Navigation properties
    public Route? Route { get; set; }
    public Driver? Driver { get; set; }
    public ICollection<TrackingHistory> TrackingHistories { get; set; } = new List<TrackingHistory>();
    public ICollection<Shift> Shifts { get; set; } = new List<Shift>();
}
