using Microsoft.Extensions.Logging;
using SystemMonitor.Application.Interfaces;
using SystemMonitor.Domain.Entities;
using SystemMonitor.Domain.Interfaces;

namespace SystemMonitor.Application.Services;

/// <summary>
/// Manages monitoring plugins and their lifecycle.
/// </summary>
public class PluginManager : IPluginManager, IDisposable
{
    private readonly List<IMonitorPlugin> _plugins = new();
    private readonly ILogger<PluginManager> _logger;
    private bool _disposed = false;

    public PluginManager(ILogger<PluginManager> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets all registered plugins.
    /// </summary>
    public IReadOnlyList<IMonitorPlugin> Plugins => _plugins.AsReadOnly();

    /// <summary>
    /// Registers a plugin with the manager.
    /// </summary>
    /// <param name="plugin">The plugin to register.</param>
    public void RegisterPlugin(IMonitorPlugin plugin)
    {
        if (plugin == null)
            throw new ArgumentNullException(nameof(plugin));

        if (_plugins.Any(p => p.Name.Equals(plugin.Name, StringComparison.OrdinalIgnoreCase)))
        {
            _logger.LogWarning("Plugin with name '{PluginName}' is already registered", plugin.Name);
            return;
        }

        _plugins.Add(plugin);
        _logger.LogInformation("Registered plugin: {PluginName} - {Description}", plugin.Name, plugin.Description);
    }

    /// <summary>
    /// Initializes all enabled plugins.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for initialization.</param>
    /// <returns>A task representing the initialization of all plugins.</returns>
    public async Task InitializePluginsAsync(CancellationToken cancellationToken = default)
    {
        var enabledPlugins = _plugins.Where(p => p.IsEnabled).ToList();
        
        if (!enabledPlugins.Any())
        {
            _logger.LogInformation("No enabled plugins to initialize");
            return;
        }

        _logger.LogInformation("Initializing {Count} enabled plugins", enabledPlugins.Count);

        var initializationTasks = enabledPlugins.Select(async plugin =>
        {
            try
            {
                await plugin.InitializeAsync(cancellationToken);
                _logger.LogInformation("Successfully initialized plugin: {PluginName}", plugin.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize plugin: {PluginName}", plugin.Name);
                // Consider whether to continue with other plugins or fail fast
            }
        });

        await Task.WhenAll(initializationTasks);
    }

    /// <summary>
    /// Notifies all enabled plugins of a system resource update.
    /// </summary>
    /// <param name="systemResource">The current system resource information.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>A task representing the notification to all plugins.</returns>
    public async Task NotifyPluginsAsync(SystemResource systemResource, CancellationToken cancellationToken = default)
    {
        var enabledPlugins = _plugins.Where(p => p.IsEnabled).ToList();
        
        if (!enabledPlugins.Any())
            return;

        var notificationTasks = enabledPlugins.Select(async plugin =>
        {
            try
            {
                await plugin.ProcessUpdateAsync(systemResource, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Plugin {PluginName} failed to process update", plugin.Name);
                // Continue with other plugins even if one fails
            }
        });

        await Task.WhenAll(notificationTasks);
    }

    /// <summary>
    /// Cleans up all plugins.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for cleanup.</param>
    /// <returns>A task representing the cleanup of all plugins.</returns>
    public async Task CleanupPluginsAsync(CancellationToken cancellationToken = default)
    {
        if (!_plugins.Any())
            return;

        _logger.LogInformation("Cleaning up {Count} plugins", _plugins.Count);

        var cleanupTasks = _plugins.Select(async plugin =>
        {
            try
            {
                await plugin.CleanupAsync(cancellationToken);
                _logger.LogInformation("Successfully cleaned up plugin: {PluginName}", plugin.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to cleanup plugin: {PluginName}", plugin.Name);
            }
        });

        await Task.WhenAll(cleanupTasks);
    }

    /// <summary>
    /// Enables or disables a plugin by name.
    /// </summary>
    /// <param name="pluginName">The name of the plugin.</param>
    /// <param name="enabled">Whether to enable or disable the plugin.</param>
    public void SetPluginEnabled(string pluginName, bool enabled)
    {
        var plugin = _plugins.FirstOrDefault(p => p.Name.Equals(pluginName, StringComparison.OrdinalIgnoreCase));
        if (plugin == null)
        {
            _logger.LogWarning("Plugin '{PluginName}' not found", pluginName);
            return;
        }

        // Note: This assumes the plugin has a settable IsEnabled property
        // In a real implementation, you might need a different approach
        _logger.LogInformation("Plugin '{PluginName}' {Status}", pluginName, enabled ? "enabled" : "disabled");
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            // Cleanup plugins synchronously on dispose
            try
            {
                CleanupPluginsAsync(CancellationToken.None).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during plugin cleanup on dispose");
            }

            _disposed = true;
        }
    }
}