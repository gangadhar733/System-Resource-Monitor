using Microsoft.Extensions.Logging;
using SystemMonitor.Application.Interfaces;
using SystemMonitor.Domain.Entities;
using SystemMonitor.Domain.Interfaces;

namespace SystemMonitor.Application.Services;

/// <summary>
/// Application service for managing system monitoring operations.
/// </summary>
public class SystemMonitorAppService : ISystemMonitorAppService, IDisposable
{
    private readonly ISystemResourceRepository _systemResourceRepository;
    private readonly ISystemResourceDisplayService _displayService;
    private readonly IPluginManager _pluginManager;
    private readonly ILogger<SystemMonitorAppService> _logger;
    private bool _disposed = false;

    public SystemMonitorAppService(
        ISystemResourceRepository systemResourceRepository,
        ISystemResourceDisplayService displayService,
        IPluginManager pluginManager,
        ILogger<SystemMonitorAppService> logger)
    {
        _systemResourceRepository = systemResourceRepository ?? throw new ArgumentNullException(nameof(systemResourceRepository));
        _displayService = displayService ?? throw new ArgumentNullException(nameof(displayService));
        _pluginManager = pluginManager ?? throw new ArgumentNullException(nameof(pluginManager));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Retrieves current system resource information.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation containing system resource info.</returns>
    public async Task<SystemResource> GetSystemResourceAsync()
    {
        try
        {
            return await _systemResourceRepository.GetCurrentSystemResourceAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while collecting system resource information");
            throw;
        }
    }

    /// <summary>
    /// Starts monitoring system resources with the specified interval.
    /// </summary>
    /// <param name="interval">The monitoring interval.</param>
    /// <param name="cancellationToken">Cancellation token to stop monitoring.</param>
    /// <returns>A task that represents the monitoring operation.</returns>
    public async Task StartMonitoringAsync(TimeSpan interval, CancellationToken cancellationToken)
    {
        if (interval <= TimeSpan.Zero)
            throw new ArgumentException("Interval must be greater than zero", nameof(interval));

        // Initialize plugins silently
        await _pluginManager.InitializePluginsAsync(cancellationToken);

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var systemResource = await GetSystemResourceAsync();
                
                // Display the information
                _displayService.Display(systemResource);
                
                // Notify all plugins silently
                await _pluginManager.NotifyPluginsAsync(systemResource, cancellationToken);
                
                await Task.Delay(interval, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // Silent shutdown
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during system monitoring");
            throw;
        }
        finally
        {
            // Cleanup plugins silently
            await _pluginManager.CleanupPluginsAsync(cancellationToken);
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            try
            {
                _pluginManager.CleanupPluginsAsync(CancellationToken.None).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during plugin cleanup on dispose");
            }

            if (_pluginManager is IDisposable disposablePluginManager)
            {
                disposablePluginManager.Dispose();
            }

            _disposed = true;
        }
    }
}