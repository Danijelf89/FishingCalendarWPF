using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace FishingCalendar.Converters;

/// <summary>
/// Converts boolean to Visibility.
/// </summary>
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var invert = parameter?.ToString() == "Invert";
        var isVisible = value is bool b && b;
        if (invert) isVisible = !isVisible;
        return isVisible ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is Visibility v && v == Visibility.Visible;
    }
}

/// <summary>
/// Converts boolean to inverted boolean.
/// </summary>
public class InverseBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is bool b && !b;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is bool b && !b;
    }
}

/// <summary>
/// Converts fish availability to background brush.
/// </summary>
public class FishToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var hasFish = value is bool b && b;
        return hasFish
            ? new SolidColorBrush(Color.FromArgb(40, 76, 175, 80))  // Semi-transparent green
            : Brushes.Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts favorite fish availability to accent brush.
/// </summary>
public class FavoriteFishToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var hasFavorite = value is bool b && b;
        return hasFavorite
            ? new SolidColorBrush(Color.FromArgb(255, 76, 175, 80))  // Bright green
            : new SolidColorBrush(Color.FromArgb(100, 150, 150, 150));  // Gray
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts current month flag to opacity.
/// </summary>
public class CurrentMonthToOpacityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is bool isCurrentMonth && isCurrentMonth ? 1.0 : 0.4;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts today flag to border thickness.
/// </summary>
public class TodayToBorderThicknessConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is bool isToday && isToday ? new Thickness(2) : new Thickness(0);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts TimeSpan to formatted time string.
/// </summary>
public class TimeSpanToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is TimeSpan ts)
        {
            return DateTime.Today.Add(ts).ToString("h:mm tt");
        }
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string s && DateTime.TryParse(s, out var dt))
        {
            return dt.TimeOfDay;
        }
        return TimeSpan.FromHours(18);
    }
}

/// <summary>
/// Converts boolean to FontWeight (bold for today).
/// </summary>
public class BoolToFontWeightConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is bool isToday && isToday ? FontWeights.Bold : FontWeights.Normal;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts closed season status to background brush.
/// </summary>
public class ClosedSeasonToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var isInClosedSeason = value is bool b && b;
        return isInClosedSeason
            ? new SolidColorBrush(Color.FromArgb(30, 255, 193, 7))  // Semi-transparent yellow
            : Brushes.Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts FishingStatus to color brush.
/// </summary>
public class FishingStatusToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is FishingCalendar.Models.FishingStatus status)
        {
            return status switch
            {
                FishingCalendar.Models.FishingStatus.Allowed => new SolidColorBrush(Color.FromRgb(76, 175, 80)),      // Green
                FishingCalendar.Models.FishingStatus.ClosedSeason => new SolidColorBrush(Color.FromRgb(255, 193, 7)), // Yellow
                FishingCalendar.Models.FishingStatus.Protected => new SolidColorBrush(Color.FromRgb(244, 67, 54)),    // Red
                _ => Brushes.Gray
            };
        }
        return Brushes.Gray;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts count to visibility (visible if > 0).
/// </summary>
public class CountToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int count)
        {
            return count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts filter index to button appearance (Primary if selected, Secondary otherwise).
/// </summary>
public class FilterToAppearanceConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int currentIndex && parameter is string paramStr && int.TryParse(paramStr, out var targetIndex))
        {
            return currentIndex == targetIndex
                ? Wpf.Ui.Controls.ControlAppearance.Primary
                : Wpf.Ui.Controls.ControlAppearance.Secondary;
        }
        return Wpf.Ui.Controls.ControlAppearance.Secondary;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts weather icon string to appropriate color.
/// </summary>
public class WeatherIconToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string icon && !string.IsNullOrEmpty(icon))
        {
            // Sunce
            if (icon.StartsWith("☀")) return new SolidColorBrush(Color.FromRgb(255, 193, 7));
            // Sunce sa oblakom
            if (icon.StartsWith("🌤")) return new SolidColorBrush(Color.FromRgb(255, 213, 79));
            // Oblačno
            if (icon.StartsWith("⛅") || icon.StartsWith("☁")) return new SolidColorBrush(Color.FromRgb(176, 190, 197));
            // Magla
            if (icon.StartsWith("🌫")) return new SolidColorBrush(Color.FromRgb(144, 164, 174));
            // Rosulja
            if (icon.StartsWith("🌦")) return new SolidColorBrush(Color.FromRgb(79, 195, 247));
            // Kiša
            if (icon.StartsWith("🌧")) return new SolidColorBrush(Color.FromRgb(41, 182, 246));
            // Sneg
            if (icon.StartsWith("🌨")) return new SolidColorBrush(Color.FromRgb(129, 212, 250));
            // Pahulja
            if (icon.StartsWith("❄")) return new SolidColorBrush(Color.FromRgb(179, 229, 252));
            // Oluja
            if (icon.StartsWith("⛈")) return new SolidColorBrush(Color.FromRgb(84, 110, 122));
            // Munja
            if (icon.StartsWith("⚡")) return new SolidColorBrush(Color.FromRgb(255, 235, 59));
            // Termometar
            if (icon.StartsWith("🌡")) return new SolidColorBrush(Color.FromRgb(239, 83, 80));
        }
        return new SolidColorBrush(Color.FromRgb(158, 158, 158));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
