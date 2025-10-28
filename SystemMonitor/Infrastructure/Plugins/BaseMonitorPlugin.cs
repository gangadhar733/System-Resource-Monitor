using Microsoft.Extensions.Logging;
using SystemMonitor.Domain.Entities;
using SystemMonitor.Domain.Interfaces;

namespace SystemMonitor.Infrastructure.Plugins;

/// <summary>
/// Base class for monitoring plugins providing common functionality.
/// </summary>
public abstract class BaseMonitorPlugin : IMonitorPlugin
{
    protected readonly ILogger Logger;
    private bool _isEnabled = true;

    protected BaseMonitorPlugin(ILogger logger)
    {
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets the unique name/identifier of the plugin.
    /// </summary>
    public abstract string Name { get; }

    /// <summary>
    /// Gets a description of what the plugin does.
    /// </summary>
    public abstract string Description { get; }

    /// <summary>
    /// Gets whether the plugin is currently enabled.
    /// </summary>
    public virtual bool IsEnabled 
    { 
        get => _isEnabled; 
        protected set => _isEnabled = value; 
    }

    /// <summary>
    /// Initializes the plugin. Called once when the monitoring service starts.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for initialization.</param>
    /// <returns>A task representing the initialization operation.</returns>
    public virtual async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Initializing plugin: {PluginName}", Name);
        
        try
        {
            await OnInitializeAsync(cancellationToken);
            Logger.LogInformation("Plugin {PluginName} initialized successfully", Name);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to initialize plugin: {PluginName}", Name);
            throw;
        }
    }

    /// <summary>
    /// Processes a system resource update. Called each time new monitoring data is available.
    /// </summary>
    /// <param name="systemResource">The current system resource information.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>A task representing the processing operation.</returns>
    public virtual async Task ProcessUpdateAsync(SystemResource systemResource, CancellationToken cancellationToken = default)
    {
        if (!IsEnabled)
            return;

        try
        {
            await OnProcessUpdateAsync(systemResource, cancellationToken);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Plugin {PluginName} failed to process update", Name);
            throw;
        }
    }

    /// <summary>
    /// Cleans up plugin resources. Called when monitoring stops or the plugin is disabled.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for cleanup.</param>
    /// <returns>A task representing the cleanup operation.</returns>
    public virtual async Task CleanupAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Cleaning up plugin: {PluginName}", Name);
        
        try
        {
            await OnCleanupAsync(cancellationToken);
            Logger.LogInformation("Plugin {PluginName} cleaned up successfully", Name);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to cleanup plugin: {PluginName}", Name);
            throw;
        }
    }

    /// <summary>
    /// Override this method to implement plugin-specific initialization logic.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for initialization.</param>
    /// <returns>A task representing the initialization operation.</returns>
    protected virtual Task OnInitializeAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// Override this method to implement plugin-specific update processing logic.
    /// </summary>
    /// <param name="systemResource">The current system resource information.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>A task representing the processing operation.</returns>
    protected abstract Task OnProcessUpdateAsync(SystemResource systemResource, CancellationToken cancellationToken = default);

    /// <summary>
    /// Override this method to implement plugin-specific cleanup logic.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for cleanup.</param>
    /// <returns>A task representing the cleanup operation.</returns>
    protected virtual Task OnCleanupAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}