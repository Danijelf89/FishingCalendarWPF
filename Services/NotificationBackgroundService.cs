using FishingCalendar.Services.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FishingCalendar.Services;

/// <summary>
/// Background service that checks for fishing opportunities and sends notifications.
/// </summary>
public class NotificationBackgroundService : BackgroundService
{
    private readonly ILogger<NotificationBackgroundService> _logger;
    private readonly ISettingsService _settingsService;
    private readonly IDataService _dataService;
    private readonly INotificationService _notificationService;
    private DateTime _lastNotificationDate = DateTime.MinValue;

    public NotificationBackgroundService(
        ILogger<NotificationBackgroundService> logger,
        ISettingsService settingsService,
        IDataService dataService,
        INotificationService notificationService)
    {
        _logger = logger;
        _settingsService = settingsService;
        _dataService = dataService;
        _notificationService = notificationService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Notification background service started");

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckAndNotifyAsync();
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(ex, "Error in notification check");
                }

                // Check every minute
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when the service is stopping
        }

        _logger.LogInformation("Notification background service stopped");
    }

    private async Task CheckAndNotifyAsync()
    {
        var settings = _settingsService.Settings;

        // Skip if notifications are disabled
        if (!settings.NotificationsEnabled)
        {
            return;
        }

        var now = DateTime.Now;
        var notificationTime = settings.NotificationTime;

        // Check if current time matches notification time (within a 1-minute window)
        var currentTimeOfDay = now.TimeOfDay;
        var isNotificationTime = currentTimeOfDay >= notificationTime &&
                                  currentTimeOfDay < notificationTime.Add(TimeSpan.FromMinutes(1));

        // Only send one notification per day
        if (!isNotificationTime || _lastNotificationDate.Date == now.Date)
        {
            return;
        }

        _logger.LogInformation("Checking for fishing opportunities");

        // Load data if not cached
        if (_dataService.CachedData == null)
        {
            await _dataService.LoadDataAsync();
        }

        // Get tomorrow's fish
        var tomorrow = DateTime.Today.AddDays(1);
        var tomorrowFish = _dataService.GetFishForDate(tomorrow);

        if (tomorrowFish.Count == 0)
        {
            _logger.LogInformation("No fish data for tomorrow");
            return;
        }

        // Check if any favorite fish are available
        var selectedFish = settings.SelectedFish;
        var matchingFish = tomorrowFish
            .Where(f => selectedFish.Count == 0 || selectedFish.Contains(f, StringComparer.OrdinalIgnoreCase))
            .ToList();

        if (matchingFish.Count > 0)
        {
            _notificationService.ShowFishingNotification(matchingFish, tomorrow);
            _lastNotificationDate = now.Date;
            _logger.LogInformation("Sent notification for {Count} fish", matchingFish.Count);
        }
    }
}
