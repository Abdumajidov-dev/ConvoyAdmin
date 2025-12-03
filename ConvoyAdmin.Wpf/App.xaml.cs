using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using ConvoyAdmin.Wpf.Services;
using ConvoyAdmin.Wpf.ViewModels;

namespace ConvoyAdmin.Wpf;

/// <summary>
/// Interaction logic for App.xaml
/// Handles dependency injection setup and application startup
/// </summary>
public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    // ========================================
    // CONFIGURATION - UPDATE THESE VALUES
    // ========================================

    // Backend API configuration
    private const string API_BASE_URL = "http://localhost:5084";
    private const string SIGNALR_HUB_URL = "http://localhost:5084/hubs/location";

    // TODO: Replace with actual JWT token
    // In production, implement proper login flow
    private const string AUTH_TOKEN = "your-jwt-token-here";

    // ========================================

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Configure dependency injection
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);
        _serviceProvider = serviceCollection.BuildServiceProvider();

        // Create and show main window
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    /// <summary>
    /// Configures all services for dependency injection
    /// </summary>
    private void ConfigureServices(IServiceCollection services)
    {
        // Register services as singletons
        services.AddSingleton(sp => new SignalRService(SIGNALR_HUB_URL, AUTH_TOKEN));
        services.AddSingleton(sp => new ApiService(API_BASE_URL, AUTH_TOKEN));
        services.AddSingleton<VisitCalculationService>();
        services.AddSingleton<CsvExportService>();

        // Register ViewModels
        services.AddSingleton<MainViewModel>();

        // Register MainWindow with ViewModel injection
        services.AddSingleton<MainWindow>(sp =>
        {
            var window = new MainWindow();
            var viewModel = sp.GetRequiredService<MainViewModel>();
            window.DataContext = viewModel;
            return window;
        });
    }

    protected override void OnExit(ExitEventArgs e)
    {
        // Dispose service provider on exit
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}
