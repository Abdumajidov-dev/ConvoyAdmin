# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**ConvoyAdmin** is a WPF desktop application for real-time GPS tracking of drivers in the Convoy fleet management system. It connects to the Convoy API via SignalR WebSocket to receive live location updates from all drivers and displays them on a map dashboard.

## Technology Stack

- **Framework**: WPF with .NET 10 (net10.0-windows)
- **Real-time Communication**: SignalR Client 8.0
- **Map Display**: Leaflet.js via WebView2
- **Backend API**: ASP.NET Core 8.0 (separate repository)
- **Database**: PostgreSQL (backend)
- **Architecture**: MVVM with Dependency Injection

## Build and Run Commands

```bash
# Build the application
dotnet build ConvoyAdmin.Wpf/ConvoyAdmin.Wpf.csproj

# Run the application
dotnet run --project ConvoyAdmin.Wpf/ConvoyAdmin.Wpf.csproj

# Clean build artifacts
dotnet clean ConvoyAdmin.Wpf/ConvoyAdmin.Wpf.csproj
```

## NuGet Packages

All required packages are already installed:

- `Microsoft.AspNetCore.SignalR.Client` (8.0.0) - SignalR WebSocket client
- `Microsoft.Web.WebView2` (1.0.2739.15) - For embedding Leaflet map
- `Microsoft.Extensions.DependencyInjection` (8.0.0) - Dependency injection container
- `System.Net.Http.Json` (8.0.0) - HTTP client JSON extensions

## Architecture Overview

The application is fully implemented using MVVM pattern with the following structure:

```
ConvoyAdmin.Wpf/
├── Services/
│   ├── SignalRService.cs             # SignalR hub connection with auto-reconnect
│   ├── ApiService.cs                 # REST API client for employees/locations
│   ├── VisitCalculationService.cs    # Dwell time calculation (30m radius, 5min gap)
│   └── CsvExportService.cs           # CSV report generation
├── ViewModels/
│   ├── MainViewModel.cs              # Primary application logic (400+ lines)
│   ├── ViewModelBase.cs              # INotifyPropertyChanged base class
│   └── RelayCommand.cs               # ICommand implementation
├── Models/
│   ├── Employee.cs                   # Employee entity with online status
│   ├── LocationPoint.cs              # GPS location with timestamp
│   ├── Visit.cs                      # Calculated visit/dwell time
│   ├── EmployeeDailySummary.cs       # Daily aggregation model
│   └── DTOs.cs                       # API data transfer objects
├── Assets/
│   ├── map.html                      # Leaflet map with JavaScript interop
│   ├── map.js                        # Main map JavaScript module (imported by map.html)
│   ├── lineVisit.js                  # Historical route rendering module
│   └── style.css                     # Map and marker styling
├── MainWindow.xaml                   # Main UI (517 lines)
├── MainWindow.xaml.cs                # WebView2 code-behind
└── App.xaml.cs                       # DI container setup
```

### Key Architecture Patterns

- **MVVM**: Clean separation between UI (View), logic (ViewModel), and data (Model)
- **Dependency Injection**: Services registered in `App.xaml.cs` and injected into MainViewModel
- **WebView2 Interop**: C# ↔ JavaScript bridge for map control
- **Thread Safety**: SignalR events use `Dispatcher.Invoke()` for UI updates

## Backend API Integration

### SignalR Hub Connection

**Hub URL (Development)**: `http://localhost:5084/hubs/location`

**Critical SignalR Methods**:
- `JoinAdminGroup()` - MUST be called after connecting to receive location broadcasts
- `LeaveAdminGroup()` - Call on application shutdown
- `LocationUpdated` - Event received when any driver sends location (Admin group only)

**Location Update Event Format**:
```csharp
public class LocationUpdateData
{
    public int UserId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime Timestamp { get; set; }  // UTC
    public double? Speed { get; set; }
    public double? Accuracy { get; set; }
}
```

### Connection Lifecycle

1. **Startup**: Connect to SignalR hub → Join Admin group
2. **Reconnection**: Auto-reconnect with `.WithAutomaticReconnect()` → **MUST rejoin Admin group after reconnect**
3. **Shutdown**: Leave Admin group → Disconnect

### REST API Endpoints

Base URL: `http://localhost:5084/api`

**Employee/User Endpoints:**
- `GET /user` - List all active users (drivers)
- `GET /user/{id}` - Get specific user by ID

**Location Endpoints:**
- `GET /location/user/{userId}/date-range?startDate={yyyy-MM-dd}&endDate={yyyy-MM-dd}` - Get location history for specific driver within date range (primary endpoint for historical data)
- `GET /location/latest` - Get latest location for all drivers (optional, used for initializing real-time map)

**Note:** The application primarily uses the date-range endpoint for historical route viewing. The `GetEmployeeLocationsAsync` method in `ApiService.cs` formats dates as UTC and expects a `DateRangeResponse` containing `{ userId, startDate, endDate, count, locations: [...] }`.

## Critical Implementation Notes

### SignalR Event Threading
SignalR events arrive on background threads. All UI updates MUST use `Dispatcher.Invoke()`:

```csharp
_signalRService.LocationUpdated += (sender, e) =>
{
    Dispatcher.Invoke(() =>
    {
        // Update UI here
        UpdateDriverMarker(e.Data.UserId, e.Data.Latitude, e.Data.Longitude);
    });
};
```

### Admin Group Membership
The admin panel will NOT receive location updates unless it joins the Admin group:

```csharp
await _hubConnection.InvokeAsync("JoinAdminGroup");
```

This MUST be called:
1. After initial connection
2. After every reconnection (in `Reconnected` event handler)

### Timestamps
All timestamps from the API are in UTC. Convert to local time for display if needed.

### Test Data
Backend has seeded test users:
- User ID 1: Haydovchi 1 (+998901234567)
- User ID 2: Haydovchi 2 (+998901234568)
- User ID 3: Haydovchi 3 (+998901234569)

## Implemented Features

### Real-Time Tracking Mode
- Live GPS location updates via SignalR WebSocket
- Real-time marker position updates on Leaflet map
- Online/offline status indicators (green = online, red = offline)
- Auto-reconnect with Admin group rejoin on connection loss
- Thread-safe UI updates using `Dispatcher.Invoke()`

### Historical Route View
- Date range filtering (From/To date pickers)
- Employee-specific historical route display as blue polyline
- Automatic visit/dwell time calculation using Haversine formula
- Visit markers displayed as numbered circles on map
- 30-meter radius grouping with 5-minute gap detection

### Visit/Dwell Time Calculation
- `VisitCalculationService.cs` implements geofencing algorithm:
  - Groups location points within 30 meters using Haversine distance
  - Detects new visits when time gap exceeds 5 minutes
  - Dynamically recalculates visit center as weighted average
  - Calculates total duration for each visit

### Map Features (Leaflet via WebView2)
- OpenStreetMap tiles (no API key required)
- Marker clustering for better performance
- Custom marker icons with employee initials
- Tooltips showing employee name, phone, last update time
- Click interactions (marker click, map pan/zoom)
- Real-time and historical mode support

### CSV Export
- Export daily summaries with all visits
- Includes employee info, visit locations, durations
- Suggested filename generation with date range
- Windows file save dialog integration

### User Interface
- Search bar with employee name filtering
- Date range selectors for historical data
- Employee list panel with online status
- Details panel showing selected employee visits
- Connection status bar with real-time indicator
- Loading indicators for async operations

## Development Workflow

### Configuration Before First Run

Update the following constants in `ConvoyAdmin.Wpf/App.xaml.cs`:

```csharp
private const string API_BASE_URL = "http://localhost:5084";
private const string SIGNALR_HUB_URL = "http://localhost:5084/hubs/location";
private const string AUTH_TOKEN = "your-jwt-token-here";  // If authentication required
```

### Starting the Backend API
The backend API must be running for the admin panel to work:

```bash
cd C:\Users\abdum\OneDrive\Desktop\AdminPanel\Convoy.Api
dotnet run --launch-profile http
```

Backend will start on: `http://localhost:5084`

### Testing SignalR Connection
Use the HTML test client at `http://localhost:5084/signalr-test.html` to verify:
- SignalR hub is accepting connections
- Admin group broadcasting works
- Location updates are being sent

### Debugging
The application uses `System.Diagnostics.Debug.WriteLine()` for logging. To view logs:
- Run from Visual Studio: View logs in Output window (Debug output)
- Run from command line: Logs only visible when debugger is attached
- SignalR events are prefixed with `[SignalR]`
- Map JavaScript logs are prefixed with `[MAP]` (visible in browser DevTools if debugging WebView2)

### WebView2 Runtime Requirement
The application requires Microsoft Edge WebView2 Runtime. It's typically pre-installed on Windows 10/11, but if missing, download from: https://developer.microsoft.com/microsoft-edge/webview2/

### Asset File Configuration
**IMPORTANT**: When adding new files to `Assets/`, they must be configured in `.csproj` to copy to output directory:

```xml
<ItemGroup>
  <None Update="Assets\map.html">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
  <None Update="Assets\map.js">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
  <None Update="Assets\lineVisit.js">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
  <None Update="Assets\style.css">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

Without this configuration, the files won't be available at runtime and the map will fail to load.

## Important Implementation Details

### C# ↔ JavaScript Bridge
The application uses WebView2 to embed Leaflet map. Communication happens bidirectionally.

**JavaScript Architecture**:
- `map.html` - Main HTML container, imports map.js as ES6 module
- `map.js` - Core map initialization and real-time marker updates
- `lineVisit.js` - ES6 module for historical route rendering (imported by map.js)
- `style.css` - Custom styling for markers and map elements

**C# calling JavaScript** (`MainWindow.xaml.cs`):
```csharp
// Property that ViewModel uses to execute map commands
public Action<string, object>? ExecuteMapJavaScript { get; set; }

// In WebView2_NavigationCompleted:
ExecuteMapJavaScript = (functionName, data) =>
{
    var json = JsonSerializer.Serialize(data);
    var script = $"{functionName}({json})";
    _ = MapWebView.CoreWebView2.ExecuteScriptAsync(script);
};
```

**JavaScript calling C#** (`Assets/map.html`):
```javascript
// Send message to C#
window.chrome.webview.postMessage({
    event: "MarkerClicked",
    data: { employeeId: 123 }
});
```

**Handling messages in C#** (`MainWindow.xaml.cs`):
```csharp
MapWebView.CoreWebView2.WebMessageReceived += (sender, args) =>
{
    var json = args.TryGetWebMessageAsString();
    var message = JsonSerializer.Deserialize<WebMessage>(json);
    // Process message
};
```

### Visit Calculation Algorithm

Constants in `VisitCalculationService.cs`:
```csharp
private const double VISIT_RADIUS_METERS = 30.0;      // Grouping radius
private const int MAX_TIME_GAP_MINUTES = 5;           // Time gap detection
```

Key logic:
1. Sort location points by timestamp
2. For each point, calculate distance to current visit center using Haversine formula
3. If distance ≤ 30m AND time gap ≤ 5min: add to current visit, recalculate center
4. Otherwise: finalize current visit, start new visit
5. Visit center is weighted average of all points in the visit

### Mode Switching

The application operates in two mutually exclusive modes:

**Real-Time Mode** (default):
- SignalR connection active
- All employees shown on map with live updates
- Employee list shows online/offline status
- Details panel empty until employee clicked

**Historical Mode** (triggered by search with date range):
- SignalR events ignored (still connected)
- Single employee shown with route polyline
- Visit markers displayed
- Details panel shows calculated visits

Switching back: Click "Clear Filter" button to return to real-time mode.

## Behavioral Notes

- Only admins receive `LocationUpdated` broadcasts (drivers do NOT receive them)
- Admin group membership is REQUIRED - must call `JoinAdminGroup()` after connect AND after every reconnect
- SignalR events arrive on background threads - MUST use `Dispatcher.Invoke()` for all UI updates
- Coordinates in `LocationUpdated` events are doubles (not strings)
- All timestamps from API are in UTC - convert to local time for display
- Phone numbers must be unique per user in backend
- All user operations use soft delete (set `IsActive = false`)
- WebView2 assets (`map.html`, `map.js`, `lineVisit.js`, `style.css`) must be copied to output directory (configured in .csproj with `CopyToOutputDirectory`)

## Additional Documentation

See companion documentation files for more details:
- `ADMIN_PANEL_README.md` - Complete backend API documentation, SignalR hub details, data models
- `IMPLEMENTATION_SUMMARY.md` - Full features checklist, code statistics, all implemented components
- `WPF_IMPLEMENTATION_GUIDE.md` - Comprehensive architecture guide, code walkthroughs, troubleshooting
- `QUICK_START.md` - 5-minute setup guide for first-time configuration
- `MOCK_DATA_TESTING.md` - Guide for testing with mock GPS data (Note: Mock data implementation referenced in this doc may not be currently implemented in codebase)
