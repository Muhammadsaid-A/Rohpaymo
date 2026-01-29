namespace Rohpaymo.Shared.Helpers;

public static class GeospatialHelper
{
    private const double EarthRadiusKm = 6371.0;

    /// <summary>
    /// Расчёт расстояния между двумя точками по формуле Haversine (в километрах)
    /// </summary>
    public static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return EarthRadiusKm * c;
    }

    /// <summary>
    /// Проверка, находится ли точка в пределах заданного радиуса
    /// </summary>
    public static bool IsWithinRadius(double centerLat, double centerLon, double pointLat, double pointLon, double radiusKm)
    {
        return CalculateDistance(centerLat, centerLon, pointLat, pointLon) <= radiusKm;
    }

    /// <summary>
    /// Расчёт ETA в минутах на основе расстояния и средней скорости
    /// </summary>
    public static int CalculateETAMinutes(double distanceKm, double averageSpeedKmh)
    {
        if (averageSpeedKmh <= 0) averageSpeedKmh = 20.0; // средняя скорость по умолчанию
        return (int)Math.Ceiling((distanceKm / averageSpeedKmh) * 60);
    }

    /// <summary>
    /// Адаптивный интервал GPS-трекинга (10-30 секунд) в зависимости от скорости
    /// </summary>
    public static int GetAdaptiveInterval(double speedKmh)
    {
        if (speedKmh < 5) return 30;   // стоим или медленно — реже
        if (speedKmh < 20) return 20;  // средняя скорость
        if (speedKmh < 40) return 15;
        return 10;                      // быстро — чаще
    }

    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180.0;
}
