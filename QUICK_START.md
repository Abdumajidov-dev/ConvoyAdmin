# Quick Start Guide

## 🚀 Getting Started in 5 Minutes

### Step 1: Configuration

Edit `ConvoyAdmin.Wpf/App.xaml.cs` and update these values:

```csharp
// Backend API URL
private const string API_BASE_URL = "http://localhost:5084";

// SignalR Hub URL
private const string SIGNALR_HUB_URL = "http://localhost:5084/hubs/location";

// JWT Authentication Token (get from your backend login)
private const string AUTH_TOKEN = "your-jwt-token-here";
```

### Step 2: Build & Run

```bash
cd ConvoyAdmin.Wpf
dotnet restore
dotnet build
dotnet run
```

### Step 3: Verify

The application should:
1. ✅ Connect to SignalR (check status bar at bottom)
2. ✅ Load employee list (right panel)
3. ✅ Display map with last known locations

---

## 🎯 Key Features

### Real-Time Tracking

- **Map**: Shows all active employees with live position updates
- **Green dot** = Online (updated in last 2 minutes)
- **Red dot** = Offline
- **Markers update automatically** via SignalR

### Historical Route View

1. Select employee from list
2. Choose date range (From → To)
3. Click **Search**
4. View:
   - Blue polyline showing route
   - Numbered visit markers
   - Visit durations in right panel

### Export Reports

- Click **Export CSV** to save daily report
- Includes visits, timestamps, and location points

---

## 📁 Project Structure

```
Models/          → Employee, Location, Visit entities
Services/        → SignalR, API, Visit calculation, CSV export
ViewModels/      → MVVM ViewModels
Assets/map.html  → Leaflet map with JavaScript
```

---

## 🔧 Troubleshooting

| Issue | Solution |
|-------|----------|
| No location updates | Check SignalR connection status (bottom left) |
| Map not loading | Verify `Assets/map.html` is in output directory |
| Build errors | Run `dotnet clean && dotnet restore && dotnet build` |
| "Unauthorized" error | Update `AUTH_TOKEN` in `App.xaml.cs` |

---

## 📖 Full Documentation

See `WPF_IMPLEMENTATION_GUIDE.md` for:
- Complete architecture explanation
- Detailed feature descriptions
- Code walkthroughs
- Advanced configuration

See `ADMIN_PANEL_README.md` for:
- Backend API documentation
- SignalR hub details
- Data models

---

## 🎨 UI Layout

```
┌─────────────────────────────────────────────────────────┐
│  Search: [____] From: [____] To: [____] [Search] [Clear]│
├──────────────────────────────┬──────────────────────────┤
│                              │ Employees (5/10 online)  │
│                              ├──────────────────────────┤
│         MAP                  │ • John Doe               │
│    (Real-time or History)    │ • Jane Smith             │
│                              │ • ...                    │
│                              ├──────────────────────────┤
│                              │ Selected Employee:       │
│                              │ Name: John Doe           │
│                              │ Visits: 3                │
│                              │ Total Time: 2h 15m       │
│                              │ [Show Full Route]        │
├──────────────────────────────┴──────────────────────────┤
│ 🟢 Connected | Tracking 5 employees        [Loading...] │
└─────────────────────────────────────────────────────────┘
```

---

## ✅ Implementation Checklist

All requirements implemented:

- [x] Real-time GPS tracking via SignalR
- [x] Historical route playback
- [x] Visit/dwell time calculation (30m radius, 5min gap)
- [x] Employee search and filtering
- [x] Date range filtering
- [x] Interactive Leaflet map
- [x] Marker clustering
- [x] CSV export
- [x] MVVM architecture
- [x] Dependency injection
- [x] WebView2 + C# interop
- [x] Production-ready code
- [x] Comprehensive comments

---

## 🚦 Next Steps

1. **Update configuration** in `App.xaml.cs`
2. **Run backend API** at `http://localhost:5084`
3. **Run WPF app** with `dotnet run`
4. **Test real-time updates** (simulate with Flutter app or SignalR test client)
5. **Test historical view** (select date range and search)
6. **Export report** to CSV

---

**Ready to deploy!** 🎉
