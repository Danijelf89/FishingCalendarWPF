using System.Windows;
using System.Windows.Media.Animation;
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

    private Storyboard? _fishStoryboard;

    /// <summary>
    /// Handles size changes to update fish animations dynamically.
    /// </summary>
    private void FishFooter_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        StartFishAnimations(e.NewSize.Width);
    }

    private void StartFishAnimations(double width)
    {
        // Stop existing animations
        _fishStoryboard?.Stop();

        var storyboard = new Storyboard();

        // Fish 1 - Large, slower, left to right
        var fish1Animation = new DoubleAnimation
        {
            From = -50,
            To = width + 50,
            Duration = TimeSpan.FromSeconds(12),
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        };
        Storyboard.SetTarget(fish1Animation, Fish1);
        Storyboard.SetTargetProperty(fish1Animation, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)"));
        storyboard.Children.Add(fish1Animation);

        // Fish 2 - Medium, right to left (uses TransformGroup, index 1 is TranslateTransform)
        var fish2Animation = new DoubleAnimation
        {
            From = width + 50,
            To = -50,
            Duration = TimeSpan.FromSeconds(15),
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        };
        Storyboard.SetTarget(fish2Animation, Fish2);
        Storyboard.SetTargetProperty(fish2Animation, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[1].(TranslateTransform.X)"));
        storyboard.Children.Add(fish2Animation);

        // Fish 3 - Small, left to right
        var fish3Animation = new DoubleAnimation
        {
            From = -30,
            To = width + 30,
            Duration = TimeSpan.FromSeconds(14),
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        };
        Storyboard.SetTarget(fish3Animation, Fish3);
        Storyboard.SetTargetProperty(fish3Animation, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)"));
        storyboard.Children.Add(fish3Animation);

        // Fish 4 - Large catfish (som), very slow, right to left at the bottom
        var fish4Animation = new DoubleAnimation
        {
            From = width + 80,
            To = -80,
            Duration = TimeSpan.FromSeconds(25),
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        };
        Storyboard.SetTarget(fish4Animation, Fish4);
        Storyboard.SetTargetProperty(fish4Animation, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[1].(TranslateTransform.X)"));
        storyboard.Children.Add(fish4Animation);

        _fishStoryboard = storyboard;
        storyboard.Begin();
    }
}
