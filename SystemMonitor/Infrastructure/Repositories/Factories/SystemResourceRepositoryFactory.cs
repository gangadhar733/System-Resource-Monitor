using System.Runtime.InteropServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SystemMonitor.Domain.Interfaces;
using SystemMonitor.Infrastructure.Repositories.Platforms;

namespace SystemMonitor.Infrastructure.Repositories.Factories;

/// <summary>
/// Factory for creating platform-specific system resource repository implementations.
/// </summary>
public static class SystemResourceRepositoryFactory
{
    /// <summary>
    /// Creates the appropriate system resource repository for the current platform.
    /// </summary>
    /// <param name="serviceProvider">Service provider for dependency injection.</param>
    /// <returns>Platform-specific system resource repository.</returns>
    public static ISystemResourceRepository CreateRepository(IServiceProvider serviceProvider)
    {
        var loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            var logger = loggerFactory.CreateLogger<WindowsSystemResourceRepository>();
            return new WindowsSystemResourceRepository(logger);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            var logger = loggerFactory.CreateLogger<LinuxSystemResourceRepository>();
            return new LinuxSystemResourceRepository(logger);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            var logger = loggerFactory.CreateLogger<MacOSSystemResourceRepository>();
            return new MacOSSystemResourceRepository(logger);
        }
        else
        {
            // Fallback to Windows implementation for unknown platforms
            var logger = loggerFactory.CreateLogger<WindowsSystemResourceRepository>();
            logger.LogWarning("Unknown platform detected, falling back to Windows implementation");
            return new WindowsSystemResourceRepository(logger);
        }
    }

    /// <summary>
    /// Gets the current platform name for logging and diagnostic purposes.
    /// </summary>
    /// <returns>Platform name as a string.</returns>
    public static string GetCurrentPlatformName()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return "Windows";
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return "Linux";
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            return "macOS";
        else
            return "Unknown";
    }

    /// <summary>
    /// Checks if the current platform is fully supported.
    /// </summary>
    /// <returns>True if the platform has a complete implementation, false if it's a placeholder.</returns>
    public static bool IsCurrentPlatformFullySupported()
    {
        // Currently only Windows has a full implementation
        return RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
    }

    /// <summary>
    /// Gets information about platform support status.
    /// </summary>
    /// <returns>Platform support information.</returns>
    public static PlatformSupportInfo GetPlatformSupportInfo()
    {
        var platformName = GetCurrentPlatformName();
        var isSupported = IsCurrentPlatformFullySupported();
        
        string supportMessage;
        if (isSupported)
        {
            supportMessage = $"{platformName} platform is fully supported with native system resource monitoring.";
        }
        else
        {
            supportMessage = $"{platformName} platform is not supported yet. Some system resource metrics may return default values.";
        }

        return new PlatformSupportInfo
        {
            PlatformName = platformName,
            IsFullySupported = isSupported,
            SupportMessage = supportMessage
        };
    }
}

/// <summary>
/// Information about platform support status.
/// </summary>
public class PlatformSupportInfo
{
    /// <summary>
    /// Name of the current platform.
    /// </summary>
    public string PlatformName { get; set; } = string.Empty;

    /// <summary>
    /// Whether the platform is fully supported.
    /// </summary>
    public bool IsFullySupported { get; set; }

    /// <summary>
    /// Human-readable message about platform support.
    /// </summary>
    public string SupportMessage { get; set; } = string.Empty;
}