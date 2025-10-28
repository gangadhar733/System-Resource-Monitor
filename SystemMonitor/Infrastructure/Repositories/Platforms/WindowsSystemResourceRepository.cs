using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using SystemMonitor.Infrastructure.Repositories.Abstractions;

namespace SystemMonitor.Infrastructure.Repositories.Platforms;

/// <summary>
/// Windows-specific implementation for collecting system resource information.
/// </summary>
public class WindowsSystemResourceRepository : PlatformSystemResourceRepository
{
    private PerformanceCounter? _cpuCounter;

    // P/Invoke declarations for Windows API
    [DllImport("kernel32.dll")]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

    [StructLayout(LayoutKind.Sequential)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    public WindowsSystemResourceRepository(ILogger<WindowsSystemResourceRepository> logger) 
        : base(logger)
    {
        InitializeWindows();
    }

    private void InitializeWindows()
    {
        try
        {
            _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            Logger.LogInformation("Windows system resource repository initialized successfully");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to initialize Windows CPU performance counter");
            throw new InvalidOperationException("Failed to initialize Windows system monitoring components", ex);
        }
    }

    /// <summary>
    /// Gets CPU usage percentage using Windows Performance Counters.
    /// </summary>
    /// <returns>CPU usage percentage (0-100).</returns>
    protected override async Task<double> GetCpuUsageAsync()
    {
        try
        {
            if (_cpuCounter == null)
            {
                Logger.LogWarning("CPU counter not initialized, returning 0");
                return 0;
            }

            // First call returns 0, so we need to call it twice
            _cpuCounter.NextValue();
            await Task.Delay(100); // Small delay for accurate reading
            var cpuUsage = _cpuCounter.NextValue();
            
            return Math.Round(cpuUsage, 2);
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "Failed to get CPU usage from Windows Performance Counter, returning 0");
            return 0;
        }
    }

    /// <summary>
    /// Gets memory information using Windows API.
    /// </summary>
    /// <returns>Available and total memory in MB.</returns>
    protected override async Task<(double availableMB, double totalMB)> GetMemoryInfoAsync()
    {
        await Task.CompletedTask; // Make it async for consistency

        try
        {
            // Use Windows API for accurate memory information
            var memStatus = new MEMORYSTATUSEX
            {
                dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>()
            };

            if (GlobalMemoryStatusEx(ref memStatus))
            {
                var totalMemoryMB = memStatus.ullTotalPhys / (1024.0 * 1024.0);
                var availMemoryMB = memStatus.ullAvailPhys / (1024.0 * 1024.0);
                
                return (Math.Round(availMemoryMB, 2), Math.Round(totalMemoryMB, 2));
            }
            
            // Fallback to Performance Counter if Windows API fails
            return await GetMemoryInfoFallbackAsync();
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "Failed to get memory info from Windows API, trying fallback");
            return await GetMemoryInfoFallbackAsync();
        }
    }

    /// <summary>
    /// Fallback method for getting memory information using Performance Counters.
    /// </summary>
    /// <returns>Available and total memory in MB.</returns>
    private async Task<(double availableMB, double totalMB)> GetMemoryInfoFallbackAsync()
    {
        await Task.CompletedTask;

        try
        {
            using var availableMemoryCounter = new PerformanceCounter("Memory", "Available MBytes");
            using var totalMemoryCounter = new PerformanceCounter("Memory", "Committed Bytes");
            
            var availableMemoryMB = availableMemoryCounter.NextValue();
            var committedBytes = totalMemoryCounter.NextValue();
            
            // Estimate total memory based on committed + available
            var estimatedTotalMB = (committedBytes / (1024.0 * 1024.0)) + availableMemoryMB;
            
            return (Math.Round(availableMemoryMB, 2), Math.Round(estimatedTotalMB, 2));
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "Failed to get memory info from Performance Counters, returning default values");
            return (0, 0);
        }
    }

    /// <summary>
    /// Gets disk information using .NET DriveInfo (works cross-platform but with Windows-specific path logic).
    /// </summary>
    /// <returns>Available and total disk space in GB.</returns>
    protected override async Task<(double availableGB, double totalGB)> GetDiskInfoAsync()
    {
        await Task.CompletedTask; // Make it async for consistency

        try
        {
            // Get the system drive (usually C:\ on Windows)
            var systemDrive = Path.GetPathRoot(Environment.SystemDirectory) ?? "C:\\";
            var driveInfo = new DriveInfo(systemDrive);
            
            if (driveInfo.IsReady)
            {
                var availableGB = driveInfo.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0);
                var totalGB = driveInfo.TotalSize / (1024.0 * 1024.0 * 1024.0);
                
                Logger.LogDebug("Windows disk info - Drive: {Drive}, Available: {Available}GB, Total: {Total}GB", 
                    systemDrive, availableGB, totalGB);
                
                return (Math.Round(availableGB, 2), Math.Round(totalGB, 2));
            }
            
            Logger.LogWarning("System drive {Drive} is not ready", systemDrive);
            return (0, 0);
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "Failed to get Windows disk info, returning default values");
            return (0, 0);
        }
    }

    /// <summary>
    /// Cleanup Windows-specific resources.
    /// </summary>
    protected override async Task CleanupAsync()
    {
        await Task.CompletedTask;
        
        try
        {
            _cpuCounter?.Dispose();
            _cpuCounter = null;
            Logger.LogInformation("Windows system resource repository cleaned up successfully");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error during Windows repository cleanup");
        }
    }
}