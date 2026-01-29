namespace Rohpaymo.Shared.Constants;

public static class AppConstants
{
    public const string AppName = "Роҳпаймо";
    public const string AppNameLatin = "Rohpaymo";

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Driver = "Driver";
        public const string Passenger = "Passenger";
    }

    public static class SignalR
    {
        public const string TrackingHubUrl = "/hubs/tracking";
        public const string LocationUpdated = "LocationUpdated";
        public const string VehicleStatusChanged = "VehicleStatusChanged";
        public const string ETAUpdated = "ETAUpdated";
    }

    public static class Cache
    {
        public const string VehicleLocationPrefix = "vehicle:location:";
        public const string ActiveVehiclesOnRoute = "route:active:";
        public const int LocationTTLSeconds = 60;
        public const int ActiveVehiclesTTLSeconds = 30;
    }

    public static class Tracking
    {
        public const int MinIntervalSeconds = 10;
        public const int MaxIntervalSeconds = 30;
        public const double MinSpeedKmh = 5.0;
        public const double MaxSpeedKmh = 60.0;
    }
}
