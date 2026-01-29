using Rohpaymo.Shared.Helpers;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Mobile.Driver.Services;

public class LocationService
{
    private CancellationTokenSource? _cts;
    private bool _isTracking;

    public event Action<LocationUpdateDto>? OnLocationChanged;
    public bool IsTracking => _isTracking;

    public async Task StartTrackingAsync(int vehicleId)
    {
        if (_isTracking) return;
        _isTracking = true;
        _cts = new CancellationTokenSource();

        await Task.Run(async () =>
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                try
                {
                    var request = new GeolocationRequest(GeolocationAccuracy.Best);
                    var location = await Geolocation.Default.GetLocationAsync(request, _cts.Token);

                    if (location != null)
                    {
                        var dto = new LocationUpdateDto
                        {
                            VehicleId = vehicleId,
                            Latitude = location.Latitude,
                            Longitude = location.Longitude,
                            Speed = location.Speed,
                            Accuracy = location.Accuracy,
                            Heading = location.Course,
                            Timestamp = DateTime.UtcNow
                        };

                        OnLocationChanged?.Invoke(dto);

                        // Адаптивный интервал на основе скорости
                        var speedKmh = (location.Speed ?? 0) * 3.6; // м/с -> км/ч
                        var interval = GeospatialHelper.GetAdaptiveInterval(speedKmh);
                        await Task.Delay(TimeSpan.FromSeconds(interval), _cts.Token);
                    }
                    else
                    {
                        await Task.Delay(TimeSpan.FromSeconds(10), _cts.Token);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"GPS ошибка: {ex.Message}");
                    await Task.Delay(TimeSpan.FromSeconds(10), _cts.Token);
                }
            }
        }, _cts.Token);
    }

    public void StopTracking()
    {
        _isTracking = false;
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }
}
