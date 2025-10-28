using System.Text.Json;
using Microsoft.Extensions.Logging;
using SystemMonitor.Domain.Entities;
using SystemMonitor.Infrastructure.Plugins;

namespace SystemMonitor.Infrastructure.Plugins;

/// <summary>
/// Plugin that logs system resource information to a local file.
/// </summary>
public class FileLoggingPlugin : BaseMonitorPlugin, IDisposable
{
    private readonly string _logFilePath;
    private readonly object _fileLock = new();
    private bool _disposed = false;

    public FileLoggingPlugin(ILogger<FileLoggingPlugin> logger, string? logFilePath = null) 
        : base(logger)
    {
        _logFilePath = logFilePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SystemMonitor",
            "Logs",
            $"system-monitor-{DateTime.Now:yyyy-MM-dd}.log");
    }

    /// <summary>
    /// Gets the unique name/identifier of the plugin.
    /// </summary>
    public override string Name => "FileLoggingPlugin";

    /// <summary>
    /// Gets a description of what the plugin does.
    /// </summary>
    public override string Description => $"Logs system resource information to file: {_logFilePath}";

    /// <summary>
    /// Initializes the plugin by ensuring the log directory exists.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for initialization.</param>
    /// <returns>A task representing the initialization operation.</returns>
    protected override async Task OnInitializeAsync(CancellationToken cancellationToken = default)
    {
        await Task.Run(() =>
        {
            // Ensure the directory exists
            var directory = Path.GetDirectoryName(_logFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                Logger.LogInformation("Created log directory: {Directory}", directory);
            }

            // Write initialization header
            var initMessage = new
            {
                Timestamp = DateTime.Now,
                Message = "System Monitor File Logging Plugin Initialized",
                LogFilePath = _logFilePath
            };

            WriteToFile(JsonSerializer.Serialize(initMessage, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            }));

        }, cancellationToken);
    }

    /// <summary>
    /// Processes system resource update by writing it to the log file.
    /// </summary>
    /// <param name="systemResource">The current system resource information.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>A task representing the processing operation.</returns>
    protected override async Task OnProcessUpdateAsync(SystemResource systemResource, CancellationToken cancellationToken = default)
    {
        await Task.Run(() =>
        {
            var logEntry = new
            {
                Timestamp = systemResource.Timestamp,
                CpuUsagePercentage = systemResource.CpuUsagePercentage,
                MemoryUsagePercentage = systemResource.MemoryUsagePercentage,
                MemoryUsed = systemResource.TotalMemoryMB - systemResource.AvailableMemoryMB,
                MemoryTotal = systemResource.TotalMemoryMB,
                DiskUsagePercentage = systemResource.DiskUsagePercentage,
                DiskUsed = systemResource.TotalDiskSpaceGB - systemResource.AvailableDiskSpaceGB,
                DiskTotal = systemResource.TotalDiskSpaceGB
            };

            var jsonLine = JsonSerializer.Serialize(logEntry);
            WriteToFile(jsonLine);

            Logger.LogDebug("Logged system resource data to file");

        }, cancellationToken);
    }

	/// <summary>
	/// Processes average system resource data by writing it to the log file.
	/// </summary>
	/// <param name="systemResourceAverage"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	public async Task ProcessAverageAsync(SystemResourceAverage systemResourceAverage, CancellationToken cancellationToken = default)
	{
		await Task.Run(() =>
		{
			var logEntry = new
			{
				Timestamp = DateTime.Now,
				AverageCpuUsagePercentage = systemResourceAverage.AverageCpuUsagePercentage,
				AverageMemoryUsagePercentage = systemResourceAverage.AverageMemoryUsageMB,
				AverageDiskUsagePercentage = systemResourceAverage.AverageDiskUsageGB,
			};
			var jsonLine = JsonSerializer.Serialize(logEntry);
			WriteToFile(jsonLine);
            Console.WriteLine("Logged average system resource data to file");
			Logger.LogDebug("Logged average system resource data to file");
		}, cancellationToken);
	}

	/// <summary>
	/// Cleans up the plugin by writing a shutdown message.
	/// </summary>
	/// <param name="cancellationToken">Cancellation token for cleanup.</param>
	/// <returns>A task representing the cleanup operation.</returns>
	protected override async Task OnCleanupAsync(CancellationToken cancellationToken = default)
    {
        await Task.Run(() =>
        {
            var shutdownMessage = new
            {
                Timestamp = DateTime.Now,
                Message = "System Monitor File Logging Plugin Shutdown"
            };

            WriteToFile(JsonSerializer.Serialize(shutdownMessage, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            }));

        }, cancellationToken);
    }

    /// <summary>
    /// Thread-safe method to write content to the log file.
    /// </summary>
    /// <param name="content">The content to write to the file.</param>
    private void WriteToFile(string content)
    {
        try
        {
            lock (_fileLock)
            {
                File.AppendAllText(_logFilePath, content + Environment.NewLine);
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to write to log file: {LogFilePath}", _logFilePath);
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            try
            {
                // Write final message
                var finalMessage = new
                {
                    Timestamp = DateTime.Now,
                    Message = "File Logging Plugin Disposed"
                };

                WriteToFile(JsonSerializer.Serialize(finalMessage, new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                }));
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error writing final message during dispose");
            }

            _disposed = true;
        }
    }
}