using System.Collections.Generic;
using System.Threading.Tasks;
using ConvoyAdmin.Wpf.Models;

namespace ConvoyAdmin.Wpf.Infrastructure.Map;

/// <summary>
/// High-level map operations abstraction
/// Hides JavaScript interop complexity from ViewModels
/// </summary>
public interface IMapService
{
    /// <summary>
    /// Initializes map service
    /// </summary>
    Task InitializeAsync();

    /// <summary>
    /// Checks if map is ready to receive commands
    /// </summary>
    bool IsMapReady { get; }

    /// <summary>
    /// Updates employee marker position on map
    /// Queues update if map is not ready yet
    /// </summary>
    Task UpdateEmployeeMarkerAsync(Employee employee);

    /// <summary>
    /// Removes employee marker from map
    /// </summary>
    Task RemoveEmployeeMarkerAsync(int employeeId);

    /// <summary>
    /// Centers map on employee location
    /// </summary>
    Task CenterOnEmployeeAsync(int employeeId);

    /// <summary>
    /// Highlights specific employee marker
    /// </summary>
    Task HighlightEmployeeAsync(int employeeId);

    /// <summary>
    /// Displays historical route with visits
    /// </summary>
    Task ShowHistoricalRouteAsync(List<LocationPoint> points, List<Visit> visits);

    /// <summary>
    /// Clears historical route and returns to real-time mode
    /// </summary>
    Task ClearHistoricalRouteAsync();

    /// <summary>
    /// Processes all pending updates (called when map becomes ready)
    /// </summary>
    Task ProcessPendingUpdatesAsync();
}
