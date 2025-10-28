# SystemMonitor - REST API Integration

## Quick Start

The SystemMonitor application now includes a REST API plugin that can post system resource data to any HTTP endpoint.

### Configuration

1. **Edit `appsettings.json`** to configure your API endpoint:

```json
{
  "RestApiPlugin": {
    "ApiEndpointUrl": "http://localhost:5000/api/monitoring",
    "ApiKey": "your-secret-api-key",
    "TimeoutSeconds": 30,
    "RetryAttempts": 3,
    "RetryDelayMs": 1000,
    "EnableDetailedLogging": false
  }
}
```

2. **Run the application**:
```bash
dotnet run --project SystemMonitor
```

### API Payload Format

The plugin sends data in this JSON format:

```json
{
  "cpu": 25.67,
  "ram_used": 8192.50,
  "disk_used": 102400.25
}
```

### Console Output

The application now shows only the essential monitoring information:

```
System Monitor Starting...
Press Ctrl+C to stop monitoring

====================================
[2024-01-15 10:30:45] SYSTEM RESOURCE MONITOR
====================================
???  CPU Usage: 25.67%
?? Memory Usage: 68.50% | Used: 8192.50 MB | Total: 11960.25 MB
?? Disk Usage: 45.30% | Used: 102400.25 GB | Total: 226023.50 GB

====================================
[2024-01-15 10:30:50] SYSTEM RESOURCE MONITOR
====================================
???  CPU Usage: 18.23%
?? Memory Usage: 69.12% | Used: 8267.89 MB | Total: 11960.25 GB
?? Disk Usage: 45.30% | Used: 102400.25 GB | Total: 226023.50 GB
```

All logging output has been suppressed to keep the console clean and focused on the monitoring data.

### Testing Scenarios

#### 1. Local Testing (Current Configuration)
The application is currently configured to send data to `http://localhost:5000/api/monitoring`. 

**Expected Behavior**: The plugin will silently attempt to connect. If no server is running, the monitoring will continue without displaying error messages.

#### 2. Testing with httpbin.org
For testing the actual HTTP functionality, you can use httpbin.org:

```json
{
  "RestApiPlugin": {
    "ApiEndpointUrl": "https://httpbin.org/post",
    "EnableDetailedLogging": false
  }
}
```

#### 3. Enable Detailed Logging (for debugging)
If you need to see what's happening with the API calls, enable detailed logging:

```json
{
  "RestApiPlugin": {
    "ApiEndpointUrl": "http://localhost:5000/api/monitoring",
    "EnableDetailedLogging": true
  },
  "Logging": {
    "LogLevel": {
      "SystemMonitor.Infrastructure.Plugins.RestApiPlugin": "Debug"
    }
  }
}
```

### Configuration Options

| Setting | Description | Default |
|---------|-------------|---------|
| `ApiEndpointUrl` | The REST API endpoint URL | *Required* |
| `ApiKey` | Optional API key for authentication | `null` |
| `TimeoutSeconds` | HTTP request timeout | `30` |
| `RetryAttempts` | Number of retry attempts for failed requests | `3` |
| `RetryDelayMs` | Delay between retries in milliseconds | `1000` |
| `EnableDetailedLogging` | Enable verbose HTTP logging | `false` |

### Running and Testing

1. **Build the application**:
```bash
dotnet build SystemMonitor
```

2. **Run the application**:
```bash
dotnet run --project SystemMonitor
```

3. **Expected Output**:
The application will show only the system resource monitoring information. API calls happen silently in the background.

### Security Notes

- Store API keys in environment variables for production
- Always use HTTPS endpoints for production environments
- The plugin includes retry logic for transient failures
- Failed requests are handled silently to maintain clean console output

## Plugin Architecture

This REST API functionality is implemented as a plugin, demonstrating the extensible architecture of SystemMonitor. You can easily:

- Disable the REST API plugin by removing the `ApiEndpointUrl` setting
- Add additional plugins for different endpoints or formats
- Create custom plugins for specific monitoring systems

See `PLUGIN_ARCHITECTURE.md` for details on creating custom plugins.See `PLUGIN_ARCHITECTURE.md` for details on creating custom plugins.See `PLUGIN_ARCHITECTURE.md` for details on creating custom plugins.See `PLUGIN_ARCHITECTURE.md` for details on creating custom plugins.