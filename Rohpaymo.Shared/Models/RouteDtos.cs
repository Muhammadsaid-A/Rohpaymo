namespace Rohpaymo.Shared.Models;

public class RouteDto
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int StopCount { get; set; }
    public int ActiveVehicleCount { get; set; }
}

public class RouteDetailDto : RouteDto
{
    public List<StopDto> Stops { get; set; } = new();
    public List<VehicleLocationDto> ActiveVehicles { get; set; } = new();
}

public class StopDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? QRCode { get; set; }
    public int Order { get; set; }
}

public class StopDetailDto : StopDto
{
    public List<RouteDto> Routes { get; set; } = new();
    public List<NearbyVehicleDto> NearbyVehicles { get; set; } = new();
}

public class NearbyVehicleDto
{
    public int VehicleId { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string RouteNumber { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public double DistanceKm { get; set; }
    public int EstimatedMinutes { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
