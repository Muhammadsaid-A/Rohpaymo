using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Rohpaymo.Mobile.Admin.Services;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Mobile.Admin.ViewModels;

public class DashboardViewModel : INotifyPropertyChanged
{
    private readonly AdminApiService _api;
    private bool _isLoading;

    public DashboardViewModel(AdminApiService api)
    {
        _api = api;
        RefreshCommand = new Command(async () => await LoadDataAsync());
    }

    public ObservableCollection<ShiftDto> ActiveShifts { get; } = new();
    public ObservableCollection<VehicleDto> AllVehicles { get; } = new();

    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public int ActiveCount => ActiveShifts.Count;
    public int TotalVehicles => AllVehicles.Count;

    public ICommand RefreshCommand { get; }

    public async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            var shifts = await _api.GetActiveVehiclesAsync();
            ActiveShifts.Clear();
            if (shifts != null)
                foreach (var s in shifts) ActiveShifts.Add(s);

            var vehicles = await _api.GetVehiclesAsync();
            AllVehicles.Clear();
            if (vehicles != null)
                foreach (var v in vehicles) AllVehicles.Add(v);

            OnPropertyChanged(nameof(ActiveCount));
            OnPropertyChanged(nameof(TotalVehicles));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading dashboard: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task NotifyDriverAsync(int vehicleId, string message)
    {
        await _api.NotifyDriverAsync(vehicleId, message);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
