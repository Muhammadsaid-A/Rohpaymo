using NetTopologySuite.Geometries;

namespace Rohpaymo.Core.Entities;

public class TrackingHistory
{
    public long Id { get; set; }
    public int VehicleId { get; set; }
    public Point Location { get; set; } = null!;
    public double? Speed { get; set; }
    public double? Accuracy { get; set; }
    public double? Heading { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Vehicle Vehicle { get; set; } = null!;
}
