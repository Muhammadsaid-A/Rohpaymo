namespace Rohpaymo.Shared.Models;

public class LocationUpdateDto
{
    public int VehicleId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? Speed { get; set; }
    public double? Accuracy { get; set; }
    public double? Heading { get; set; }
    public DateTime Timestamp { get; set; }
}

public class VehicleLocationDto
{
    public int VehicleId { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public int? RouteId { get; set; }
    public string? RouteNumber { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? Speed { get; set; }
    public double? Heading { get; set; }
    public DateTime Timestamp { get; set; }
}

public class ETADto
{
    public int VehicleId { get; set; }
    public int StopId { get; set; }
    public int EstimatedMinutes { get; set; }
    public double DistanceKm { get; set; }
}
