namespace Rohpaymo.Core.Entities;

public class RouteStop
{
    public int RouteId { get; set; }
    public int StopId { get; set; }
    public int Order { get; set; }
    public double? DistanceFromStart { get; set; }

    // Navigation properties
    public Route Route { get; set; } = null!;
    public Stop Stop { get; set; } = null!;
}
