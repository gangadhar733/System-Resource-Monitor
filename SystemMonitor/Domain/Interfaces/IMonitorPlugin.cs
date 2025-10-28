using SystemMonitor.Domain.Entities;

namespace SystemMonitor.Domain.Interfaces;

/// <summary>
/// Interface for monitoring plugins that can respond to system resource updates.
/// </summary>
public interface IMonitorPlugin
{
    /// <summary>
    /// Gets the unique name/identifier of the plugin.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets a description of what the plugin does.
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Gets whether the plugin is currently enabled.
    /// </summary>
    bool IsEnabled { get; }

    /// <summary>
    /// Initializes the plugin. Called once when the monitoring service starts.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for initialization.</param>
    /// <returns>A task representing the initialization operation.</returns>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Processes a system resource update. Called each time new monitoring data is available.
    /// </summary>
    /// <param name="systemResource">The current system resource information.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>A task representing the processing operation.</returns>
    Task ProcessUpdateAsync(SystemResource systemResource, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cleans up plugin resources. Called when monitoring stops or the plugin is disabled.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for cleanup.</param>
    /// <returns>A task representing the cleanup operation.</returns>
    Task CleanupAsync(CancellationToken cancellationToken = default);
}