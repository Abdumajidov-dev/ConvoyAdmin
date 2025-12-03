# Convoy Admin Panel - Real-time GPS Tracking Dashboard

## Project Overview

**Convoy Admin Panel** is a WPF (Windows Presentation Foundation) desktop application that provides real-time monitoring of driver locations for the Convoy fleet management system. It connects to the Convoy API via SignalR WebSocket to receive live location updates from all drivers.

---

## Backend System (Convoy API)

### What is Convoy?

Convoy is a real-time GPS location tracking system built with:
- **Backend**: ASP.NET Core 8.0 Web API
- **Database**: PostgreSQL
- **Real-time Communication**: SignalR WebSocket
- **Mobile Client**: Flutter applications (driver devices)

### How It Works

```
┌─────────────────┐
│ Flutter Driver 1│──┐
└─────────────────┘  │
                     │
┌─────────────────┐  │    ┌──────────────────┐         ┌─────────────────┐
│ Flutter Driver 2│──┼───▶│  Convoy API      │────────▶│  PostgreSQL DB  │
└─────────────────┘  │    │  (SignalR Hub)   │         └─────────────────┘
                     │    └──────────────────┘
┌─────────────────┐  │             │
│ Flutter Driver 3│──┘             │ Broadcast
└─────────────────┘                │ (Admin Group Only)
                                   ▼
                          ┌─────────────────┐
                          │  WPF Admin Panel│
                          │  (This Project) │
                          └─────────────────┘
```

### Current Implementation Status

✅ **Completed Features:**
1. **SignalR Hub** - Real-time WebSocket communication
2. **Location Tracking** - Drivers send GPS coordinates every 5-10 seconds
3. **Admin Group Broadcasting** - Only admin panel receives location updates
4. **REST API Endpoints** - Fallback HTTP endpoints for location submission
5. **User Management** - CRUD operations for drivers
6. **Database Schema** - Users and Locations tables with proper indexes

### API Endpoints

**SignalR Hub:**
- **Hub URL**: `http://YOUR_SERVER_IP:5084/hubs/location`
- **Production**: `wss://your-domain.com/hubs/location`

**SignalR Methods:**

| Method | Direction | Description |
|--------|-----------|-------------|
| `JoinAdminGroup()` | Client → Server | Join Admin group to receive all location updates |
| `LeaveAdminGroup()` | Client → Server | Leave Admin group |
| `SendLocations(LocationDto)` | Client → Server | Driver sends location data |
| `LocationUpdated` | Server → Client | Broadcast location update (Admin group only) |
| `LocationsReceived` | Server → Client | Confirmation after location saved |
| `AdminGroupJoined` | Server → Client | Confirmation of joining Admin group |

**REST API Endpoints:**

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/location` | POST | Submit location data |
| `/api/location/user/{userId}?limit=100` | GET | Get location history for user |
| `/api/location/latest` | GET | Get latest location for all users |
| `/api/user` | GET | List all active users |
| `/api/user/{id}` | GET | Get specific user |
| `/api/user` | POST | Create new user |
| `/api/user/{id}` | PUT | Update user |
| `/api/user/{id}` | DELETE | Soft delete user |

### Data Models

**Location Data Format (from drivers):**
```json
{
  "userId": 1,
  "locations": [
    {
      "timestamp": "2024-12-03T10:00:00Z",
      "latitude": "41.2995",
      "longitude": "69.2401",
      "speed": "45.5",
      "accuracy": "10.0"
    }
  ]
}
```

**LocationUpdated Event (to admin):**
```json
{
  "userId": 1,
  "latitude": 41.2995,
  "longitude": 69.2401,
  "timestamp": "2024-12-03T10:00:00Z",
  "speed": 45.5,
  "accuracy": 10.0
}
```

**User Model:**
```json
{
  "id": 1,
  "name": "Haydovchi 1",
  "phoneNumber": "+998901234567",
  "isActive": true,
  "createdAt": "2024-12-01T00:00:00Z"
}
```

---

## Admin Panel Requirements

### Core Features to Implement

#### 1. Real-time Map Display
- Show all active drivers on a map (Google Maps, Bing Maps, or OpenStreetMap)
- Each driver has a marker/pin showing their current location
- Update marker position in real-time as SignalR events arrive
- Show driver info on marker click (name, speed, last update time)

#### 2. SignalR Integration
- Connect to SignalR Hub on application startup
- Join "Admin" group to receive location broadcasts
- Handle connection/disconnection states
- Auto-reconnect on connection loss
- Rejoin Admin group after reconnection

#### 3. Driver List Panel
- Show list of all drivers with:
  - Driver name and phone
  - Current status (online/offline)
  - Last update time
  - Current speed
  - Current location (city/street if possible via reverse geocoding)
- Click driver in list to center map on their location
- Filter by online/offline status

#### 4. Activity Log
- Real-time scrolling log of location updates
- Format: `[HH:mm:ss] Driver Name: [Lat, Lng] | Speed: XX km/h`
- Color-coded by driver
- Auto-scroll to latest
- Export log to file option

#### 5. Connection Status Bar
- Show SignalR connection state (Connected/Disconnected/Reconnecting)
- Display connected drivers count
- Show last activity timestamp
- Server health indicator

### Nice-to-Have Features

- Route history (playback driver routes for selected time range)
- Geofencing alerts (notification when driver enters/exits area)
- Speed alerts (notification when driver exceeds speed limit)
- Driver statistics (total distance, average speed, etc.)
- Export location data to Excel/CSV
- Multi-language support (Uzbek/Russian/English)

---

## Technology Stack Recommendations

### Option 1: WPF with .NET 8 (Recommended)
**Pros:**
- Native Windows performance
- Excellent desktop UI controls
- Easy SignalR integration (same ecosystem as backend)
- Rich map control options

**NuGet Packages:**
```xml
<PackageReference Include="Microsoft.AspNetCore.SignalR.Client" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.0" />
<PackageReference Include="System.Net.Http.Json" Version="8.0.0" />
```

**Map Options:**
- Bing Maps WPF Control
- Google Maps via WebView2
- Mapsui (open-source .NET map library)

### Option 2: Avalonia UI (Cross-platform)
**Pros:**
- Cross-platform (Windows, macOS, Linux)
- Modern XAML-based UI
- Similar to WPF

**Cons:**
- Less mature map control ecosystem

---

## Project Structure (Recommended)

```
ConvoyAdminPanel/
├── Services/
│   ├── SignalRService.cs          # SignalR connection and event handling
│   ├── ApiService.cs               # REST API client for user/location data
│   └── MapService.cs               # Map marker management
├── ViewModels/
│   ├── MainViewModel.cs            # Main window view model
│   ├── MapViewModel.cs             # Map display logic
│   └── DriverListViewModel.cs     # Driver list logic
├── Views/
│   ├── MainWindow.xaml             # Main application window
│   ├── MapView.xaml                # Map display
│   └── DriverListView.xaml        # Driver list panel
├── Models/
│   ├── Driver.cs                   # Driver model
│   ├── LocationUpdate.cs           # Location update model
│   └── ConnectionState.cs          # Connection state enum
├── App.xaml                        # Application startup and DI setup
└── App.xaml.cs
```

---

## SignalR Integration Guide (Critical)

### 1. Create SignalRService.cs

```csharp
using Microsoft.AspNetCore.SignalR.Client;

public class SignalRService
{
    private HubConnection? _hubConnection;
    private bool _isConnected = false;

    public event EventHandler<LocationUpdateEventArgs>? LocationUpdated;
    public event EventHandler<string>? ConnectionStateChanged;

    private const string HubUrl = "http://localhost:5084/hubs/location";

    public async Task ConnectAsync()
    {
        _hubConnection = new HubConnectionBuilder()
            .WithUrl(HubUrl)
            .WithAutomaticReconnect()
            .Build();

        // Listen for location updates
        _hubConnection.On<LocationUpdateData>("LocationUpdated", OnLocationUpdated);

        // Connection state handlers
        _hubConnection.Closed += OnConnectionClosed;
        _hubConnection.Reconnecting += OnReconnecting;
        _hubConnection.Reconnected += OnReconnected;

        await _hubConnection.StartAsync();
        _isConnected = true;

        // CRITICAL: Join Admin group to receive location broadcasts
        await _hubConnection.InvokeAsync("JoinAdminGroup");
    }

    private void OnLocationUpdated(LocationUpdateData data)
    {
        LocationUpdated?.Invoke(this, new LocationUpdateEventArgs(data));
    }

    private Task OnReconnected(string? connectionId)
    {
        _isConnected = true;
        ConnectionStateChanged?.Invoke(this, "Reconnected");

        // CRITICAL: Rejoin Admin group after reconnection
        _ = _hubConnection?.InvokeAsync("JoinAdminGroup");

        return Task.CompletedTask;
    }
}

public class LocationUpdateData
{
    public int UserId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime Timestamp { get; set; }
    public double? Speed { get; set; }
    public double? Accuracy { get; set; }
}
```

### 2. MainWindow Integration

```csharp
public partial class MainWindow : Window
{
    private readonly SignalRService _signalRService;

    public MainWindow()
    {
        InitializeComponent();

        _signalRService = new SignalRService();
        _signalRService.LocationUpdated += OnLocationUpdated;

        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await _signalRService.ConnectAsync();
    }

    private void OnLocationUpdated(object? sender, LocationUpdateEventArgs e)
    {
        // IMPORTANT: UI updates must run on UI thread
        Dispatcher.Invoke(() =>
        {
            UpdateDriverMarker(e.Data.UserId, e.Data.Latitude, e.Data.Longitude);
        });
    }
}
```

### 3. CRITICAL NOTES

⚠️ **Must Join Admin Group:**
```csharp
await _hubConnection.InvokeAsync("JoinAdminGroup");
```
Without this, the admin panel will NOT receive location updates!

⚠️ **Rejoin After Reconnect:**
```csharp
private Task OnReconnected(string? connectionId)
{
    _ = _hubConnection?.InvokeAsync("JoinAdminGroup");
    return Task.CompletedTask;
}
```

⚠️ **UI Thread Safety:**
```csharp
Dispatcher.Invoke(() =>
{
    // Update UI here
});
```
SignalR events come from background thread, must use Dispatcher for UI updates.

---

## REST API Integration (Optional)

For initial data loading and user management:

```csharp
public class ApiService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "http://localhost:5084/api";

    public ApiService()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(BaseUrl) };
    }

    public async Task<List<User>> GetUsersAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<User>>("/user");
    }

    public async Task<List<Location>> GetUserLocationsAsync(int userId, int limit = 100)
    {
        return await _httpClient.GetFromJsonAsync<List<Location>>($"/location/user/{userId}?limit={limit}");
    }

    public async Task<List<Location>> GetLatestLocationsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Location>>("/location/latest");
    }
}
```

---

## Development Workflow

### 1. Start Backend API
```bash
cd C:\Users\abdum\OneDrive\Desktop\AdminPanel\Convoy.Api
dotnet run --launch-profile http
```

### 2. Test SignalR Connection
Open browser: `http://localhost:5084/signalr-test.html`
- Click "Connect"
- Verify "Joined Admin group" message
- Click "Start Simulation" to send test locations
- Verify "Location Updated" events appear in logs

### 3. Develop Admin Panel
- Create WPF project
- Add SignalR NuGet package
- Implement SignalRService
- Connect on startup
- Join Admin group
- Listen for LocationUpdated events
- Update map markers

---

## Testing Checklist

- [ ] SignalR connection successful on app startup
- [ ] "Admin group joined" confirmation received
- [ ] Location updates received in real-time
- [ ] Map markers update correctly
- [ ] Driver list updates with latest data
- [ ] Connection status indicator works
- [ ] Auto-reconnect works after network interruption
- [ ] Rejoins Admin group after reconnection
- [ ] No UI freezing (Dispatcher.Invoke used correctly)
- [ ] Application closes gracefully (SignalR disconnect)

---

## Known Backend Implementation Details

### Database Schema

**Users Table:**
- `Id` (int, primary key)
- `Name` (varchar)
- `PhoneNumber` (varchar, unique)
- `IsActive` (bool)
- `CreatedAt` (timestamp UTC)

**Locations Table:**
- `Id` (int, primary key)
- `UserId` (int, foreign key)
- `Latitude` (double)
- `Longitude` (double)
- `Timestamp` (timestamp UTC)
- `Speed` (double, nullable)
- `Accuracy` (double, nullable)

### Seeded Test Users
```
User ID 1: Haydovchi 1 (+998901234567)
User ID 2: Haydovchi 2 (+998901234568)
User ID 3: Haydovchi 3 (+998901234569)
```

### Important Behaviors

1. **Only Admin receives broadcasts** - Drivers do NOT receive LocationUpdated events
2. **Timestamps are UTC** - All timestamps stored and transmitted in UTC
3. **Coordinates are doubles** - LocationUpdated sends parsed doubles (not strings)
4. **Cascade delete** - Deleting user deletes their locations (but soft delete is preferred)
5. **Unique phone numbers** - Phone number must be unique per user
6. **CORS enabled** - AllowAll policy for mobile/desktop client access

---

## Deployment Considerations

### Development
- API: `http://localhost:5084`
- SignalR Hub: `http://localhost:5084/hubs/location`
- Admin Panel: Desktop application

### Production
- API: `https://your-domain.com`
- SignalR Hub: `wss://your-domain.com/hubs/location`
- Update SignalRService HubUrl to production URL
- Ensure SSL certificate is valid
- Configure firewall for WebSocket connections

---

## Support Resources

### Documentation Files in Backend Repository

1. **FLUTTER_SIGNALR_GUIDE.md** - Complete Flutter client integration guide
2. **WPF_SIGNALR_GUIDE.md** - WPF SignalR integration example code
3. **signalr-test.html** - Browser-based test client

### Useful Links

- [SignalR .NET Client Docs](https://learn.microsoft.com/en-us/aspnet/core/signalr/dotnet-client)
- [WPF Tutorial](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/)
- [Mapsui Map Library](https://mapsui.com/) (open-source .NET maps)

---

## Summary for Next Developer

**What has been done:**
1. ✅ SignalR Hub implemented with Admin group broadcasting
2. ✅ Location tracking with batch upload support
3. ✅ REST API endpoints for users and locations
4. ✅ PostgreSQL database with proper schema
5. ✅ Test users seeded
6. ✅ HTML test client created
7. ✅ Complete documentation (Flutter + WPF guides)

**What needs to be done:**
1. ❌ Create WPF Admin Panel project
2. ❌ Implement SignalR client connection
3. ❌ Add map display with real-time markers
4. ❌ Create driver list UI
5. ❌ Add activity log panel
6. ❌ Implement connection status bar
7. ❌ Add user management UI (optional)
8. ❌ Add route history feature (optional)

**Critical First Steps:**
1. Create new WPF .NET 8 project
2. Add `Microsoft.AspNetCore.SignalR.Client` NuGet package
3. Create SignalRService class
4. Connect to hub and join Admin group
5. Verify LocationUpdated events are received
6. Then build UI around that foundation

---

## Quick Start Command for New Admin Panel Project

```bash
# Create new WPF project
dotnet new wpf -n ConvoyAdminPanel -f net8.0-windows

cd ConvoyAdminPanel

# Add SignalR client
dotnet add package Microsoft.AspNetCore.SignalR.Client

# Add dependency injection
dotnet add package Microsoft.Extensions.DependencyInjection

# Add HTTP client
dotnet add package System.Net.Http.Json

# Run the project
dotnet run
```

Endi WPF_SIGNALR_GUIDE.md faylini o'qib SignalRService ni implement qiling!

---

**Good luck building the Admin Panel! 🚀**
