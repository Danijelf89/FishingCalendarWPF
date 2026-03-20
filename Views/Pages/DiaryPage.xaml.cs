using System.Windows.Controls;
using FishingCalendar.ViewModels;

namespace FishingCalendar.Views.Pages;

/// <summary>
/// Stranica za dnevnik pecanja.
/// </summary>
public partial class DiaryPage : Page
{
    private readonly DiaryViewModel _viewModel;

    public DiaryPage(DiaryViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;

        InitializeComponent();

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, System.Windows.RoutedEventArgs e)
    {
        await _viewModel.LoadEntriesCommand.ExecuteAsync(null);
    }
}
