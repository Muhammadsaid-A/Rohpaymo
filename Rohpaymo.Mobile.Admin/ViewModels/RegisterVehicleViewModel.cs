using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Rohpaymo.Mobile.Admin.Services;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Mobile.Admin.ViewModels;

public class RegisterVehicleViewModel : INotifyPropertyChanged
{
    private readonly AdminApiService _api;
    private string _vehicleNumber = string.Empty;
    private string? _model;
    private RouteDto? _selectedRoute;
    private string? _message;
    private bool _isLoading;

    public RegisterVehicleViewModel(AdminApiService api)
    {
        _api = api;
        RegisterCommand = new Command(async () => await RegisterAsync());
        LoadRoutesCommand = new Command(async () => await LoadRoutesAsync());
    }

    public string VehicleNumber
    {
        get => _vehicleNumber;
        set { _vehicleNumber = value; OnPropertyChanged(); }
    }

    public string? Model
    {
        get => _model;
        set { _model = value; OnPropertyChanged(); }
    }

    public RouteDto? SelectedRoute
    {
        get => _selectedRoute;
        set { _selectedRoute = value; OnPropertyChanged(); }
    }

    public string? Message
    {
        get => _message;
        set { _message = value; OnPropertyChanged(); }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public ObservableCollection<RouteDto> Routes { get; } = new();

    public ICommand RegisterCommand { get; }
    public ICommand LoadRoutesCommand { get; }

    public async Task LoadRoutesAsync()
    {
        var routes = await _api.GetRoutesAsync();
        Routes.Clear();
        if (routes != null)
            foreach (var r in routes) Routes.Add(r);
    }

    private async Task RegisterAsync()
    {
        if (string.IsNullOrWhiteSpace(VehicleNumber) || SelectedRoute == null)
        {
            Message = "Заполните номер машины и выберите маршрут";
            return;
        }

        IsLoading = true;
        try
        {
            var dto = new RegisterVehicleDto
            {
                Number = VehicleNumber,
                Model = Model,
                RouteId = SelectedRoute.Id
            };

            var vehicle = await _api.RegisterVehicleAsync(dto);
            Message = $"Транспорт {vehicle?.Number} зарегистрирован";
            VehicleNumber = string.Empty;
            Model = null;
        }
        catch (Exception ex)
        {
            Message = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
