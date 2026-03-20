using System.Windows.Controls;
using FishingCalendar.ViewModels;

namespace FishingCalendar.Views.Pages;

/// <summary>
/// Stranica za podešavanje notifikacija i izbora riba.
/// </summary>
public partial class SettingsPage : Page
{
    private readonly SettingsViewModel _viewModel;

    public SettingsPage(SettingsViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;

        InitializeComponent();

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, System.Windows.RoutedEventArgs e)
    {
        await _viewModel.LoadSettingsCommand.ExecuteAsync(null);
    }
}
