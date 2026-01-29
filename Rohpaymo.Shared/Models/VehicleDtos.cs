namespace Rohpaymo.Shared.Models;

public class VehicleDto
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string? Model { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int? RouteId { get; set; }
    public string? RouteNumber { get; set; }
    public string? DriverName { get; set; }
}

public class StartShiftDto
{
    public int RouteId { get; set; }
}

public class ShiftDto
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string RouteNumber { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class RegisterVehicleDto
{
    public string Number { get; set; } = string.Empty;
    public string? Model { get; set; }
    public int RouteId { get; set; }
}

public class NotifyDriverDto
{
    public string Message { get; set; } = string.Empty;
}
