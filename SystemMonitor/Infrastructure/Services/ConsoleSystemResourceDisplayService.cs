using SystemMonitor.Application.Interfaces;
using SystemMonitor.Domain.Entities;

namespace SystemMonitor.Infrastructure.Services;

/// <summary>
/// Console-based implementation for displaying system resource information.
/// </summary>
public class ConsoleSystemResourceDisplayService : ISystemResourceDisplayService
{
    /// <summary>
    /// Displays system resource information to the console.
    /// </summary>
    /// <param name="systemResource">The system resource data to display.</param>
    public void Display(SystemResource systemResource)
    {
        Console.WriteLine("====================================");
        Console.WriteLine($"[{systemResource.Timestamp:yyyy-MM-dd HH:mm:ss}] SYSTEM RESOURCE MONITOR");
        Console.WriteLine("====================================");
        
        // CPU Information
        Console.WriteLine($" CPU Usage: {systemResource.CpuUsagePercentage:F2}%");
        
        // Memory Information 
        Console.WriteLine($" Memory Usage: {systemResource.MemoryUsagePercentage:F2}% | Used: {systemResource.TotalMemoryMB - systemResource.AvailableMemoryMB:F2} MB | Total: {systemResource.TotalMemoryMB:F2} MB");
        
        // Disk Information
        Console.WriteLine($" Disk Usage: {systemResource.DiskUsagePercentage:F2}% | Used: {systemResource.TotalDiskSpaceGB - systemResource.AvailableDiskSpaceGB:F2} GB | Total: {systemResource.TotalDiskSpaceGB:F2} GB");
        Console.WriteLine();
    }
}