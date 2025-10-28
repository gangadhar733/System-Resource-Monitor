# SystemMonitor Plugin Architecture

## Overview

The SystemMonitor application implements a flexible plugin architecture that allows creating custom plugins that respond to system monitoring updates. This architecture follows the Open/Closed Principle, making the system extensible without modifying existing code.

## Architecture Components

### Core Interfaces

#### `IMonitorPlugin`
The main interface that all plugins must implement:
- `Name` - Unique identifier for the plugin
- `Description` - Human-readable description of plugin functionality
- `IsEnabled` - Whether the plugin is currently active
- `InitializeAsync()` - Called once when monitoring starts
- `ProcessUpdateAsync()` - Called with each system resource update
- `CleanupAsync()` - Called when monitoring stops

#### `IPluginManager`
Manages the lifecycle and execution of all registered plugins:
- Registers plugins
- Initializes enabled plugins
- Notifies plugins of updates
- Handles plugin cleanup

### Base Classes

#### `BaseMonitorPlugin`
Abstract base class that provides common functionality:
- Logging infrastructure
- Error handling
- Template method pattern for plugin lifecycle
- Enabled/disabled state management

## Creating Custom Plugins

### Step 1: Inherit from BaseMonitorPlugin

```csharp
public class MyCustomPlugin : BaseMonitorPlugin
{
    public MyCustomPlugin(ILogger<MyCustomPlugin> logger) : base(logger)
    {
    }

    public override string Name => "MyCustomPlugin";
    public override string Description => "Description of what my plugin does";

    protected override async Task OnProcessUpdateAsync(SystemResource systemResource, CancellationToken cancellationToken = default)
    {
        // Your plugin logic here
        Logger.LogInformation("Processing update: CPU {Cpu}%", systemResource.CpuUsagePercentage);
    }
}
```

### Step 2: Register Your Plugin

Add your plugin registration in `Program.cs`:

```csharp
private static void RegisterPlugins(IServiceProvider services)
{
    var pluginManager = services.GetRequiredService<IPluginManager>();
    var loggerFactory = services.GetRequiredService<ILoggerFactory>();

    // Register your custom plugin
    var myPlugin = new MyCustomPlugin(loggerFactory.CreateLogger<MyCustomPlugin>());
    pluginManager.RegisterPlugin(myPlugin);
}
```

## Built-in Plugins

### FileLoggingPlugin
- **Purpose**: Logs all system resource data to a JSON file
- **Location**: `%LocalAppData%\SystemMonitor\Logs\system-monitor-{date}.log`
- **Format**: JSON lines with timestamp and resource data
- **Features**: Thread-safe file writing, automatic directory creation

### RestApiPlugin
- **Purpose**: Posts system resource data to a configurable REST API endpoint
- **Configuration**: Configured via `appsettings.json` under the `RestApiPlugin` section
- **Payload Format**: `{"cpu":<cpu_percent>, "ram_used": <ram_in_mb>, "disk_used":<disk_used_in_mb>}`
- **Features**: Configurable retry logic, timeout handling, API key authentication, detailed logging

#### Configuration Example
```json
{
  "RestApiPlugin": {
    "ApiEndpointUrl": "https://api.example.com/monitoring/system-resources",
    "ApiKey": "your-api-key-here",
    "TimeoutSeconds": 30,
    "RetryAttempts": 3,
    "RetryDelayMs": 1000,
    "EnableDetailedLogging": false
  }
}
```

### Example Plugins

#### AlertThresholdPlugin
- **Purpose**: Monitors thresholds and logs warnings when exceeded
- **Configuration**: Customizable CPU, memory, and disk thresholds
- **Usage**: Demonstrates conditional processing based on resource values

#### StatisticsPlugin
- **Purpose**: Calculates running statistics over recent readings
- **Features**: Maintains sliding window of readings, reports averages and maximums
- **Usage**: Shows how plugins can maintain state between updates

#### WebhookNotificationPlugin
- **Purpose**: Sends webhook notifications when resource thresholds are exceeded
- **Features**: Conditional alerting, structured webhook payloads
- **Usage**: Demonstrates event-driven notifications based on system state

## Plugin Lifecycle

1. **Registration**: Plugins are registered with the PluginManager during application startup
2. **Initialization**: When monitoring starts, all enabled plugins have their `InitializeAsync()` method called
3. **Processing**: For each monitoring update, all enabled plugins receive `ProcessUpdateAsync()` calls
4. **Cleanup**: When monitoring stops, all plugins have their `CleanupAsync()` method called

## Configuration System

The application uses ASP.NET Core's configuration system with JSON files:

- **appsettings.json**: Default configuration
- **appsettings.Development.json**: Development-specific overrides
- **Environment Variables**: Can override any configuration value
- **Command Line Arguments**: Highest priority configuration source

### Configuration Binding
Plugins can use strongly-typed configuration through the options pattern:

```csharp
services.Configure<MyPluginSettings>(
    context.Configuration.GetSection("MyPlugin"));
```

## Error Handling

- Plugin errors are isolated and logged but don't stop other plugins or the monitoring process
- Failed plugin initialization is logged but allows other plugins to continue
- Runtime plugin errors are caught and logged with plugin identification
- REST API plugin includes retry logic with exponential backoff for transient failures

## HTTP Client Integration

The REST API plugin demonstrates integration with .NET's HTTP client factory:

- Automatic connection pooling and lifecycle management
- Configurable timeouts and retry policies
- Support for authentication headers
- Proper disposal and resource management

## Threading Considerations

- All plugins are called sequentially, not in parallel
- Plugin implementations should be thread-safe if they maintain state
- The FileLoggingPlugin demonstrates thread-safe file writing patterns
- HTTP operations are naturally async and don't block the monitoring thread

## Extensibility Examples

The plugin architecture supports various extension scenarios:

### Data Export Plugins
- **Database logging plugins**: Store data in SQL Server, PostgreSQL, etc.
- **Cloud storage plugins**: Upload to Azure Blob, AWS S3, etc.
- **Real-time streaming plugins**: Send to Kafka, Event Hubs, etc.

### Notification Plugins
- **Email alert plugins**: Send emails when thresholds are exceeded
- **Webhook notification plugins**: POST to external webhook endpoints
- **SMS alert plugins**: Send text messages via Twilio, etc.
- **Slack/Teams integration plugins**: Post to chat channels

### Analysis Plugins
- **Performance trend analysis**: Calculate trends and predictions
- **Machine learning anomaly detection**: Identify unusual patterns
- **Resource prediction plugins**: Forecast future resource needs

### Integration Plugins
- **Windows Performance Toolkit integration**: Export WPT traces
- **System event correlation**: Correlate with Windows Event Log
- **External monitoring system integration**: Send to Prometheus, Grafana, etc.

## Best Practices

1. **Error Handling**: Always wrap plugin logic in try-catch blocks
2. **Logging**: Use the provided logger for consistent log formatting
3. **Performance**: Keep processing lightweight to avoid impacting monitoring frequency
4. **Resource Management**: Implement proper cleanup in `OnCleanupAsync()`
5. **Configuration**: Use constructor injection for plugin configuration
6. **State Management**: Use proper locking if maintaining shared state
7. **HTTP Clients**: Use the injected HttpClient for proper resource management
8. **JSON Serialization**: Use consistent naming policies for API compatibility

## Security Considerations

- **API Keys**: Store sensitive configuration in environment variables or secure configuration providers
- **HTTPS**: Always use HTTPS for external API endpoints
- **Input Validation**: Validate configuration values during plugin initialization
- **Error Information**: Avoid logging sensitive information in error messages

## Testing Strategies

### Unit Testing Plugins
```csharp
[Test]
public async Task RestApiPlugin_ProcessUpdate_PostsCorrectPayload()
{
    // Arrange
    var mockHttpClient = CreateMockHttpClient();
    var plugin = new RestApiPlugin(logger, mockHttpClient, settings);
    
    // Act
    await plugin.ProcessUpdateAsync(systemResource, CancellationToken.None);
    
    // Assert
    VerifyHttpPostWasCalled(mockHttpClient);
}
```

### Integration Testing
- Use test endpoints like httpbin.org for integration testing
- Create development configurations for safe testing
- Implement health check endpoints for monitoring plugin connectivity

## Future Enhancements

The plugin architecture is designed to support future enhancements:

- **Dynamic plugin loading from assemblies**: Load plugins from external DLLs
- **Plugin configuration through UI**: Web-based configuration interface
- **Runtime plugin enable/disable**: Hot-swapping of plugins
- **Plugin dependency management**: Declare and resolve plugin dependencies
- **Plugin marketplace/repository system**: Centralized plugin distribution
- **Plugin versioning and updates**: Automated plugin update mechanisms
- **Plugin sandboxing**: Isolated execution environments for third-party plugins