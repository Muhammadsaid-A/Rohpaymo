using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NetTopologySuite.Geometries;
using Rohpaymo.Core.Entities;
using Rohpaymo.Core.Enums;

namespace Rohpaymo.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.MigrateAsync();

        await SeedRolesAsync(roleManager);
        await SeedUsersAsync(userManager);
        await SeedRoutesAndStopsAsync(context);
        await SeedVehiclesAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = { "Admin", "Driver", "Passenger" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager)
    {
        // Admin
        if (await userManager.FindByNameAsync("admin") == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin",
                Email = "admin@rohpaymo.tj",
                FullName = "Администратор",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Test driver
        if (await userManager.FindByNameAsync("driver1") == null)
        {
            var driver = new ApplicationUser
            {
                UserName = "driver1",
                Email = "driver1@rohpaymo.tj",
                FullName = "Водитель Тест",
                PhoneNumber = "+992901234567",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(driver, "Driver123!");
            await userManager.AddToRoleAsync(driver, "Driver");
        }
    }

    private static async Task SeedRoutesAndStopsAsync(ApplicationDbContext context)
    {
        if (await context.Routes.AnyAsync()) return;

        var geometryFactory = new GeometryFactory(new PrecisionModel(), 4326);

        // Остановки Душанбе
        var stops = new List<Stop>
        {
            new() { Name = "Гипрозем", Address = "ул. Рудаки", Location = geometryFactory.CreatePoint(new Coordinate(68.7738, 38.5601)) },
            new() { Name = "Саховат", Address = "ул. Рудаки", Location = geometryFactory.CreatePoint(new Coordinate(68.7762, 38.5575)) },
            new() { Name = "Площадь Дусти", Address = "ул. Рудаки", Location = geometryFactory.CreatePoint(new Coordinate(68.7790, 38.5547)) },
            new() { Name = "ЦУМ", Address = "ул. Рудаки", Location = geometryFactory.CreatePoint(new Coordinate(68.7810, 38.5520)) },
            new() { Name = "Кинотеатр Ватан", Address = "ул. Рудаки", Location = geometryFactory.CreatePoint(new Coordinate(68.7840, 38.5490)) },
            new() { Name = "Пивзавод", Address = "ул. Рудаки", Location = geometryFactory.CreatePoint(new Coordinate(68.7870, 38.5460)) },
            new() { Name = "Парк Фирдавси", Address = "пр. Исмоили Сомони", Location = geometryFactory.CreatePoint(new Coordinate(68.7650, 38.5600)) },
            new() { Name = "Оперный театр", Address = "пр. Исмоили Сомони", Location = geometryFactory.CreatePoint(new Coordinate(68.7700, 38.5580)) },
        };

        context.Stops.AddRange(stops);
        await context.SaveChangesAsync();

        // Маршруты
        var route1 = new Route
        {
            Number = "1",
            Name = "Гипрозем — Пивзавод",
            Description = "Центральный маршрут по ул. Рудаки",
            IsActive = true
        };
        var route2 = new Route
        {
            Number = "3",
            Name = "Парк Фирдавси — ЦУМ",
            Description = "Маршрут через пр. Исмоили Сомони",
            IsActive = true
        };

        context.Routes.AddRange(route1, route2);
        await context.SaveChangesAsync();

        // Связь маршрутов с остановками
        var routeStops = new List<RouteStop>
        {
            new() { RouteId = route1.Id, StopId = stops[0].Id, Order = 1 },
            new() { RouteId = route1.Id, StopId = stops[1].Id, Order = 2 },
            new() { RouteId = route1.Id, StopId = stops[2].Id, Order = 3 },
            new() { RouteId = route1.Id, StopId = stops[3].Id, Order = 4 },
            new() { RouteId = route1.Id, StopId = stops[4].Id, Order = 5 },
            new() { RouteId = route1.Id, StopId = stops[5].Id, Order = 6 },
            new() { RouteId = route2.Id, StopId = stops[6].Id, Order = 1 },
            new() { RouteId = route2.Id, StopId = stops[7].Id, Order = 2 },
            new() { RouteId = route2.Id, StopId = stops[2].Id, Order = 3 },
            new() { RouteId = route2.Id, StopId = stops[3].Id, Order = 4 },
        };

        context.RouteStops.AddRange(routeStops);
        await context.SaveChangesAsync();
    }

    private static async Task SeedVehiclesAsync(ApplicationDbContext context)
    {
        if (await context.Vehicles.AnyAsync()) return;

        var route = await context.Routes.FirstAsync();

        var vehicles = new List<Vehicle>
        {
            new() { Number = "01-01 ДШ", Model = "ПАЗ-3205", RouteId = route.Id, Status = VehicleStatus.Active },
            new() { Number = "01-02 ДШ", Model = "ПАЗ-3205", RouteId = route.Id, Status = VehicleStatus.Active },
            new() { Number = "01-03 ДШ", Model = "MAN Lion's City", RouteId = route.Id, Status = VehicleStatus.Inactive },
        };

        context.Vehicles.AddRange(vehicles);
        await context.SaveChangesAsync();
    }
}
