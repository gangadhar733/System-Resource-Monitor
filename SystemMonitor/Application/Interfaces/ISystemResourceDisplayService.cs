using SystemMonitor.Domain.Entities;

namespace SystemMonitor.Application.Interfaces;

/// <summary>
/// Interface for displaying system resource information.
/// </summary>
public interface ISystemResourceDisplayService
{
    /// <summary>
    /// Displays system resource information.
    /// </summary>
    /// <param name="systemResource">The system resource data to display.</param>
    void Display(SystemResource systemResource);
}