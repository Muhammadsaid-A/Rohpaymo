using System.Text.Json;
using Microsoft.Extensions.Logging;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Shared.Constants;
using Rohpaymo.Shared.Models;
using StackExchange.Redis;

namespace Rohpaymo.Infrastructure.Repositories;

public class CachingService : ICachingService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<CachingService> _logger;

    public CachingService(IConnectionMultiplexer redis, ILogger<CachingService> logger)
    {
        _redis = redis;
        _logger = logger;
    }

    private IDatabase Db => _redis.GetDatabase();

    public async Task SetVehicleLocationAsync(int vehicleId, VehicleLocationDto location)
    {
        var key = $"{AppConstants.Cache.VehicleLocationPrefix}{vehicleId}";
        var json = JsonSerializer.Serialize(location);
        await Db.StringSetAsync(key, json, TimeSpan.FromSeconds(AppConstants.Cache.LocationTTLSeconds));
    }

    public async Task<VehicleLocationDto?> GetVehicleLocationAsync(int vehicleId)
    {
        var key = $"{AppConstants.Cache.VehicleLocationPrefix}{vehicleId}";
        var json = await Db.StringGetAsync(key);
        if (json.IsNullOrEmpty) return null;
        return JsonSerializer.Deserialize<VehicleLocationDto>(json.ToString());
    }

    public async Task<List<int>> GetActiveVehicleIdsOnRouteAsync(int routeId)
    {
        var key = $"{AppConstants.Cache.ActiveVehiclesOnRoute}{routeId}";
        var members = await Db.SetMembersAsync(key);
        return members.Select(m => (int)m).ToList();
    }

    public async Task AddActiveVehicleToRouteAsync(int routeId, int vehicleId)
    {
        var key = $"{AppConstants.Cache.ActiveVehiclesOnRoute}{routeId}";
        await Db.SetAddAsync(key, vehicleId);
        await Db.KeyExpireAsync(key, TimeSpan.FromHours(24));
    }

    public async Task RemoveActiveVehicleFromRouteAsync(int routeId, int vehicleId)
    {
        var key = $"{AppConstants.Cache.ActiveVehiclesOnRoute}{routeId}";
        await Db.SetRemoveAsync(key, vehicleId);
    }
}
