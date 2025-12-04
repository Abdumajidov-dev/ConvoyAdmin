using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConvoyAdmin.Wpf.Infrastructure.WebView;
using ConvoyAdmin.Wpf.Models;

namespace ConvoyAdmin.Wpf.Infrastructure.Map;

/// <summary>
/// Map service implementation
/// Manages JavaScript map interactions and pending updates queue
/// </summary>
public class MapService : IMapService
{
    private readonly IWebViewBridge _webViewBridge;
    private readonly Queue<(Employee employee, LocationPoint location)> _pendingUpdates = new();
    private bool _isMapReady = false;

    public bool IsMapReady => _isMapReady;

    public MapService(IWebViewBridge webViewBridge)
    {
        _webViewBridge = webViewBridge ?? throw new ArgumentNullException(nameof(webViewBridge));
        _webViewBridge.MapReady += OnMapReady;
    }

    public async Task InitializeAsync()
    {
        await _webViewBridge.InitializeAsync();
    }

    /// <summary>
    /// Updates or creates employee marker on map
    /// If map not ready, queues the update
    /// </summary>
    public async Task UpdateEmployeeMarkerAsync(Employee employee)
    {
        if (employee.CurrentLocation == null)
        {
            System.Diagnostics.Debug.WriteLine($"[MapService] Cannot update marker for {employee.FullName} - no location");
            return;
        }

        System.Diagnostics.Debug.WriteLine($"[MapService] Updating marker for {employee.FullName} at {employee.CurrentLocation.Latitude}, {employee.CurrentLocation.Longitude}");

        // If map is not ready, queue the update
        if (!_isMapReady)
        {
            System.Diagnostics.Debug.WriteLine($"[MapService] ⏳ Map not ready, queuing update for {employee.FullName}");
            _pendingUpdates.Enqueue((employee, employee.CurrentLocation));
            return;
        }

        // Send update to map
        await _webViewBridge.ExecuteJavaScriptAsync("updateEmployeeMarker", new
        {
            employeeId = employee.Id,
            lat = employee.CurrentLocation.Latitude,
            lng = employee.CurrentLocation.Longitude,
            name = employee.FullName,
            speed = employee.CurrentLocation.Speed ?? 0
        });
    }

    public async Task RemoveEmployeeMarkerAsync(int employeeId)
    {
        if (!_isMapReady) return;

        await _webViewBridge.ExecuteJavaScriptAsync("removeEmployeeMarker", new
        {
            employeeId = employeeId
        });
    }

    public async Task CenterOnEmployeeAsync(int employeeId)
    {
        if (!_isMapReady) return;

        await _webViewBridge.ExecuteJavaScriptAsync("centerOnEmployee", new
        {
            employeeId = employeeId
        });
    }

    public async Task HighlightEmployeeAsync(int employeeId)
    {
        if (!_isMapReady) return;

        await _webViewBridge.ExecuteJavaScriptAsync("highlightMarker", new
        {
            employeeId = employeeId
        });
    }

    public async Task ShowHistoricalRouteAsync(List<LocationPoint> points, List<Visit> visits)
    {
        if (!_isMapReady) return;

        var mapPoints = points.Select(p => new
        {
            lat = p.Latitude,
            lng = p.Longitude,
            timestamp = p.Timestamp.ToString("HH:mm:ss")
        }).ToList();

        var mapVisits = visits.Select(v => new
        {
            number = v.VisitNumber,
            lat = v.CenterLatitude,
            lng = v.CenterLongitude,
            timeRange = v.TimeRange,
            duration = v.DurationFormatted
        }).ToList();

        await _webViewBridge.ExecuteJavaScriptAsync("showHistoricalRoute", new
        {
            points = mapPoints,
            visits = mapVisits
        });
    }

    public async Task ClearHistoricalRouteAsync()
    {
        if (!_isMapReady) return;

        await _webViewBridge.ExecuteJavaScriptAsync("switchToRealtimeMode", new { });
    }

    /// <summary>
    /// Called when map becomes ready
    /// Processes all queued location updates
    /// </summary>
    public async Task ProcessPendingUpdatesAsync()
    {
        System.Diagnostics.Debug.WriteLine($"[MapService] ✅ Processing {_pendingUpdates.Count} pending updates");

        while (_pendingUpdates.Count > 0)
        {
            var (employee, location) = _pendingUpdates.Dequeue();

            System.Diagnostics.Debug.WriteLine($"[MapService] Processing pending update for {employee.FullName}");

            await _webViewBridge.ExecuteJavaScriptAsync("updateEmployeeMarker", new
            {
                employeeId = employee.Id,
                lat = location.Latitude,
                lng = location.Longitude,
                name = employee.FullName,
                speed = location.Speed ?? 0
            });
        }

        System.Diagnostics.Debug.WriteLine($"[MapService] All pending updates processed");
    }

    private async void OnMapReady(object? sender, EventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("[MapService] Map ready event received");
        _isMapReady = true;
        await ProcessPendingUpdatesAsync();
    }
}
