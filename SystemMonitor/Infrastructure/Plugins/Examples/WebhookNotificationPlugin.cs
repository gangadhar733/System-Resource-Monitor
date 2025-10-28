using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using SystemMonitor.Domain.Entities;
using SystemMonitor.Infrastructure.Plugins.Models;

namespace SystemMonitor.Infrastructure.Plugins.Examples;

/// <summary>
/// Example plugin that demonstrates webhook notifications for system events.
/// This shows how to extend the REST API pattern for specific use cases.
/// </summary>
public class WebhookNotificationPlugin : BaseMonitorPlugin
{
    private readonly HttpClient _httpClient;
    private readonly string _webhookUrl;
    private readonly double _alertThreshold;

    public WebhookNotificationPlugin(
        ILogger<WebhookNotificationPlugin> logger,
        HttpClient httpClient,
        string webhookUrl,
        double alertThreshold = 80.0) 
        : base(logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _webhookUrl = webhookUrl ?? throw new ArgumentNullException(nameof(webhookUrl));
        _alertThreshold = alertThreshold;
    }

    public override string Name => "WebhookNotificationPlugin";

    public override string Description => 
        $"Sends webhook notifications when system resources exceed {_alertThreshold}% threshold";

    protected override async Task OnProcessUpdateAsync(SystemResource systemResource, CancellationToken cancellationToken = default)
    {
        // Check if any resource exceeds the threshold
        var alerts = new List<string>();

        if (systemResource.CpuUsagePercentage > _alertThreshold)
        {
            alerts.Add($"CPU usage: {systemResource.CpuUsagePercentage:F1}%");
        }

        if (systemResource.MemoryUsagePercentage > _alertThreshold)
        {
            alerts.Add($"Memory usage: {systemResource.MemoryUsagePercentage:F1}%");
        }

        if (systemResource.DiskUsagePercentage > _alertThreshold)
        {
            alerts.Add($"Disk usage: {systemResource.DiskUsagePercentage:F1}%");
        }

        // Send webhook notification if there are alerts
        if (alerts.Any())
        {
            await SendWebhookNotificationAsync(systemResource, alerts, cancellationToken);
        }
    }

    private async Task SendWebhookNotificationAsync(SystemResource systemResource, List<string> alerts, CancellationToken cancellationToken)
    {
        try
        {
            var webhookPayload = new
            {
                timestamp = systemResource.Timestamp.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                alert_type = "resource_threshold_exceeded",
                threshold = _alertThreshold,
                alerts = alerts,
                system_data = new SystemResourceApiPayload
                {
                    Cpu = systemResource.CpuUsagePercentage,
                    RamUsed = systemResource.TotalMemoryMB - systemResource.AvailableMemoryMB,
                    DiskUsed = (systemResource.TotalDiskSpaceGB - systemResource.AvailableDiskSpaceGB) * 1024
                }
            };

            var jsonContent = JsonSerializer.Serialize(webhookPayload, new JsonSerializerOptions
            {
                WriteIndented = false,
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
            });

            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_webhookUrl, content, cancellationToken);

            response.EnsureSuccessStatusCode();

            Logger.LogInformation("Webhook notification sent for alerts: {Alerts}", string.Join(", ", alerts));
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to send webhook notification");
        }
    }
}