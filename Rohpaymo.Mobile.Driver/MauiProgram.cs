using Microsoft.Extensions.Logging;
using Rohpaymo.Mobile.Driver.Services;
using Rohpaymo.Mobile.Driver.ViewModels;
using Rohpaymo.Mobile.Driver.Views;

namespace Rohpaymo.Mobile.Driver;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Services
        builder.Services.AddSingleton<ApiService>();
        builder.Services.AddSingleton<SignalRService>();
        builder.Services.AddSingleton<LocationService>();

        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddSingleton<MainViewModel>();

        // Pages
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddSingleton<DriverMainPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
