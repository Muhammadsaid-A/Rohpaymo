using Rohpaymo.Shared.Helpers;

namespace Rohpaymo.Tests.Unit;

public class GeospatialHelperTests
{
    [Fact]
    public void CalculateDistance_SamePoint_ReturnsZero()
    {
        var distance = GeospatialHelper.CalculateDistance(38.56, 68.77, 38.56, 68.77);

        Assert.Equal(0, distance);
    }

    [Fact]
    public void CalculateDistance_KnownPoints_ReturnsCorrectDistance()
    {
        // Расстояние между Гипрозем и ЦУМ в Душанбе (~1 км)
        var distance = GeospatialHelper.CalculateDistance(
            38.5601, 68.7738,  // Гипрозем
            38.5520, 68.7810); // ЦУМ

        Assert.InRange(distance, 0.5, 2.0);
    }

    [Fact]
    public void CalculateDistance_LargeDistance_ReturnsReasonableValue()
    {
        // Москва - Душанбе (~3300 км)
        var distance = GeospatialHelper.CalculateDistance(
            55.7558, 37.6173,   // Москва
            38.5601, 68.7738);  // Душанбе

        Assert.InRange(distance, 3000, 3600);
    }

    [Fact]
    public void IsWithinRadius_PointInside_ReturnsTrue()
    {
        var result = GeospatialHelper.IsWithinRadius(
            38.5601, 68.7738,  // центр
            38.5575, 68.7762,  // рядом (~350м)
            1.0);               // радиус 1 км

        Assert.True(result);
    }

    [Fact]
    public void IsWithinRadius_PointOutside_ReturnsFalse()
    {
        var result = GeospatialHelper.IsWithinRadius(
            38.5601, 68.7738,  // центр
            38.5460, 68.7870,  // далеко (~2 км)
            0.5);               // радиус 0.5 км

        Assert.False(result);
    }

    [Fact]
    public void CalculateETAMinutes_NormalSpeed_ReturnsCorrectTime()
    {
        // 2 км при 30 км/ч = 4 мин
        var eta = GeospatialHelper.CalculateETAMinutes(2.0, 30.0);

        Assert.Equal(4, eta);
    }

    [Fact]
    public void CalculateETAMinutes_ZeroSpeed_UsesDefault()
    {
        // При 0 км/ч используется default 20 км/ч
        // 1 км / 20 км/ч = 3 мин
        var eta = GeospatialHelper.CalculateETAMinutes(1.0, 0);

        Assert.Equal(3, eta);
    }

    [Fact]
    public void CalculateETAMinutes_ShortDistance_ReturnsAtLeastOneMinute()
    {
        var eta = GeospatialHelper.CalculateETAMinutes(0.1, 60.0);

        Assert.True(eta >= 1);
    }

    [Theory]
    [InlineData(0, 30)]     // стоим -> 30 сек
    [InlineData(3, 30)]     // медленно -> 30 сек
    [InlineData(10, 20)]    // средне -> 20 сек
    [InlineData(25, 15)]    // быстрее -> 15 сек
    [InlineData(50, 10)]    // быстро -> 10 сек
    public void GetAdaptiveInterval_ReturnsCorrectInterval(double speedKmh, int expectedInterval)
    {
        var interval = GeospatialHelper.GetAdaptiveInterval(speedKmh);

        Assert.Equal(expectedInterval, interval);
    }

    [Fact]
    public void GetAdaptiveInterval_AlwaysInRange10To30()
    {
        for (double speed = 0; speed <= 120; speed += 5)
        {
            var interval = GeospatialHelper.GetAdaptiveInterval(speed);
            Assert.InRange(interval, 10, 30);
        }
    }
}
