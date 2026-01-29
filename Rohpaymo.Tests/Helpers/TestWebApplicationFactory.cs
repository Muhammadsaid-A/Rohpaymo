using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rohpaymo.Core.Interfaces;
using Rohpaymo.Infrastructure.Data;
using Moq;
using StackExchange.Redis;

namespace Rohpaymo.Tests.Helpers;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Заменяем PostgreSQL на InMemory
            var dbDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (dbDescriptor != null) services.Remove(dbDescriptor);

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid()));

            // Заменяем Redis на mock
            var redisDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(IConnectionMultiplexer));
            if (redisDescriptor != null) services.Remove(redisDescriptor);

            var redisMock = new Mock<IConnectionMultiplexer>();
            var dbMock = new Mock<IDatabase>();
            redisMock.Setup(r => r.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
                .Returns(dbMock.Object);
            services.AddSingleton(redisMock.Object);

            // Заменяем CachingService на mock
            var cachingDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(ICachingService));
            if (cachingDescriptor != null) services.Remove(cachingDescriptor);

            var cacheMock = new Mock<ICachingService>();
            services.AddScoped(_ => cacheMock.Object);
        });

        builder.UseEnvironment("Development");
    }
}
