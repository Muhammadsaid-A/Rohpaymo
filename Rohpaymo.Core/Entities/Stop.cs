using NetTopologySuite.Geometries;

namespace Rohpaymo.Core.Entities;

public class Stop
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public Point Location { get; set; } = null!;
    public string? QRCode { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<RouteStop> RouteStops { get; set; } = new List<RouteStop>();
}
