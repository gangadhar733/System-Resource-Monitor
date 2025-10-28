namespace SystemMonitor.Domain.Entities;

/// <summary>
/// Domain entity representing system resource information.
/// </summary>
public class SystemResource
{
    public double CpuUsagePercentage { get; private set; }
    public double AvailableMemoryMB { get; private set; }
    public double TotalMemoryMB { get; private set; }
    public double AvailableDiskSpaceGB { get; private set; }
    public double TotalDiskSpaceGB { get; private set; }
    public DateTime Timestamp { get; private set; }

    public SystemResource(
        double cpuUsagePercentage,
        double availableMemoryMB,
        double totalMemoryMB,
        double availableDiskSpaceGB,
        double totalDiskSpaceGB)
    {
        CpuUsagePercentage = cpuUsagePercentage;
        AvailableMemoryMB = availableMemoryMB;
        TotalMemoryMB = totalMemoryMB;
        AvailableDiskSpaceGB = availableDiskSpaceGB;
        TotalDiskSpaceGB = totalDiskSpaceGB;
        Timestamp = DateTime.Now;
    }

    /// <summary>
    /// Memory usage percentage (0-100).
    /// </summary>
    public double MemoryUsagePercentage => TotalMemoryMB > 0 ? ((TotalMemoryMB - AvailableMemoryMB) / TotalMemoryMB) * 100 : 0;

    /// <summary>
    /// Disk usage percentage (0-100).
    /// </summary>
    public double DiskUsagePercentage => TotalDiskSpaceGB > 0 ? ((TotalDiskSpaceGB - AvailableDiskSpaceGB) / TotalDiskSpaceGB) * 100 : 0;
}