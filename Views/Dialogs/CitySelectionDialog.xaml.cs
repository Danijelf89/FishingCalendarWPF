using System.Windows;
using System.Windows.Controls;
using FishingCalendar.Models;

namespace FishingCalendar.Views.Dialogs;

/// <summary>
/// Dialog for selecting a city on first launch.
/// </summary>
public partial class CitySelectionDialog : Window
{
    private readonly List<CityInfo> _allCities;

    public CityInfo? SelectedCity { get; private set; }

    public CitySelectionDialog(List<CityInfo> cities, string? preSelectedCity = null)
    {
        InitializeComponent();
        _allCities = cities.OrderBy(c => c.Name).ToList();
        CityListBox.ItemsSource = _allCities;

        // Pre-select the previously selected city
        if (!string.IsNullOrEmpty(preSelectedCity))
        {
            var city = _allCities.FirstOrDefault(c => c.Name == preSelectedCity);
            if (city != null)
            {
                CityListBox.SelectedItem = city;
                CityListBox.ScrollIntoView(city);
            }
        }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        var filter = SearchBox.Text?.ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(filter))
        {
            CityListBox.ItemsSource = _allCities;
        }
        else
        {
            CityListBox.ItemsSource = _allCities
                .Where(c => c.Name.ToLowerInvariant().Contains(filter))
                .ToList();
        }
    }

    private void CityListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SelectedCity = CityListBox.SelectedItem as CityInfo;
        ConfirmButton.IsEnabled = SelectedCity != null;
        SelectedCityText.Text = SelectedCity != null
            ? $"Izabrano: {SelectedCity.Name}"
            : "Izabrano: -";
    }

    private void ConfirmButton_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedCity != null)
        {
            DialogResult = true;
            Close();
        }
    }

    private void SkipButton_Click(object sender, RoutedEventArgs e)
    {
        SelectedCity = null;
        DialogResult = false;
        Close();
    }
}
