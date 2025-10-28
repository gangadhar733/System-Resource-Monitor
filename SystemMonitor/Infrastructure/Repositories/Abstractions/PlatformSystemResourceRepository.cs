using Microsoft.Extensions.Logging;
using SystemMonitor.Domain.Entities;
using SystemMonitor.Domain.Interfaces;

namespace SystemMonitor.Infrastructure.Repositories.Abstractions;

/// <summary>
/// Abstract base class for platform-specific system resource repositories.
/// </summary>
public abstract class PlatformSystemResourceRepository : ISystemResourceRepository, IDisposable
{
    protected readonly ILogger Logger;
    private bool _disposed = false;

    protected PlatformSystemResourceRepository(ILogger logger)
    {
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Retrieves current system resource information.
    /// </summary>
    /// <returns>Current system resource data.</returns>
    public async Task<SystemResource> GetCurrentSystemResourceAsync()
    {
        try
        {
            var cpuUsage = await GetCpuUsageAsync();
            var memoryInfo = await GetMemoryInfoAsync();
            var diskInfo = await GetDiskInfoAsync();

            return new SystemResource(
                cpuUsage,
                memoryInfo.availableMB,
                memoryInfo.totalMB,
                diskInfo.availableGB,
                diskInfo.totalGB);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to get system resource information");
            throw;
        }
    }

    /// <summary>
    /// Gets CPU usage percentage for the current platform.
    /// </summary>
    /// <returns>CPU usage percentage (0-100).</returns>
    protected abstract Task<double> GetCpuUsageAsync();

    /// <summary>
    /// Gets memory information for the current platform.
    /// </summary>
    /// <returns>Available and total memory in MB.</returns>
    protected abstract Task<(double availableMB, double totalMB)> GetMemoryInfoAsync();

    /// <summary>
    /// Gets disk information for the current platform.
    /// </summary>
    /// <returns>Available and total disk space in GB.</returns>
    protected abstract Task<(double availableGB, double totalGB)> GetDiskInfoAsync();

    /// <summary>
    /// Platform-specific initialization.
    /// </summary>
    protected virtual Task InitializeAsync()
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// Platform-specific cleanup.
    /// </summary>
    protected virtual Task CleanupAsync()
    {
        return Task.CompletedTask;
    }

    public virtual void Dispose()
    {
        if (!_disposed)
        {
            try
            {
                CleanupAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error during cleanup");
            }

            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}