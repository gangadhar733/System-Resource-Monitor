using SystemMonitor.Domain.Entities;

namespace SystemMonitor.Application.Interfaces;

/// <summary>
/// Application service interface for system monitoring operations.
/// </summary>
public interface ISystemMonitorAppService
{
    /// <summary>
    /// Retrieves current system resource information.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation containing system resource info.</returns>
    Task<SystemResource> GetSystemResourceAsync();

    /// <summary>
    /// Starts monitoring system resources with the specified interval.
    /// </summary>
    /// <param name="interval">The monitoring interval.</param>
    /// <param name="cancellationToken">Cancellation token to stop monitoring.</param>
    /// <returns>A task that represents the monitoring operation.</returns>
    Task StartMonitoringAsync(TimeSpan interval, CancellationToken cancellationToken);
}