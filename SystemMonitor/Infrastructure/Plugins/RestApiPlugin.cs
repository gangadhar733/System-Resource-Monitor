using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using SystemMonitor.Domain.Entities;
using SystemMonitor.Infrastructure.Plugins.Configuration;
using SystemMonitor.Infrastructure.Plugins.Models;

namespace SystemMonitor.Infrastructure.Plugins;

/// <summary>
/// Plugin that posts system resource data to a REST API endpoint.
/// </summary>
public class RestApiPlugin : BaseMonitorPlugin, IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly RestApiPluginSettings _settings;
    private bool _disposed = false;

    public RestApiPlugin(
        ILogger<RestApiPlugin> logger, 
        HttpClient httpClient,
        RestApiPluginSettings settings) 
        : base(logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));

        ConfigureHttpClient();
    }

    /// <summary>
    /// Gets the unique name/identifier of the plugin.
    /// </summary>
    public override string Name => "RestApiPlugin";

    /// <summary>
    /// Gets a description of what the plugin does.
    /// </summary>
    public override string Description => 
        $"Posts system resource data to REST API endpoint: {_settings.ApiEndpointUrl}";

    /// <summary>
    /// Initializes the plugin by validating configuration and testing connectivity.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for initialization.</param>
    /// <returns>A task representing the initialization operation.</returns>
    protected override async Task OnInitializeAsync(CancellationToken cancellationToken = default)
    {
        // Validate configuration
        if (string.IsNullOrWhiteSpace(_settings.ApiEndpointUrl))
        {
            throw new InvalidOperationException("API endpoint URL is required for RestApiPlugin");
        }

        if (!Uri.TryCreate(_settings.ApiEndpointUrl, UriKind.Absolute, out var uri))
        {
            throw new InvalidOperationException($"Invalid API endpoint URL: {_settings.ApiEndpointUrl}");
        }

        Logger.LogInformation("RestApiPlugin initialized for endpoint: {Endpoint}", _settings.ApiEndpointUrl);

        // Optionally test connectivity during initialization
        if (_settings.EnableDetailedLogging)
        {
            Logger.LogInformation("API endpoint configured: {Endpoint}, Timeout: {Timeout}s, Retries: {Retries}", 
                _settings.ApiEndpointUrl, _settings.TimeoutSeconds, _settings.RetryAttempts);
        }
    }

    /// <summary>
    /// Processes system resource update by posting data to the REST API.
    /// </summary>
    /// <param name="systemResource">The current system resource information.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>A task representing the processing operation.</returns>
    protected override async Task OnProcessUpdateAsync(SystemResource systemResource, CancellationToken cancellationToken = default)
    {
        var payload = CreateApiPayload(systemResource);
        
        var attempt = 0;
        var maxAttempts = Math.Max(1, _settings.RetryAttempts);

        while (attempt < maxAttempts)
        {
            try
            {
                await PostToApiAsync(payload, cancellationToken);
                
                if (_settings.EnableDetailedLogging)
                {
                    Logger.LogDebug("Successfully posted system resource data to API (attempt {Attempt})", attempt + 1);
                }
                
                return; // Success, exit retry loop
            }
            catch (Exception ex) when (attempt < maxAttempts - 1)
            {
                attempt++;
                Logger.LogWarning(ex, "Failed to post to API (attempt {Attempt}/{MaxAttempts}). Retrying in {Delay}ms...", 
                    attempt, maxAttempts, _settings.RetryDelayMs);

                if (_settings.RetryDelayMs > 0)
                {
                    await Task.Delay(_settings.RetryDelayMs, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                attempt++;
                Logger.LogError(ex, "Failed to post to API after {Attempts} attempts", maxAttempts);
                throw;
            }
        }
    }

    /// <summary>
    /// Cleans up the plugin by logging shutdown information.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for cleanup.</param>
    /// <returns>A task representing the cleanup operation.</returns>
    protected override async Task OnCleanupAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("RestApiPlugin shutting down. API endpoint was: {Endpoint}", _settings.ApiEndpointUrl);
        await Task.CompletedTask;
    }

    /// <summary>
    /// Configures the HTTP client with settings from configuration.
    /// </summary>
    private void ConfigureHttpClient()
    {
        _httpClient.Timeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds);
        
        // Set default headers
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        // Add API key header if provided
        if (!string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            _httpClient.DefaultRequestHeaders.Add("X-API-Key", _settings.ApiKey);
        }

        // Add user agent
        _httpClient.DefaultRequestHeaders.UserAgent.Clear();
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("SystemMonitor-RestApiPlugin/1.0");
    }

    /// <summary>
    /// Creates the API payload from system resource data.
    /// </summary>
    /// <param name="systemResource">The system resource data.</param>
    /// <returns>The API payload object.</returns>
    private SystemResourceApiPayload CreateApiPayload(SystemResource systemResource)
    {
        // Convert disk space from GB to MB as requested
        var diskUsedMB = (systemResource.TotalDiskSpaceGB - systemResource.AvailableDiskSpaceGB) * 1024;
        var ramUsedMB = systemResource.TotalMemoryMB - systemResource.AvailableMemoryMB;

        return new SystemResourceApiPayload
        {
            Cpu = Math.Round(systemResource.CpuUsagePercentage, 2),
            RamUsed = Math.Round(ramUsedMB, 2),
            DiskUsed = Math.Round(diskUsedMB, 2)
        };
    }

    /// <summary>
    /// Posts the payload to the configured API endpoint.
    /// </summary>
    /// <param name="payload">The payload to post.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>A task representing the HTTP POST operation.</returns>
    private async Task PostToApiAsync(SystemResourceApiPayload payload, CancellationToken cancellationToken)
    {
        var jsonContent = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            WriteIndented = false,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        });

        if (_settings.EnableDetailedLogging)
        {
            Logger.LogDebug("Posting to API: {Endpoint}", _settings.ApiEndpointUrl);
            Logger.LogDebug("Payload: {Json}", jsonContent);
        }

        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        try
        {
            var response = await _httpClient.PostAsync(_settings.ApiEndpointUrl, content, cancellationToken);

            if (_settings.EnableDetailedLogging)
            {
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                Logger.LogDebug("API Response: {StatusCode} - {Content}", response.StatusCode, responseContent);
            }

            response.EnsureSuccessStatusCode();
            Logger.LogInformation("Successfully posted data to API endpoint");
        }
        catch (HttpRequestException ex)
        {
            Logger.LogWarning("API endpoint not reachable: {Message}. This is normal if no server is running on {Endpoint}", 
                ex.Message, _settings.ApiEndpointUrl);
            throw;
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            Logger.LogWarning("API request timed out after {Timeout} seconds", _settings.TimeoutSeconds);
            throw;
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            // HttpClient is injected, so we don't dispose it here
            // The DI container will handle its lifecycle
            _disposed = true;
        }
    }
}