using SystemMonitor.Domain.Entities;

namespace SystemMonitor.Domain.Interfaces;

/// <summary>
/// Domain interface for system resource monitoring.
/// </summary>
public interface ISystemResourceRepository
{
    /// <summary>
    /// Retrieves current system resource information.
    /// </summary>
    /// <returns>Current system resource data.</returns>
    Task<SystemResource> GetCurrentSystemResourceAsync();
}