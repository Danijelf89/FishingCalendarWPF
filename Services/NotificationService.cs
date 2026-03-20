using System.Globalization;
using FishingCalendar.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Toolkit.Uwp.Notifications;

namespace FishingCalendar.Services;

/// <summary>
/// Handles Windows Toast notifications.
/// </summary>
public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;
    private static readonly CultureInfo SerbianCulture = new("sr-Latn-RS");

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public void ShowFishingNotification(IEnumerable<string> fishNames, DateTime date)
    {
        var fishList = fishNames.ToList();
        if (fishList.Count == 0) return;

        try
        {
            var fishText = string.Join(", ", fishList);
            var dateText = date.Date == DateTime.Today.AddDays(1)
                ? "Sutra"
                : date.ToString("d. MMMM", SerbianCulture);

            var builder = new ToastContentBuilder()
                .AddArgument("action", "viewCalendar")
                .AddArgument("date", date.ToString("yyyy-MM-dd"))
                .AddText($"{dateText} je odličan dan za ribolov!")
                .AddText($"Dobro se love: {fishText}")
                .AddAttributionText("Ribolovni Kalendar");

            builder.Show();

            _logger.LogInformation("Showed fishing notification for {Date} with {Count} fish", date, fishList.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to show fishing notification");
        }
    }

    public void ShowNotification(string title, string message)
    {
        try
        {
            var builder = new ToastContentBuilder()
                .AddText(title)
                .AddText(message)
                .AddAttributionText("Ribolovni Kalendar");

            builder.Show();

            _logger.LogInformation("Showed notification: {Title}", title);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to show notification");
        }
    }

    public void ClearNotifications()
    {
        try
        {
            ToastNotificationManagerCompat.History.Clear();
            _logger.LogInformation("Cleared all notifications");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to clear notifications");
        }
    }
}
