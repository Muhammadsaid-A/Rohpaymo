using NetTopologySuite.Geometries;

namespace Rohpaymo.Core.Entities;

public class Route
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Геометрия маршрута (линия)
    public LineString? Geometry { get; set; }

    // Navigation properties
    public ICollection<RouteStop> RouteStops { get; set; } = new List<RouteStop>();
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
