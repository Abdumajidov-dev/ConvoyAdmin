# 🏗️ ConvoyAdmin - Professional Architecture Guide

## 📋 Table of Contents
1. [Layered Architecture](#layered-architecture)
2. [Folder Structure](#folder-structure)
3. [Layer Responsibilities](#layer-responsibilities)
4. [Data Flow](#data-flow)
5. [Dependency Injection](#dependency-injection)
6. [Adding New Features](#adding-new-features)

---

## 🎯 Layered Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    PRESENTATION LAYER                        │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │ Views (XAML) │  │  ViewModels  │  │  Converters  │      │
│  │              │  │              │  │              │      │
│  │ - MainWindow │  │ - MainVM     │  │ - Bool2Color │      │
│  │ - Controls   │  │ - MapVM      │  │ - Date2String│      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
│         ↓                  ↓                                 │
└─────────────────────────────────────────────────────────────┘
         │                  │
         │                  │ (Uses Services)
         ↓                  ↓
┌─────────────────────────────────────────────────────────────┐
│                    APPLICATION LAYER                         │
│  ┌──────────────────────────────────────────────────────┐   │
│  │              Services (Business Logic)               │   │
│  │                                                       │   │
│  │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  │   │
│  │  │ State       │  │ Domain      │  │ Export      │  │   │
│  │  │ Management  │  │ Logic       │  │ Services    │  │   │
│  │  └─────────────┘  └─────────────┘  └─────────────┘  │   │
│  │                                                       │   │
│  │  - EmployeeStateService (Employee list management)   │   │
│  │  - VisitCalculationService (Geofencing algorithm)    │   │
│  │  - CsvExportService (Report generation)              │   │
│  └──────────────────────────────────────────────────────┘   │
│         ↓                  ↓                                 │
└─────────────────────────────────────────────────────────────┘
         │                  │
         │                  │ (Uses Infrastructure)
         ↓                  ↓
┌─────────────────────────────────────────────────────────────┐
│                   INFRASTRUCTURE LAYER                       │
│  ┌──────────────────────────────────────────────────────┐   │
│  │            External Communication                     │   │
│  │                                                       │   │
│  │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  │   │
│  │  │ Map Service │  │ API Client  │  │ SignalR     │  │   │
│  │  │             │  │             │  │  Client     │  │   │
│  │  │ WebView2    │  │ HTTP REST   │  │ WebSocket   │  │   │
│  │  │ JS Bridge   │  │ Calls       │  │ Real-time   │  │   │
│  │  └─────────────┘  └─────────────┘  └─────────────┘  │   │
│  │                                                       │   │
│  │  - MapService (Leaflet JavaScript interop)           │   │
│  │  - WebViewBridge (Low-level WebView2 wrapper)        │   │
│  │  - ApiService (Backend REST API client)              │   │
│  │  - SignalRService (Real-time location updates)       │   │
│  └──────────────────────────────────────────────────────┘   │
│         ↓                  ↓                                 │
└─────────────────────────────────────────────────────────────┘
         │                  │
         │                  │ (Talks to)
         ↓                  ↓
┌─────────────────────────────────────────────────────────────┐
│                    EXTERNAL SYSTEMS                          │
│                                                              │
│  ┌────────────────┐  ┌────────────────┐  ┌──────────────┐  │
│  │ Leaflet Map    │  │ Backend API    │  │ SignalR Hub  │  │
│  │ (JavaScript)   │  │ (REST)         │  │ (WebSocket)  │  │
│  └────────────────┘  └────────────────┘  └──────────────┘  │
└─────────────────────────────────────────────────────────────┘
```

---

## 📁 Folder Structure

```
ConvoyAdmin.Wpf/
│
├── 📁 Infrastructure/              # LOW-LEVEL: External systems integration
│   ├── 📁 WebView/
│   │   ├── IWebViewBridge.cs      # Interface: WebView2 abstraction
│   │   ├── WebViewBridge.cs       # Implementation: WebView2 wrapper
│   │   └── JavaScriptMessage.cs   # DTO: JS → C# messages
│   │
│   └── 📁 Map/
│       ├── IMapService.cs         # Interface: Map operations
│       └── MapService.cs          # Implementation: Leaflet JS interop
│
├── 📁 Services/                    # MID-LEVEL: Business logic & data
│   ├── 📁 Api/
│   │   ├── IApiService.cs         # Interface: Backend API
│   │   └── ApiService.cs          # Implementation: HTTP client
│   │
│   ├── 📁 RealTime/
│   │   ├── ISignalRService.cs     # Interface: Real-time updates
│   │   └── SignalRService.cs      # Implementation: SignalR client
│   │
│   ├── 📁 Domain/
│   │   ├── IVisitCalculationService.cs
│   │   ├── VisitCalculationService.cs    # Geofencing algorithm
│   │   └── CsvExportService.cs           # Report export
│   │
│   └── 📁 State/
│       ├── IEmployeeStateService.cs      # Interface: State management
│       └── EmployeeStateService.cs       # Implementation: Employee cache
│
├── 📁 ViewModels/                  # HIGH-LEVEL: UI logic (MVVM)
│   ├── 📁 Base/
│   │   ├── ViewModelBase.cs       # Base: INotifyPropertyChanged
│   │   └── RelayCommand.cs        # ICommand implementation
│   │
│   ├── MainViewModel.cs           # Orchestrator: Coordinates all logic
│   ├── MapViewModel.cs            # Map-specific: Map state & interactions
│   ├── EmployeeListViewModel.cs   # List-specific: Employee filtering
│   └── FilterViewModel.cs         # Filter-specific: Search & dates
│
├── 📁 Views/                       # UI: XAML layouts
│   ├── MainWindow.xaml            # Main window container
│   ├── MainWindow.xaml.cs         # Code-behind: DI setup
│   │
│   ├── 📁 Controls/
│   │   ├── MapControl.xaml        # WebView2 map container
│   │   ├── EmployeeListControl.xaml    # Employee list panel
│   │   ├── FilterBarControl.xaml       # Search/date filters
│   │   └── StatusBarControl.xaml       # Connection status
│   │
│   └── 📁 Converters/
│       ├── BoolToColorConverter.cs     # Online/offline colors
│       └── DateTimeConverter.cs        # Date formatting
│
├── 📁 Models/                      # DOMAIN: Data structures
│   ├── Employee.cs                # Employee entity
│   ├── LocationPoint.cs           # GPS location
│   ├── Visit.cs                   # Calculated visit
│   ├── EmployeeDailySummary.cs    # Daily report
│   └── DTOs.cs                    # API data transfer objects
│
├── 📁 Assets/
│   └── map.html                   # Leaflet JavaScript map
│
└── App.xaml.cs                    # Application startup & DI config
```

---

## 🎯 Layer Responsibilities

### 1️⃣ Infrastructure Layer (Lowest)
**Responsibility:** Talks to external systems (WebView2, HTTP, WebSocket)

**Rules:**
- ✅ Can depend on: Nothing (only external libraries)
- ❌ Cannot depend on: Services, ViewModels, Views
- ✅ Returns: Domain models (Employee, LocationPoint)
- ❌ Never: Contains business logic

**Examples:**
```csharp
// ✅ GOOD: Pure communication
public interface IApiService
{
    Task<List<Employee>> GetEmployeesAsync();
}

// ❌ BAD: Business logic in infrastructure
public interface IApiService
{
    Task<List<Employee>> GetOnlineEmployeesAsync(); // This is business logic!
}
```

### 2️⃣ Services Layer (Middle)
**Responsibility:** Business logic, calculations, state management

**Rules:**
- ✅ Can depend on: Infrastructure
- ❌ Cannot depend on: ViewModels, Views
- ✅ Can: Calculate, aggregate, manage state
- ❌ Never: Directly update UI

**Examples:**
```csharp
// ✅ GOOD: Business logic
public interface IEmployeeStateService
{
    List<Employee> GetOnlineEmployees(); // Filter logic here
    void UpdateEmployeeLocation(int employeeId, LocationPoint location);
}

// ❌ BAD: UI logic in service
public interface IEmployeeStateService
{
    ObservableCollection<Employee> Employees; // This is ViewModel concern!
}
```

### 3️⃣ ViewModels Layer (High)
**Responsibility:** UI state, commands, View logic

**Rules:**
- ✅ Can depend on: Services, Infrastructure
- ❌ Cannot depend on: Views (XAML)
- ✅ Can: ObservableCollections, ICommand, INotifyPropertyChanged
- ❌ Never: Direct UI element manipulation

**Examples:**
```csharp
// ✅ GOOD: UI state management
public class EmployeeListViewModel : ViewModelBase
{
    private readonly IEmployeeStateService _stateService;
    public ObservableCollection<Employee> Employees { get; }
    public ICommand SelectEmployeeCommand { get; }
}

// ❌ BAD: Calculation logic in ViewModel
public class EmployeeListViewModel : ViewModelBase
{
    public List<Visit> CalculateVisits(List<LocationPoint> points) // Use service!
    {
        // Complex geofencing algorithm...
    }
}
```

### 4️⃣ Views Layer (Highest)
**Responsibility:** XAML UI, user interactions

**Rules:**
- ✅ Can depend on: ViewModels (via DataContext)
- ❌ Cannot depend on: Services, Infrastructure directly
- ✅ Can: Binding, Converters, Triggers
- ❌ Never: Business logic in code-behind

---

## 🔄 Data Flow Examples

### Example 1: Real-time Location Update

```
1. 📡 SignalR Hub broadcasts location update
         ↓
2. 🔌 SignalRService receives message (Infrastructure)
         ↓  Raises event: LocationUpdateReceived
         ↓
3. 🎯 MainViewModel handles event (ViewModel)
         ↓  Calls: _employeeStateService.UpdateLocation()
         ↓
4. 📊 EmployeeStateService updates state (Service)
         ↓  Returns: Updated Employee object
         ↓
5. 🎯 MainViewModel updates map (ViewModel)
         ↓  Calls: _mapService.UpdateEmployeeMarkerAsync()
         ↓
6. 🗺️ MapService sends to JavaScript (Infrastructure)
         ↓  Calls: _webViewBridge.ExecuteJavaScriptAsync()
         ↓
7. 🌐 Leaflet map updates marker (JavaScript)
```

### Example 2: User Clicks "Search" Button

```
1. 👆 User clicks Search button in View
         ↓  Command: SearchCommand.Execute()
         ↓
2. 🎯 FilterViewModel executes search (ViewModel)
         ↓  Gets: FilterText, FromDate, ToDate
         ↓  Calls: _apiService.GetEmployeeLocationsAsync()
         ↓
3. 🔌 ApiService fetches from backend (Infrastructure)
         ↓  HTTP: GET /api/location/user/{id}
         ↓  Returns: List<LocationPoint>
         ↓
4. 📊 VisitCalculationService processes (Service)
         ↓  Algorithm: 30m radius, 5min gap
         ↓  Returns: List<Visit>
         ↓
5. 🎯 FilterViewModel updates UI (ViewModel)
         ↓  Sets: Visits ObservableCollection
         ↓  Calls: _mapService.ShowHistoricalRouteAsync()
         ↓
6. 🗺️ MapService displays route (Infrastructure)
         ↓  JavaScript: showHistoricalRoute(points, visits)
         ↓
7. 🌐 Leaflet draws polyline + markers (JavaScript)
```

---

## 💉 Dependency Injection Configuration

### App.xaml.cs - DI Container Setup

```csharp
protected override void OnStartup(StartupEventArgs e)
{
    base.OnStartup(e);

    // Configuration
    const string API_BASE_URL = "http://localhost:5084";
    const string SIGNALR_HUB_URL = "http://localhost:5084/hubs/location";
    const string AUTH_TOKEN = "your-token";

    // Build service container
    var services = new ServiceCollection();

    // INFRASTRUCTURE LAYER (Singleton - one instance)
    services.AddSingleton<IApiService>(sp =>
        new ApiService(API_BASE_URL, AUTH_TOKEN));

    services.AddSingleton<ISignalRService>(sp =>
        new SignalRService(SIGNALR_HUB_URL, AUTH_TOKEN));

    // SERVICES LAYER (Singleton - stateful services)
    services.AddSingleton<IEmployeeStateService, EmployeeStateService>();
    services.AddSingleton<IVisitCalculationService, VisitCalculationService>();
    services.AddSingleton<ICsvExportService, CsvExportService>();

    // VIEWMODELS (Transient - new instance each time)
    services.AddTransient<MainViewModel>();
    services.AddTransient<MapViewModel>();
    services.AddTransient<EmployeeListViewModel>();
    services.AddTransient<FilterViewModel>();

    // Build provider
    var serviceProvider = services.BuildServiceProvider();

    // Create and show main window
    var mainWindow = new MainWindow();
    mainWindow.DataContext = serviceProvider.GetRequiredService<MainViewModel>();
    mainWindow.Show();
}
```

---

## ✨ Adding New Features

### Scenario: Add "Export to PDF" functionality

#### Step 1: Add Service (Business Logic)
```csharp
// Services/Domain/IPdfExportService.cs
public interface IPdfExportService
{
    void ExportDailySummaryToPdf(EmployeeDailySummary summary, string filePath);
}

// Services/Domain/PdfExportService.cs
public class PdfExportService : IPdfExportService
{
    public void ExportDailySummaryToPdf(EmployeeDailySummary summary, string filePath)
    {
        // PDF generation logic using iTextSharp or QuestPDF
    }
}
```

#### Step 2: Register in DI
```csharp
// App.xaml.cs
services.AddSingleton<IPdfExportService, PdfExportService>();
```

#### Step 3: Add to ViewModel
```csharp
// ViewModels/MainViewModel.cs
public class MainViewModel : ViewModelBase
{
    private readonly IPdfExportService _pdfExportService;

    public ICommand ExportToPdfCommand { get; }

    public MainViewModel(..., IPdfExportService pdfExportService)
    {
        _pdfExportService = pdfExportService;
        ExportToPdfCommand = new RelayCommand(_ => ExecuteExportToPdf());
    }

    private void ExecuteExportToPdf()
    {
        var saveDialog = new SaveFileDialog
        {
            Filter = "PDF files (*.pdf)|*.pdf"
        };

        if (saveDialog.ShowDialog() == true)
        {
            _pdfExportService.ExportDailySummaryToPdf(CurrentSummary, saveDialog.FileName);
        }
    }
}
```

#### Step 4: Add to View
```xml
<!-- Views/MainWindow.xaml -->
<Button Content="Export PDF"
        Command="{Binding ExportToPdfCommand}"
        IsEnabled="{Binding CurrentSummary, Converter={StaticResource NotNullConverter}}"/>
```

---

## 🎓 Key Principles

### 1. **Separation of Concerns**
Each layer has one responsibility:
- Infrastructure → External communication
- Services → Business logic
- ViewModels → UI state
- Views → Visual presentation

### 2. **Dependency Inversion**
Depend on abstractions (interfaces), not concrete classes:
```csharp
// ✅ GOOD
public MainViewModel(IApiService apiService) { }

// ❌ BAD
public MainViewModel(ApiService apiService) { }
```

### 3. **Single Responsibility**
Each class does one thing:
```csharp
// ✅ GOOD: MapService only handles map
public class MapService : IMapService { }

// ❌ BAD: MapService handles map + employees + export
public class MapService : IMapService, IEmployeeService, IExportService { }
```

### 4. **Testability**
All dependencies are interfaces → easy to mock:
```csharp
// Test example
[Test]
public void WhenEmployeeUpdated_ShouldCallMapService()
{
    var mockMapService = new Mock<IMapService>();
    var viewModel = new MainViewModel(mockMapService.Object);

    viewModel.OnLocationUpdate(employee);

    mockMapService.Verify(m => m.UpdateEmployeeMarkerAsync(employee), Times.Once);
}
```

---

## 📚 Summary

| Layer          | Purpose                  | Depends On        | Used By          |
|----------------|--------------------------|-------------------|------------------|
| Views          | UI (XAML)                | ViewModels        | User             |
| ViewModels     | UI Logic                 | Services          | Views            |
| Services       | Business Logic           | Infrastructure    | ViewModels       |
| Infrastructure | External Communication   | Nothing           | Services         |

**Rule of Thumb:** Dependencies flow **downward only**, never upward!

---

Generated for ConvoyAdmin WPF Application
Version: 2.0 (Refactored Architecture)
Date: 2025-12-04
