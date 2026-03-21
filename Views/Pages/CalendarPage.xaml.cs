using System.Windows.Controls;
using System.Windows.Input;
using FishingCalendar.ViewModels;

namespace FishingCalendar.Views.Pages;

/// <summary>
/// Calendar page showing the monthly fishing calendar.
/// </summary>
public partial class CalendarPage : Page
{
    private readonly MainViewModel _viewModel;

    public CalendarPage(MainViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;

        InitializeComponent();

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, System.Windows.RoutedEventArgs e)
    {
        await _viewModel.LoadCalendarCommand.ExecuteAsync(null);
    }

    private void OnOverlayClick(object sender, MouseButtonEventArgs e)
    {
        _viewModel.CloseDayDialogCommand.Execute(null);
        _viewModel.CloseWeatherDialogCommand.Execute(null);
    }

    private void OnDialogClick(object sender, MouseButtonEventArgs e)
    {
        e.Handled = true; // Prevent closing when clicking inside dialog
    }
}
