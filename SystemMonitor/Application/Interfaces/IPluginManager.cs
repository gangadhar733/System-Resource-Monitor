using SystemMonitor.Domain.Entities;
using SystemMonitor.Domain.Interfaces;

namespace SystemMonitor.Application.Interfaces;

/// <summary>
/// Interface for managing monitoring plugins.
/// </summary>
public interface IPluginManager
{
    /// <summary>
    /// Gets all registered plugins.
    /// </summary>
    IReadOnlyList<IMonitorPlugin> Plugins { get; }

    /// <summary>
    /// Registers a plugin with the manager.
    /// </summary>
    /// <param name="plugin">The plugin to register.</param>
    void RegisterPlugin(IMonitorPlugin plugin);

    /// <summary>
    /// Initializes all enabled plugins.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for initialization.</param>
    /// <returns>A task representing the initialization of all plugins.</returns>
    Task InitializePluginsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Notifies all enabled plugins of a system resource update.
    /// </summary>
    /// <param name="systemResource">The current system resource information.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>A task representing the notification to all plugins.</returns>
    Task NotifyPluginsAsync(SystemResource systemResource, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cleans up all plugins.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for cleanup.</param>
    /// <returns>A task representing the cleanup of all plugins.</returns>
    Task CleanupPluginsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Enables or disables a plugin by name.
    /// </summary>
    /// <param name="pluginName">The name of the plugin.</param>
    /// <param name="enabled">Whether to enable or disable the plugin.</param>
    void SetPluginEnabled(string pluginName, bool enabled);
}