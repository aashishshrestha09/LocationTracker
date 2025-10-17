using Microsoft.Extensions.Logging;
using LocationTracker.Services;
using LocationTracker.ViewModels;
using LocationTracker.Views;

namespace LocationTracker
{
    /// <summary>
    /// MauiProgram class is the entry point for configuring the .NET MAUI application.
    /// Registers services, configures dependency injection, and sets up application resources.
    /// </summary>
    public static class MauiProgram
    {
        /// <summary>
        /// Creates and configures the MAUI application.
        /// Registers all necessary services including Maps, SQLite, and custom services.
        /// </summary>
        /// <returns>The configured MauiApp instance</returns>
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiMaps() // Enable .NET MAUI Maps support
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Register services for dependency injection
            // Singleton services persist throughout the application lifecycle
            builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
            builder.Services.AddSingleton<ILocationTrackingService, LocationTrackingService>();
            builder.Services.AddSingleton<IPermissionService, PermissionService>();

            // Register pages and view models
            // Transient services are created each time they are requested
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<MainViewModel>();

#if DEBUG
            // Add debug logging in development builds
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
