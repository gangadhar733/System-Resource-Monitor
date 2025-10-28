# SystemMonitor

A cross-platform .NET 8 application for real-time system resource monitoring with an extensible plugin architecture.

## 🚀 Features

- **Real-time Monitoring**: CPU, memory, and disk usage tracking with 5-second intervals
- **Cross-Platform Support**: Runs on Windows, Linux, and macOS
- **Plugin Architecture**: Extensible system for custom monitoring features
- **REST API Integration**: Posts monitoring data to configurable HTTP endpoints
- **File Logging**: JSON-based logging to local files
- **Clean Architecture**: Domain-driven design with proper separation of concerns
- **Platform-Specific Optimization**: Native APIs for accurate Windows monitoring

## 📊 System Requirements

- **.NET 8.0** or later
- **Windows**: Full support with Performance Counters and Win32 APIs
- **Linux/macOS**: Limited support (placeholder implementations)

## 🏗️ Architecture

The project follows **Clean Architecture** principles with clear separation of concerns:

```
SystemMonitor/
├── Domain/                     # Core business logic and entities
│   ├── Entities/              # Domain models (SystemResource)
│   └── Interfaces/            # Domain contracts
├── Application/               # Application services and interfaces
│   ├── Interfaces/           # Application contracts
│   └── Services/             # Application logic (SystemMonitorAppService, PluginManager)
├── Infrastructure/           # External concerns and implementations
│   ├── Repositories/         # Data access and platform-specific implementations
│   ├── Services/            # Infrastructure services
│   └── Plugins/             # Plugin implementations
└── Presentation/            # User interface and program entry point
```

## 🔌 Plugin System

The application features a robust plugin architecture:

### Built-in Plugins

| Plugin | Description | Status |
|--------|-------------|---------|
| **FileLoggingPlugin** | Logs system data to JSON files | ✅ Active |
| **RestApiPlugin** | Posts data to HTTP endpoints | ✅ Active |

### Plugin Features

- **Lifecycle Management**: Initialize → Process → Cleanup
- **Error Isolation**: Plugin failures don't affect the application
- **Parallel Execution**: Plugins run concurrently for better performance
- **Configuration-Driven**: Enable/disable via settings

## 🛠️ Installation & Setup

### Prerequisites

```bash
# Install .NET 8.0 SDK
# Windows: Download from https://dotnet.microsoft.com/download
# macOS: brew install dotnet
# Ubuntu: apt-get install dotnet-sdk-8.0
```

### Clone and Build

```bash
git clone <repository-url>
cd SystemMonitor
dotnet build
```

### Configuration

Edit `appsettings.json` to configure plugins:

```json
{
  "RestApiPlugin": {
    "ApiEndpointUrl": "http://localhost:5000/api/monitoring",
    "ApiKey": "your-api-key",
    "TimeoutSeconds": 30,
    "RetryAttempts": 3,
    "RetryDelayMs": 1000,
    "EnableDetailedLogging": false
  }
}
```

### Run the Application

```bash
dotnet run --project SystemMonitor
```

## 📱 Usage

### Console Output

The application displays real-time system information:

```
System Monitor Starting...
Platform: Windows
Support Status: Full Support
Press Ctrl+C to stop monitoring

====================================
[2024-01-15 10:30:45] SYSTEM RESOURCE MONITOR
====================================
🖥️  CPU Usage: 25.67%
🧠 Memory Usage: 68.50% | Used: 8192.50 MB | Total: 11960.25 MB
💾 Disk Usage: 45.30% | Used: 102400.25 GB | Total: 226023.50 GB
```

### REST API Payload

When REST API plugin is enabled, data is posted in this format:

```json
{
  "cpu": 25.67,
  "ram_used": 8192.50,
  "disk_used": 102400.25
}
```

### File Logging

System data is automatically logged to:
```
%LocalAppData%\SystemMonitor\Logs\system-monitor-{date}.log
```

## 🌐 Platform Support

| Platform | CPU | Memory | Disk | Status |
|----------|-----|--------|------|--------|
| **Windows** | ✅ Performance Counters | ✅ Windows API | ✅ DriveInfo | **Full Support** |
| **Linux** | ⚠️ Placeholder | ⚠️ Placeholder | ✅ DriveInfo | **Limited Support** |
| **macOS** | ⚠️ Placeholder | ⚠️ Placeholder | ✅ DriveInfo | **Limited Support** |

### Windows Implementation
- **CPU**: Windows Performance Counters (`Processor % Processor Time`)
- **Memory**: Native Win32 API (`GlobalMemoryStatusEx`)
- **Disk**: .NET DriveInfo with Windows-specific path logic

### Linux/macOS Implementation - Not Fully Implemented
- **Status**: Placeholder implementations returning safe defaults
- **Future**: Can be extended with `/proc` filesystem (Linux) or `sysctl` (macOS)

## 🔧 Configuration Options

### Environment Variables

Override settings using environment variables:

```bash
# Windows
set RestApiPlugin__ApiEndpointUrl=https://api.example.com/monitoring
set RestApiPlugin__ApiKey=production-key

# Linux/macOS
export RestApiPlugin__ApiEndpointUrl="https://api.example.com/monitoring"
export RestApiPlugin__ApiKey="production-key"
```

### Environment-Specific Settings

Create `appsettings.Development.json` for development overrides:

```json
{
  "RestApiPlugin": {
    "ApiEndpointUrl": "https://httpbin.org/post",
    "EnableDetailedLogging": true
  }
}
```

## 🔌 Creating Custom Plugins

### 1. Implement the Plugin Interface

```csharp
public class MyCustomPlugin : BaseMonitorPlugin
{
    public MyCustomPlugin(ILogger<MyCustomPlugin> logger) : base(logger) { }

    public override string Name => "MyCustomPlugin";
    public override string Description => "Description of functionality";

    protected override async Task OnProcessUpdateAsync(SystemResource systemResource, CancellationToken cancellationToken = default)
    {
        // Your plugin logic here
        Logger.LogInformation("CPU: {Cpu}%", systemResource.CpuUsagePercentage);
    }
}
```

### 2. Register the Plugin

Add to `Program.cs`:

```csharp
private static void RegisterPlugins(IServiceProvider services)
{
    var pluginManager = services.GetRequiredService<IPluginManager>();
    var loggerFactory = services.GetRequiredService<ILoggerFactory>();

    var myPlugin = new MyCustomPlugin(loggerFactory.CreateLogger<MyCustomPlugin>());
    pluginManager.RegisterPlugin(myPlugin);
}
```

## 🧪 Testing

### Run Tests

```bash
dotnet test
```

### Test with httpbin.org

For testing REST API functionality:

```json
{
  "RestApiPlugin": {
    "ApiEndpointUrl": "https://httpbin.org/post",
    "EnableDetailedLogging": true
  }
}
```

## 📚 Documentation

- **[Plugin Architecture Guide](PLUGIN_ARCHITECTURE.md)** - Detailed plugin system documentation
- **[Platform Implementation](PLATFORM_IMPLEMENTATION.md)** - Platform-specific implementation details
- **[REST API Plugin](REST_API_PLUGIN.md)** - REST API integration guide

## 🚀 Performance

- **Async/Await**: Non-blocking operations throughout
- **Parallel Plugin Execution**: Plugins process data concurrently
- **Minimal Resource Usage**: Efficient monitoring with 100ms CPU sampling delay
- **Error Isolation**: Plugin failures don't impact system performance

## 🔒 Security

- **API Key Support**: Secure authentication for REST endpoints
- **Environment Variable Support**: Keep secrets out of configuration files
- **HTTPS Recommended**: Always use secure endpoints in production
- **Input Validation**: All configuration values are validated

## 🐛 Troubleshooting

### Common Issues

**Issue**: REST API plugin not working
```
Solution: Check your ApiEndpointUrl configuration and network connectivity.
Enable detailed logging to see HTTP request/response details.
```

**Issue**: File logging not working
```
Solution: Check write permissions to %LocalAppData%\SystemMonitor\Logs\
```

### Enable Debug Logging

```json
{
  "Logging": {
    "LogLevel": {
      "SystemMonitor": "Debug"
    }
  }
}
```

## 📞 Support

For questions, issues, or contributions:

Contact : gangadharbiradar733@gnail.com