using FishingCalendar.Helpers;
using FishingCalendar.Services;
using FishingCalendar.Services.Interfaces;
using FishingCalendar.ViewModels;
using FishingCalendar.Views;
using FishingCalendar.Views.Pages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using System.Windows;
using System.Windows.Threading;
using Wpf.Ui;
using Wpf.Ui.DependencyInjection;

namespace FishingCalendar;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App
{
    private static readonly IHost _host = Host
        .CreateDefaultBuilder()
        .UseSerilog((context, services, configuration) =>
        {
            AppPaths.EnsureDirectoriesExist();
            configuration
                .MinimumLevel.Information()
                .WriteTo.File(
                    AppPaths.LogFile,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7);
        })
        .ConfigureServices((context, services) =>
        {
            // WPF-UI Services with page provider
            services.AddNavigationViewPageProvider();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<ISnackbarService, SnackbarService>();
            services.AddSingleton<IContentDialogService, ContentDialogService>();

            // Application Services
            services.AddSingleton<ISettingsService, SettingsService>();
            services.AddSingleton<IDataService, DataService>();
            services.AddSingleton<INotificationService, NotificationService>();
            services.AddSingleton<IWebScraperService, WebScraperService>();
            services.AddSingleton<IFishSpeciesService, FishSpeciesService>();
            services.AddSingleton<IDiaryService, DiaryService>();
            services.AddHttpClient<IWebScraperService, WebScraperService>();
            services.AddHttpClient<IWeatherService, WeatherService>();

            // Background Service
            services.AddHostedService<NotificationBackgroundService>();

            // ViewModels
            services.AddTransient<MainViewModel>();
            services.AddTransient<SettingsViewModel>();
            services.AddTransient<LovostajViewModel>();
            services.AddTransient<DiaryViewModel>();

            // Views
            services.AddSingleton<MainWindow>();
            services.AddTransient<CalendarPage>();
            services.AddTransient<SettingsPage>();
            services.AddTransient<LovostajPage>();
            services.AddTransient<DiaryPage>();
            services.AddTransient<VrsteRibaPage>();
        })
        .Build();

    /// <summary>
    /// Gets services.
    /// </summary>
    public static IServiceProvider Services => _host.Services;

    /// <summary>
    /// Occurs when the application is loading.
    /// </summary>
    private async void OnStartup(object sender, StartupEventArgs e)
    {
        await _host.StartAsync();

        // Load initial settings
        var settingsService = Services.GetRequiredService<ISettingsService>();
        await settingsService.LoadSettingsAsync();

        // Apply saved theme
        var isDarkTheme = settingsService.Settings.IsDarkTheme;
        Wpf.Ui.Appearance.ApplicationThemeManager.Apply(
            isDarkTheme ? Wpf.Ui.Appearance.ApplicationTheme.Dark : Wpf.Ui.Appearance.ApplicationTheme.Light);

        // Load initial data
        var dataService = Services.GetRequiredService<IDataService>();
        await dataService.LoadDataAsync();

        // Show main window
        var mainWindow = Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    /// <summary>
    /// Occurs when the application is closing.
    /// </summary>
    private async void OnExit(object sender, ExitEventArgs e)
    {
        await _host.StopAsync();
        _host.Dispose();

        // Clean up toast notifications
        try
        {
            Microsoft.Toolkit.Uwp.Notifications.ToastNotificationManagerCompat.Uninstall();
        }
        catch
        {
            // Ignore cleanup errors
        }
    }

    /// <summary>
    /// Occurs when an exception is thrown by an application but not handled.
    /// </summary>
    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        var logger = Services.GetService<ILogger<App>>();
        logger?.LogError(e.Exception, "Unhandled exception");

        MessageBox.Show(
            $"Došlo je do neočekivane greške: {e.Exception.Message}",
            "Greška",
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        e.Handled = true;
    }
}
