using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Rohpaymo.Mobile.Driver.Services;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Mobile.Driver.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ApiService _api;
    private readonly LocationService _locationService;
    private readonly SignalRService _signalR;

    private bool _isTracking;
    private string _status = "Не подключён";
    private string _connectionStatus = "Отключено";
    private double _currentSpeed;
    private double _latitude;
    private double _longitude;
    private int _vehicleId;
    private int _shiftId;
    private RouteDto? _currentRoute;

    public MainViewModel(ApiService api, LocationService locationService, SignalRService signalR)
    {
        _api = api;
        _locationService = locationService;
        _signalR = signalR;

        StartShiftCommand = new Command(async () => await StartShiftAsync(), () => !IsTracking);
        EndShiftCommand = new Command(async () => await EndShiftAsync(), () => IsTracking);

        _locationService.OnLocationChanged += OnLocationChanged;
        _signalR.OnConnectionStateChanged += state => ConnectionStatus = state;
    }

    public bool IsTracking
    {
        get => _isTracking;
        set { _isTracking = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusText)); }
    }

    public string Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); }
    }

    public string ConnectionStatus
    {
        get => _connectionStatus;
        set { _connectionStatus = value; OnPropertyChanged(); }
    }

    public double CurrentSpeed
    {
        get => _currentSpeed;
        set { _currentSpeed = value; OnPropertyChanged(); OnPropertyChanged(nameof(SpeedText)); }
    }

    public double Latitude
    {
        get => _latitude;
        set { _latitude = value; OnPropertyChanged(); }
    }

    public double Longitude
    {
        get => _longitude;
        set { _longitude = value; OnPropertyChanged(); }
    }

    public RouteDto? CurrentRoute
    {
        get => _currentRoute;
        set { _currentRoute = value; OnPropertyChanged(); }
    }

    public string StatusText => IsTracking ? "На маршруте" : "Не на маршруте";
    public string SpeedText => $"{CurrentSpeed:F0} км/ч";

    public int VehicleId
    {
        get => _vehicleId;
        set { _vehicleId = value; OnPropertyChanged(); }
    }

    public ICommand StartShiftCommand { get; }
    public ICommand EndShiftCommand { get; }

    public async Task InitializeAsync(string token)
    {
        try
        {
            await _signalR.ConnectAsync(token);
        }
        catch (Exception ex)
        {
            Status = $"Ошибка подключения: {ex.Message}";
        }
    }

    private async Task StartShiftAsync()
    {
        if (VehicleId <= 0 || CurrentRoute == null) return;

        try
        {
            var shift = await _api.StartShiftAsync(VehicleId, new StartShiftDto { RouteId = CurrentRoute.Id });
            if (shift != null)
            {
                _shiftId = shift.Id;
                IsTracking = true;
                Status = $"Маршрут {CurrentRoute.Number}: {CurrentRoute.Name}";
                await _locationService.StartTrackingAsync(VehicleId);
            }
        }
        catch (Exception ex)
        {
            Status = $"Ошибка: {ex.Message}";
        }
    }

    private async Task EndShiftAsync()
    {
        try
        {
            _locationService.StopTracking();
            await _api.EndShiftAsync(_shiftId);
            IsTracking = false;
            Status = "Смена завершена";
        }
        catch (Exception ex)
        {
            Status = $"Ошибка: {ex.Message}";
        }
    }

    private async void OnLocationChanged(LocationUpdateDto location)
    {
        Latitude = location.Latitude;
        Longitude = location.Longitude;
        CurrentSpeed = (location.Speed ?? 0) * 3.6; // м/с -> км/ч

        try
        {
            await _signalR.SendLocationAsync(location);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка отправки координат: {ex.Message}");
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
