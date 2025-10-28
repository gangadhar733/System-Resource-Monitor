# Platform-Specific Implementation Guide

## Overview

The SystemMonitor application  supports platform-specific implementations for system resource monitoring. This architecture allows for optimized, native monitoring on each supported operating system while maintaining a clean, cross-platform interface.

## Architecture

### Base Classes

#### `PlatformSystemResourceRepository`
Abstract base class that provides:
- Common interface implementation (`ISystemResourceRepository`)
- Shared error handling and logging
- Template method pattern for platform-specific operations
- Consistent async patterns across platforms

### Platform Implementations

#### ✅ **Windows - Full Implementation**
**File**: `WindowsSystemResourceRepository.cs`

**Features**:
- **CPU Monitoring**: Windows Performance Counters (`Processor % Processor Time`)
- **Memory Monitoring**: Windows API (`GlobalMemoryStatusEx`) with Performance Counter fallback
- **Disk Monitoring**: .NET `DriveInfo` with Windows-specific path logic
- **Error Handling**: Comprehensive fallback mechanisms

**Dependencies**:
- `System.Diagnostics.PerformanceCounter`
- Windows API (kernel32.dll)

#### ⚠️ **Linux - Placeholder Implementation**
**File**: `LinuxSystemResourceRepository.cs`

**Current Status**: Placeholder with TODO implementations
**Future Implementation Plans**:
- **CPU**: Read from `/proc/stat` or parse `top` command
- **Memory**: Read from `/proc/meminfo` or parse `free` command  
- **Disk**: Use DriveInfo with Linux mount points (`/`, `/home`, etc.)

#### ⚠️ **macOS - Placeholder Implementation**
**File**: `MacOSSystemResourceRepository.cs`

**Current Status**: Placeholder with TODO implementations
**Future Implementation Plans**:
- **CPU**: Use `sysctl` system calls or `host_processor_info()`
- **Memory**: Use `vm_stat` command or `sysctl` for memory info
- **Disk**: Use DriveInfo with macOS volume structure

### Factory Pattern

#### `SystemResourceRepositoryFactory`
Automatically selects the correct implementation based on the runtime platform:

```csharp
public static ISystemResourceRepository CreateRepository(IServiceProvider serviceProvider)
{
    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        return new WindowsSystemResourceRepository(logger);
    else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        return new LinuxSystemResourceRepository(logger);
    else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        return new MacOSSystemResourceRepository(logger);
}
```

## Platform Support Status

### Current Support Matrix

| Platform | CPU | Memory | Disk | Status |
|----------|-----|--------|------|--------|
| **Windows** | ✅ Performance Counters | ✅ Windows API | ✅ DriveInfo | **Full Support** |
| **Linux** | ❌ Placeholder | ❌ Placeholder | ⚠️ Basic DriveInfo | **Limited Support** |
| **macOS** | ❌ Placeholder | ❌ Placeholder | ⚠️ Basic DriveInfo | **Limited Support** |

### Runtime Platform Detection

The application automatically detects the platform at startup:

```
System Monitor Starting...
Platform: Windows
Support Status: Full Support
Press Ctrl+C to stop monitoring
```

## Adding Platform-Specific Implementations

### For Linux Implementation

1. **CPU Monitoring** - Read `/proc/stat`:
```csharp
protected override async Task<double> GetCpuUsageAsync()
{
    var statContent = await File.ReadAllTextAsync("/proc/stat");
    // Parse CPU times and calculate usage percentage
}
```

2. **Memory Monitoring** - Read `/proc/meminfo`:
```csharp
protected override async Task<(double, double)> GetMemoryInfoAsync()
{
    var meminfoContent = await File.ReadAllTextAsync("/proc/meminfo");
    // Parse MemTotal, MemAvailable, etc.
}
```

### For macOS Implementation

1. **CPU Monitoring** - Use sysctl:
```csharp
protected override async Task<double> GetCpuUsageAsync()
{
    // Use Process.Start to execute sysctl commands
    // or P/Invoke to sysctl functions
}
```

2. **Memory Monitoring** - Use vm_stat:
```csharp
protected override async Task<(double, double)> GetMemoryInfoAsync()
{
    // Execute vm_stat command and parse output
    // or use mach system calls
}
```

## Cross-Platform Considerations

### What Works Everywhere
- Plugin architecture
- REST API communication  
- File logging
- Configuration system
- Dependency injection
- Console display

### Platform-Specific Requirements
- **Windows**: Requires `System.Diagnostics.PerformanceCounter` package
- **Linux**: Will require `/proc` filesystem access
- **macOS**: Will require system command execution or native API access

## Error Handling Strategy

Each platform implementation includes:
- **Graceful Degradation**: Return sensible defaults when monitoring fails
- **Comprehensive Logging**: Platform-specific error messages
- **Fallback Mechanisms**: Multiple approaches for each metric
- **Exception Isolation**: Platform errors don't crash the application

## Configuration

No configuration changes needed - platform selection is automatic based on runtime detection.

## Testing Strategy

### Unit Testing
- Mock platform-specific dependencies
- Test error handling scenarios
- Verify fallback mechanisms

### Integration Testing  
- Test on actual target platforms
- Verify resource accuracy
- Test long-running stability

## Future Enhancements

### Planned Improvements
1. **Complete Linux Implementation**: Full `/proc` filesystem integration
2. **Complete macOS Implementation**: Native system API integration
3. **Cross-Platform Package**: Single NuGet package for all platforms
4. **Performance Optimization**: Platform-specific optimizations
5. **Extended Metrics**: Platform-specific additional metrics

### Extension Points
- Add new platforms (FreeBSD, etc.)
- Add platform-specific metrics (GPU usage, network I/O)
- Implement different monitoring strategies per platform

## Migration from Legacy Implementation

The old `SystemResourceRepository` has been replaced with the platform-specific architecture. The change is transparent to:
- Application services
- Plugin system
- REST API endpoints
- Configuration

All existing functionality continues to work with improved platform support.