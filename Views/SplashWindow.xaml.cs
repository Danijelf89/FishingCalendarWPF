using System.Windows;

namespace FishingCalendar.Views;

/// <summary>
/// Splash screen window shown on app startup.
/// </summary>
public partial class SplashWindow : Window
{
    public SplashWindow()
    {
        InitializeComponent();
    }

    public void SetLoadingText(string text)
    {
        LoadingText.Text = text;
    }
}
