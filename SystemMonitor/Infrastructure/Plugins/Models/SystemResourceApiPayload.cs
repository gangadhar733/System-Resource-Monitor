using System.Text.Json.Serialization;

namespace SystemMonitor.Infrastructure.Plugins.Models;

/// <summary>
/// Data transfer object for system resource data sent to REST API endpoints.
/// </summary>
public class SystemResourceApiPayload
{
    /// <summary>
    /// CPU usage percentage.
    /// </summary>
    [JsonPropertyName("cpu")]
    public double Cpu { get; set; }

    /// <summary>
    /// RAM used in megabytes.
    /// </summary>
    [JsonPropertyName("ram_used")]
    public double RamUsed { get; set; }

    /// <summary>
    /// Disk used in megabytes.
    /// </summary>
    [JsonPropertyName("disk_used")]
    public double DiskUsed { get; set; }
}