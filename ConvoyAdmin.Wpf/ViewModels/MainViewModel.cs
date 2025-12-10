using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32; 
using ConvoyAdmin.Wpf.Models;
using ConvoyAdmin.Wpf.Services;

namespace ConvoyAdmin.Wpf.ViewModels;

/// <summary>
/// Main ViewModel for the employee tracking application
/// Manages real-time tracking, historical data, and UI state
/// </summary>
public class MainViewModel : ViewModelBase, IDisposable
{
    // Services
    private readonly SignalRService _signalRService;
    private readonly ApiService _apiService;
    private readonly VisitCalculationService _visitCalculationService;
    private readonly CsvExportService _csvExportService;

    // Reference to map control (set from MainWindow)
    public Action<string, object>? ExecuteMapJavaScript { get; set; }

    // Flag to track if map is ready
    private bool _isMapReady = false;

    // Buffer for location updates received before map is ready
    private readonly Queue<(Employee employee, LocationPoint location)> _pendingLocationUpdates = new();

    // Collections
    private ObservableCollection<Employee> _allEmployees = new();
    private ObservableCollection<Employee> _filteredEmployees = new();
    private ObservableCollection<Visit> _visits = new();

    // Selected items
    private Employee? _selectedEmployee;
    private EmployeeDailySummary? _currentSummary;

    // Filter properties
    private string _searchText = string.Empty;
    private DateTime? _fromDate;
    private DateTime? _toDate;

    // Mode tracking
    private bool _isRealtimeMode = true;
    private bool _isLoading;
    private string _statusMessage = "Initializing...";
    private string _connectionStatus = "Disconnected";

    // Commands
    public ICommand SearchCommand { get; }
    public ICommand ClearFilterCommand { get; }
    public ICommand ShowFullRouteCommand { get; }
    public ICommand ExportToCsvCommand { get; }
    public ICommand CenterOnEmployeeCommand { get; }

    public MainViewModel(
        SignalRService signalRService,
        ApiService apiService,
        VisitCalculationService visitCalculationService,
        CsvExportService csvExportService)
    {
        _signalRService = signalRService ?? throw new ArgumentNullException(nameof(signalRService));
        _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));
        _visitCalculationService = visitCalculationService ?? throw new ArgumentNullException(nameof(visitCalculationService));
        _csvExportService = csvExportService ?? throw new ArgumentNullException(nameof(csvExportService));

        // Initialize commands
        SearchCommand = new RelayCommand(async _ => await ExecuteSearchAsync(), _ => !IsLoading);
        ClearFilterCommand = new RelayCommand(_ => ExecuteClearFilter(), _ => !IsLoading);
        ShowFullRouteCommand = new RelayCommand(async _ => await ExecuteShowFullRouteAsync(), _ => SelectedEmployee != null && !IsLoading);
        ExportToCsvCommand = new RelayCommand(_ => ExecuteExportToCsv(), _ => CurrentSummary != null);
        CenterOnEmployeeCommand = new RelayCommand<Employee>(ExecuteCenterOnEmployee);

        // Subscribe to SignalR events
        _signalRService.LocationUpdateReceived += OnLocationUpdateReceived;
        _signalRService.ConnectionStateChanged += OnConnectionStateChanged;
    }

    // ====================================
    // PROPERTIES
    // ====================================

    public ObservableCollection<Employee> FilteredEmployees
    {
        get => _filteredEmployees;
        set => SetProperty(ref _filteredEmployees, value);
    }

    public ObservableCollection<Visit> Visits
    {
        get => _visits;
        set => SetProperty(ref _visits, value);
    }

    public Employee? SelectedEmployee
    {
        get => _selectedEmployee;
        set
        {
            if (SetProperty(ref _selectedEmployee, value))
            {
                OnEmployeeSelected();
            }
        }
    }

    public EmployeeDailySummary? CurrentSummary
    {
        get => _currentSummary;
        set => SetProperty(ref _currentSummary, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public DateTime? FromDate
    {
        get => _fromDate;
        set => SetProperty(ref _fromDate, value);
    }

    public DateTime? ToDate
    {
        get => _toDate;
        set => SetProperty(ref _toDate, value);
    }

    public bool IsRealtimeMode
    {
        get => _isRealtimeMode;
        set => SetProperty(ref _isRealtimeMode, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public string ConnectionStatus
    {
        get => _connectionStatus;
        set => SetProperty(ref _connectionStatus, value);
    }

    // Computed properties
    public int OnlineEmployeesCount => _allEmployees.Count(e => e.IsOnline);
    public int TotalEmployeesCount => _allEmployees.Count;

    // ====================================
    // INITIALIZATION
    // ====================================

    /// <summary>
    /// Initializes the application - connects to SignalR and loads initial data
    /// Called from MainWindow after map is ready
    /// </summary>
    public async Task InitializeAsync()
    {
        try
        {
            IsLoading = true;
            StatusMessage = "Connecting to server...";

            // Load all employees
            await LoadEmployeesAsync();

            // Connect to SignalR
            await _signalRService.ConnectAsync();

            // Load latest locations to initialize map
            await LoadLatestLocationsAsync();

            IsRealtimeMode = true;
            StatusMessage = $"Connected - Tracking {OnlineEmployeesCount} employees";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Initialization failed: {ex.Message}";
            MessageBox.Show($"Failed to initialize: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Loads all employees from API
    /// </summary>
    private async Task LoadEmployeesAsync()
    {
        var employees = await _apiService.GetAllEmployeesAsync();
        _allEmployees = new ObservableCollection<Employee>(employees);
        FilteredEmployees = new ObservableCollection<Employee>(_allEmployees);
        OnPropertyChanged(nameof(TotalEmployeesCount));
    }

    /// <summary>
    /// Loads latest locations for all employees and displays on map
    /// </summary>
    private async Task LoadLatestLocationsAsync()
    {
        try
        {
            var latestLocations = await _apiService.GetLatestLocationsAsync();

            if (latestLocations.Count == 0)
            {
                // No latest locations available - will wait for SignalR updates
                StatusMessage = "Waiting for real-time location updates...";
                return;
            }

            foreach (var kvp in latestLocations)
            {
                var employee = _allEmployees.FirstOrDefault(e => e.Id == kvp.Key);
                if (employee != null)
                {
                    employee.CurrentLocation = kvp.Value;
                    employee.LastUpdateTime = kvp.Value.Timestamp;

                    // Add marker to map
                    UpdateEmployeeMarkerOnMap(employee);
                }
            }

            OnPropertyChanged(nameof(OnlineEmployeesCount));
        }
        catch (Exception ex)
        {
            // Non-critical error - real-time updates will work via SignalR
            StatusMessage = "Could not load latest locations - waiting for real-time updates";
            System.Diagnostics.Debug.WriteLine($"LoadLatestLocations error: {ex.Message}");
        }
    }

    // ====================================
    // REAL-TIME UPDATES (SignalR)
    // ====================================

    /// <summary>
    /// Handles location updates from SignalR
    /// NOTE: This runs on background thread - must use Dispatcher for UI updates
    /// </summary>
    private void OnLocationUpdateReceived(object? sender, LocationUpdateDto locationUpdate)
    {
        System.Diagnostics.Debug.WriteLine($"[ViewModel] 🔔 Location update received: UserId={locationUpdate.UserId}, Lat={locationUpdate.Latitude}, Lng={locationUpdate.Longitude}");

        // Marshal to UI thread
        Application.Current.Dispatcher.Invoke(() =>
        {
            System.Diagnostics.Debug.WriteLine($"[ViewModel] On UI thread, processing update for UserId={locationUpdate.UserId}");

            // Find employee
            var employee = _allEmployees.FirstOrDefault(e => e.Id == locationUpdate.UserId);
            if (employee == null)
            {
                System.Diagnostics.Debug.WriteLine($"[ViewModel] ⚠️ Employee not found for UserId={locationUpdate.UserId}");
                return;
            }

            System.Diagnostics.Debug.WriteLine($"[ViewModel] Found employee: {employee.FullName}");

            // Update employee location
            employee.CurrentLocation = new LocationPoint
            {
                UserId = locationUpdate.UserId,
                Latitude = locationUpdate.Latitude,
                Longitude = locationUpdate.Longitude,
                Timestamp = locationUpdate.Timestamp,
                Speed = locationUpdate.Speed,
                Accuracy = locationUpdate.Accuracy
            };
            employee.LastUpdateTime = locationUpdate.Timestamp;

            System.Diagnostics.Debug.WriteLine($"[ViewModel] Employee location updated. IsRealtimeMode={IsRealtimeMode}");

            // Update map marker if in realtime mode
            if (IsRealtimeMode)
            {
                UpdateEmployeeMarkerOnMap(employee);
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[ViewModel] ⚠️ Not in realtime mode, skipping map update");
            }

            // Update counts
            OnPropertyChanged(nameof(OnlineEmployeesCount));
        });
    }

    /// <summary>
    /// Handles SignalR connection state changes
    /// </summary>
    private void OnConnectionStateChanged(object? sender, ConnectionStateChangedEventArgs e)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            ConnectionStatus = $"{e.State}: {e.Message}";
        });
    }

    // ====================================
    // SEARCH AND FILTERING
    // ====================================

    /// <summary>
    /// Executes search based on filter criteria
    /// If dates are provided, switches to history mode
    /// Otherwise, filters employee list
    /// </summary>
    private async Task ExecuteSearchAsync()
    {
        try
        {
            IsLoading = true;

            // Check if this is a historical search (dates provided)
            if (FromDate.HasValue && ToDate.HasValue)
            {
                // History mode
                if (SelectedEmployee == null)
                {
                    StatusMessage = "Please select an employee for historical view";
                    return;
                }

                await LoadHistoricalDataAsync(SelectedEmployee, FromDate.Value, ToDate.Value);
            }
            else
            {
                // Filter employee list by search text
                FilterEmployeeList();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Search failed: {ex.Message}";
            MessageBox.Show($"Search failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Filters employee list based on search text
    /// </summary>
    private void FilterEmployeeList()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            FilteredEmployees = new ObservableCollection<Employee>(_allEmployees);
        }
        else
        {
            var searchLower = SearchText.ToLower();
            var filtered = _allEmployees.Where(e =>
                e.FirstName.ToLower().Contains(searchLower) ||
                e.LastName.ToLower().Contains(searchLower) ||
                e.FullName.ToLower().Contains(searchLower)
            ).ToList();

            FilteredEmployees = new ObservableCollection<Employee>(filtered);
        }

        StatusMessage = $"Showing {FilteredEmployees.Count} of {TotalEmployeesCount} employees";
    }

    /// <summary>
    /// Clears all filters and returns to realtime mode
    /// </summary>
    private async void ExecuteClearFilter()
    {
        SearchText = string.Empty;
        FromDate = null;
        ToDate = null;
        SelectedEmployee = null;
        CurrentSummary = null;
        //Visits.Clear();

        FilteredEmployees = new ObservableCollection<Employee>(_allEmployees);

        // Switch back to realtime mode
        IsRealtimeMode = true;
        ExecuteMapJavaScript?.Invoke("switchToRealtimeMode", new { });

        StatusMessage = "Reloading latest locations...";

        // Reload latest locations on UI thread
        try
        {
            await LoadLatestLocationsAsync();
            StatusMessage = $"Real-time mode - Tracking {OnlineEmployeesCount} employees";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Failed to reload locations: {ex.Message}";
        }
    }

    // ====================================
    // HISTORICAL DATA
    // ====================================

    /// <summary>
    /// Loads historical location data for selected employee and date range
    /// </summary>
    private async Task LoadHistoricalDataAsync(Employee employee, DateTime fromDate, DateTime toDate)
    {
        StatusMessage = $"Loading historical data for {employee.FullName}...";

        // Fetch location points
        var locationPoints = await _apiService.GetEmployeeLocationsAsync(employee.Id, fromDate, toDate);

        if (locationPoints.Count == 0)
        {
            StatusMessage = "No location data found for selected period";
            MessageBox.Show("No location data found for selected employee and date range.", "No Data", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        // Calculate visits
        var summary = _visitCalculationService.CalculateDailySummary(
            employee.Id,
            employee.FullName,
            fromDate,
            locationPoints);

        CurrentSummary = summary;
        Visits = new ObservableCollection<Visit>(summary.Visits);

        // Switch to history mode
        IsRealtimeMode = false;

        // Display route on map
        DisplayHistoricalRouteOnMap(locationPoints, summary.Visits);

        StatusMessage = $"Historical view: {summary.VisitsCount} visits, {summary.TotalTimeFormatted} total time";
    }

    /// <summary>
    /// Displays historical route and visits on map
    /// </summary>
    private void DisplayHistoricalRouteOnMap(List<LocationPoint> points, List<Visit> visits)
    {
        // Prepare data for JavaScript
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

        ExecuteMapJavaScript?.Invoke("showHistoricalRoute", new { points = mapPoints, visits = mapVisits });
    }

    /// <summary>
    /// Shows full route for selected employee (button click)
    /// </summary>
    private async Task ExecuteShowFullRouteAsync()
    {
        if (SelectedEmployee == null)
            return;

        // If no dates selected, use today
        var from = FromDate ?? DateTime.Today;
        var to = ToDate ?? DateTime.Today;

        FromDate = from;
        ToDate = to;

        await LoadHistoricalDataAsync(SelectedEmployee, from, to);
    }

    // ====================================
    // EMPLOYEE SELECTION
    // ====================================

    /// <summary>
    /// Called when employee is selected from list
    /// </summary>
    private void OnEmployeeSelected()
    {
        if (SelectedEmployee == null)
            return;

        // Center map on selected employee in real-time mode
        if (IsRealtimeMode)
        {
            if (SelectedEmployee.CurrentLocation != null)
            {
                ExecuteCenterOnEmployee(SelectedEmployee);
            }
            else
            {
                // If no current location, try to load latest location
                StatusMessage = $"Loading location for {SelectedEmployee.FullName}...";
                _ = Task.Run(async () =>
                {
                    try
                    {
                        var locations = await _apiService.GetLatestLocationsAsync();
                        if (locations.TryGetValue(SelectedEmployee.Id, out var location))
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                SelectedEmployee.CurrentLocation = location;
                                SelectedEmployee.LastUpdateTime = location.Timestamp;
                                UpdateEmployeeMarkerOnMap(SelectedEmployee);
                                ExecuteCenterOnEmployee(SelectedEmployee);
                                StatusMessage = $"Showing {SelectedEmployee.FullName}";
                            });
                        }
                        else
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                StatusMessage = $"No location available for {SelectedEmployee.FullName}";
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            StatusMessage = $"Failed to load location: {ex.Message}";
                        });
                    }
                });
            }
        }
    }

    /// <summary>
    /// Centers map on employee location
    /// </summary>
    private void ExecuteCenterOnEmployee(Employee? employee)
    {
        if (employee?.CurrentLocation == null)
            return;

        ExecuteMapJavaScript?.Invoke("centerOnEmployee", new { employeeId = employee.Id });
        ExecuteMapJavaScript?.Invoke("highlightMarker", new { employeeId = employee.Id });
    }

    // ====================================
    // MAP INTERACTION
    // ====================================

    /// <summary>
    /// Updates employee marker on map
    /// If map is not ready yet, queues the update
    /// </summary>
    private void UpdateEmployeeMarkerOnMap(Employee employee)
    {
        if (employee.CurrentLocation == null)
        {
            System.Diagnostics.Debug.WriteLine($"[MAP] Cannot update marker for {employee.FullName} - no location");
            return;
        }

        System.Diagnostics.Debug.WriteLine($"[MAP] Updating marker for {employee.FullName} (ID: {employee.Id}) at {employee.CurrentLocation.Latitude}, {employee.CurrentLocation.Longitude}");

        // If map is not ready, queue the update
        if (!_isMapReady)
        {
            System.Diagnostics.Debug.WriteLine($"[MAP] ⏳ Map not ready, queuing update for {employee.FullName}");
            _pendingLocationUpdates.Enqueue((employee, employee.CurrentLocation));
            return;
        }

        ExecuteMapJavaScript?.Invoke("updateEmployeeMarker", new
        {
            employeeId = employee.Id,
            lat = employee.CurrentLocation.Latitude,
            lng = employee.CurrentLocation.Longitude,
            name = employee.FullName,
            speed = employee.CurrentLocation.Speed ?? 0
        });
    }

    /// <summary>
    /// Called when map is ready (from MainWindow)
    /// Processes all pending location updates
    /// </summary>
    public void OnMapReady()
    {
        System.Diagnostics.Debug.WriteLine($"[MAP] ✅ Map is ready! Processing {_pendingLocationUpdates.Count} pending updates");

        _isMapReady = true;

        // Process all pending location updates
        while (_pendingLocationUpdates.Count > 0)
        {
            var (employee, location) = _pendingLocationUpdates.Dequeue();

            System.Diagnostics.Debug.WriteLine($"[MAP] Processing pending update for {employee.FullName}");

            ExecuteMapJavaScript?.Invoke("updateEmployeeMarker", new
            {
                employeeId = employee.Id,
                lat = location.Latitude,
                lng = location.Longitude,
                name = employee.FullName,
                speed = location.Speed ?? 0
            });
        }

        System.Diagnostics.Debug.WriteLine($"[MAP] All pending updates processed");
    }

    /// <summary>
    /// Handles marker click events from JavaScript
    /// </summary>
    public void OnMapMarkerClicked(int employeeId)
    {
        var employee = _allEmployees.FirstOrDefault(e => e.Id == employeeId);
        if (employee != null)
        {
            SelectedEmployee = employee;
        }
    }

    // ====================================
    // EXPORT
    // ====================================

    /// <summary>
    /// Exports current summary to CSV
    /// </summary>
    private void ExecuteExportToCsv()
    {
        if (CurrentSummary == null)
            return;

        try
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = _csvExportService.GenerateSuggestedFileName(
                    CurrentSummary.EmployeeName,
                    CurrentSummary.Date,
                    "daily")
            };

            if (saveDialog.ShowDialog() == true)
            {
                _csvExportService.ExportDailySummaryToCsv(CurrentSummary, saveDialog.FileName);
                StatusMessage = $"Report exported to {saveDialog.FileName}";
                MessageBox.Show("Report exported successfully!", "Export Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // ====================================
    // CLEANUP
    // ====================================

    public void Dispose()
    {
        _signalRService.LocationUpdateReceived -= OnLocationUpdateReceived;
        _signalRService.ConnectionStateChanged -= OnConnectionStateChanged;
        _signalRService.Dispose();
    }
}
