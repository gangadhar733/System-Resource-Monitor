namespace SystemMonitor.Infrastructure.Plugins.Configuration;

/// <summary>
/// Configuration settings for REST API plugins.
/// </summary>
public class RestApiPluginSettings
{
    /// <summary>
    /// The REST API endpoint URL where system resource data will be posted.
    /// </summary>
    public string ApiEndpointUrl { get; set; } = string.Empty;

    /// <summary>
    /// Optional API key for authentication.
    /// </summary>
    public string? ApiKey { get; set; }

    /// <summary>
    /// HTTP timeout in seconds for API requests.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Number of retry attempts for failed requests.
    /// </summary>
    public int RetryAttempts { get; set; } = 3;

    /// <summary>
    /// Delay between retry attempts in milliseconds.
    /// </summary>
    public int RetryDelayMs { get; set; } = 1000;

    /// <summary>
    /// Whether to enable detailed logging of HTTP requests/responses.
    /// </summary>
    public bool EnableDetailedLogging { get; set; } = false;
}