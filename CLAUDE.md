# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**ConvoyAdmin** is a WPF desktop application for real-time GPS tracking of drivers in the Convoy fleet management system. It connects to the Convoy API via SignalR WebSocket to receive live location updates from all drivers and displays them on a map dashboard.

## Technology Stack

- **Framework**: WPF with .NET 10 (net10.0-windows)
- **Real-time Communication**: SignalR Client (to be added)
- **Backend API**: ASP.NET Core 8.0 (separate repository)
- **Database**: PostgreSQL (backend)

## Build and Run Commands

```bash
# Build the application
dotnet build ConvoyAdmin.Wpf/ConvoyAdmin.Wpf.csproj

# Run the application
dotnet run --project ConvoyAdmin.Wpf/ConvoyAdmin.Wpf.csproj

# Clean build artifacts
dotnet clean ConvoyAdmin.Wpf/ConvoyAdmin.Wpf.csproj
```

## Required NuGet Packages (Not Yet Added)

The following packages need to be added to implement SignalR connectivity:

```bash
dotnet add ConvoyAdmin.Wpf/ConvoyAdmin.Wpf.csproj package Microsoft.AspNetCore.SignalR.Client
dotnet add ConvoyAdmin.Wpf/ConvoyAdmin.Wpf.csproj package Microsoft.Extensions.DependencyInjection
dotnet add ConvoyAdmin.Wpf/ConvoyAdmin.Wpf.csproj package System.Net.Http.Json
```

## Architecture Overview

### Current State
The project is a freshly scaffolded WPF application with:
- Basic `App.xaml` and `MainWindow.xaml` structure
- No SignalR integration yet
- No map display yet
- No services or ViewModels implemented

### Planned Architecture

```
ConvoyAdmin.Wpf/
├── Services/
│   ├── SignalRService.cs       # SignalR hub connection and event handling
│   ├── ApiService.cs            # REST API client for user/location data
│   └── MapService.cs            # Map marker management logic
├── ViewModels/
│   ├── MainViewModel.cs         # Main window MVVM logic
│   ├── MapViewModel.cs          # Map display state
│   └── DriverListViewModel.cs  # Driver list state
├── Views/
│   ├── MainWindow.xaml          # Main application window (exists)
│   ├── MapView.xaml             # Map display component
│   └── DriverListView.xaml     # Driver list panel
├── Models/
│   ├── Driver.cs                # Driver entity
│   ├── LocationUpdate.cs        # Location update DTO
│   └── ConnectionState.cs       # SignalR connection state
└── App.xaml.cs                  # Application startup (exists)
```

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

### REST API Endpoints (Optional)

Base URL: `http://localhost:5084/api`

- `GET /user` - List all active users (drivers)
- `GET /location/user/{userId}?limit=100` - Get location history for specific driver
- `GET /location/latest` - Get latest location for all drivers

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

## Core Features to Implement

1. **Real-time Map Display**
   - Display all active drivers on a map (Bing Maps, Google Maps via WebView2, or Mapsui)
   - Update marker positions in real-time as SignalR events arrive
   - Show driver info tooltip on marker click

2. **SignalR Integration**
   - Connect to hub on startup
   - Join Admin group
   - Handle auto-reconnect and rejoin Admin group
   - Listen for `LocationUpdated` events

3. **Driver List Panel**
   - Display all drivers with current status (online/offline based on last update time)
   - Show last update time, current speed, location
   - Click to center map on driver

4. **Activity Log**
   - Real-time scrolling log of location updates
   - Format: `[HH:mm:ss] Driver Name: [Lat, Lng] | Speed: XX km/h`
   - Auto-scroll to latest entry

5. **Connection Status Bar**
   - Show SignalR connection state (Connected/Disconnected/Reconnecting)
   - Display count of active drivers
   - Show last activity timestamp

## Map Library Options

- **Bing Maps WPF Control** - Native WPF control, requires Bing Maps API key
- **Google Maps via WebView2** - Embed Google Maps in WebView2, requires Google Maps API key
- **Mapsui** - Open-source .NET map library, supports OpenStreetMap (no API key required)

## Development Workflow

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

## Important Behavioral Notes

- Only admins receive `LocationUpdated` broadcasts (drivers do NOT)
- Coordinates in `LocationUpdated` events are doubles (not strings)
- Phone numbers must be unique per user
- All user operations use soft delete (set `IsActive = false`)
- CORS is enabled on backend for all origins (development only)

## References

See `ADMIN_PANEL_README.md` for:
- Complete backend API documentation
- Detailed SignalR integration examples
- Full data model specifications
- Step-by-step SignalRService implementation guide
- Testing checklist
