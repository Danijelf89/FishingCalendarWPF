using System.Windows.Controls;
using FishingCalendar.ViewModels;

namespace FishingCalendar.Views.Pages;

/// <summary>
/// Stranica za prikaz lovostaja i lovnih dužina.
/// </summary>
public partial class LovostajPage : Page
{
    private readonly LovostajViewModel _viewModel;

    public LovostajPage(LovostajViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;

        InitializeComponent();

        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, System.Windows.RoutedEventArgs e)
    {
        _viewModel.LoadDataCommand.Execute(null);
    }
}
