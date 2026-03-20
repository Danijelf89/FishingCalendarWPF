namespace FishingCalendar.Services.Interfaces;

/// <summary>
/// Service for showing Windows Toast notifications.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Shows a notification about tomorrow's fishing opportunities.
    /// </summary>
    void ShowFishingNotification(IEnumerable<string> fishNames, DateTime date);

    /// <summary>
    /// Shows a generic notification.
    /// </summary>
    void ShowNotification(string title, string message);

    /// <summary>
    /// Clears all notifications from the app.
    /// </summary>
    void ClearNotifications();
}
