using System.Windows;
using FishingCalendar.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace FishingCalendar.Views;

/// <summary>
/// Main application window with navigation.
/// </summary>
public partial class MainWindow : FluentWindow
{
    private readonly ISettingsService _settingsService;

    public MainWindow(INavigationService navigationService, IServiceProvider serviceProvider, ISettingsService settingsService)
    {
        _settingsService = settingsService;

        InitializeComponent();

        // Set up navigation
        RootNavigation.SetServiceProvider(serviceProvider);
        navigationService.SetNavigationControl(RootNavigation);

        // Navigate to calendar page on startup
        RootNavigation.Loaded += (s, e) =>
        {
            RootNavigation.Navigate(typeof(Pages.CalendarPage));

            // Load location from settings
            if (_settingsService.Settings.HasSelectedCity && !string.IsNullOrEmpty(_settingsService.Settings.SelectedCity))
            {
                SetLocation(_settingsService.Settings.SelectedCity);
            }
        };
    }

    /// <summary>
    /// Sets the location display in the title bar.
    /// </summary>
    public void SetLocation(string? cityName)
    {
        if (!string.IsNullOrEmpty(cityName))
        {
            LocationText.Text = $"Lokacija: {cityName}";
            LocationBorder.Visibility = Visibility.Visible;
        }
        else
        {
            LocationBorder.Visibility = Visibility.Collapsed;
        }
    }
}
