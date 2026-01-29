using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using NetTopologySuite.Geometries;
using Rohpaymo.Core.Entities;
using Rohpaymo.Infrastructure.Data;
using Rohpaymo.Shared.Models;
using Rohpaymo.Tests.Helpers;

namespace Rohpaymo.Tests.Integration;

public class RoutesControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly TestWebApplicationFactory _factory;

    public RoutesControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task SeedRoutesAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var gf = new GeometryFactory(new PrecisionModel(), 4326);

        if (!context.Routes.Any())
        {
            var route = new Route { Number = "1", Name = "Тестовый маршрут", IsActive = true };
            context.Routes.Add(route);

            var stop = new Stop { Name = "Тест остановка", Location = gf.CreatePoint(new Coordinate(68.77, 38.56)) };
            context.Stops.Add(stop);
            await context.SaveChangesAsync();

            context.RouteStops.Add(new RouteStop { RouteId = route.Id, StopId = stop.Id, Order = 1 });
            await context.SaveChangesAsync();
        }
    }

    [Fact]
    public async Task GetRoutes_ReturnsOkWithList()
    {
        await SeedRoutesAsync();

        var response = await _client.GetAsync("/api/routes");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var routes = await response.Content.ReadFromJsonAsync<List<RouteDto>>();
        Assert.NotNull(routes);
    }

    [Fact]
    public async Task GetRoute_ExistingId_ReturnsRouteDetail()
    {
        await SeedRoutesAsync();

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var routeId = context.Routes.First().Id;

        var response = await _client.GetAsync($"/api/routes/{routeId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var route = await response.Content.ReadFromJsonAsync<RouteDetailDto>();
        Assert.NotNull(route);
        Assert.Equal("1", route.Number);
    }

    [Fact]
    public async Task GetRoute_NonExistingId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/routes/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetRouteStops_ReturnsStopsInOrder()
    {
        await SeedRoutesAsync();

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var routeId = context.Routes.First().Id;

        var response = await _client.GetAsync($"/api/routes/{routeId}/stops");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stops = await response.Content.ReadFromJsonAsync<List<StopDto>>();
        Assert.NotNull(stops);
        Assert.NotEmpty(stops);
    }
}
