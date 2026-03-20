using Wpf.Ui;
using Wpf.Ui.Controls;

namespace FishingCalendar.Views;

/// <summary>
/// Main application window with navigation.
/// </summary>
public partial class MainWindow : FluentWindow
{
    public MainWindow(INavigationService navigationService, IServiceProvider serviceProvider)
    {
        InitializeComponent();

        // Set up navigation
        RootNavigation.SetServiceProvider(serviceProvider);
        navigationService.SetNavigationControl(RootNavigation);

        // Navigate to calendar page on startup
        RootNavigation.Loaded += (s, e) =>
        {
            RootNavigation.Navigate(typeof(Pages.CalendarPage));
        };
    }
}
