using System.Windows;
using System.Windows.Controls;
using FishingCalendar.ViewModels;

namespace FishingCalendar.Views.Controls;

/// <summary>
/// Control for displaying a single calendar day.
/// </summary>
public partial class CalendarDayControl : UserControl
{
    public static readonly RoutedEvent AddDiaryRequestedEvent = EventManager.RegisterRoutedEvent(
        "AddDiaryRequested",
        RoutingStrategy.Bubble,
        typeof(RoutedEventHandler),
        typeof(CalendarDayControl));

    public event RoutedEventHandler AddDiaryRequested
    {
        add => AddHandler(AddDiaryRequestedEvent, value);
        remove => RemoveHandler(AddDiaryRequestedEvent, value);
    }

    public CalendarDayControl()
    {
        InitializeComponent();
    }

    private void AddDiaryButton_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true; // Prevent triggering the card click

        if (DataContext is CalendarDayViewModel dayVm)
        {
            // Find the parent page and execute the command
            var page = FindParent<Page>(this);
            if (page?.DataContext is MainViewModel mainVm)
            {
                mainVm.OpenDiaryEditorCommand.Execute(dayVm);
            }
        }
    }

    private void WeatherIcon_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true; // Prevent triggering the card click

        if (DataContext is CalendarDayViewModel dayVm)
        {
            var page = FindParent<Page>(this);
            if (page?.DataContext is MainViewModel mainVm)
            {
                mainVm.ShowWeatherDetailsCommand.Execute(dayVm);
            }
        }
    }

    private static T? FindParent<T>(DependencyObject child) where T : DependencyObject
    {
        var parent = System.Windows.Media.VisualTreeHelper.GetParent(child);
        while (parent != null)
        {
            if (parent is T typedParent)
                return typedParent;
            parent = System.Windows.Media.VisualTreeHelper.GetParent(parent);
        }
        return null;
    }
}
