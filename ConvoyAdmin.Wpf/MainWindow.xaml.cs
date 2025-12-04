using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using Microsoft.Web.WebView2.Core;
using ConvoyAdmin.Wpf.ViewModels;
using System.Text.Json.Serialization;

namespace ConvoyAdmin.Wpf;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// Code-behind handles WebView2 initialization and JavaScript interop
/// </summary>
public partial class MainWindow : Window
{
    private MainViewModel? _viewModel;
    private bool _isMapReady = false;

    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Window loaded event - initializes WebView2 and ViewModel
    /// </summary>
    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            // Get ViewModel from DataContext (set by App.xaml.cs)
            _viewModel = DataContext as MainViewModel;
            if (_viewModel == null)
            {
                MessageBox.Show("Failed to initialize ViewModel", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Initialize WebView2
            await InitializeWebView2Async();

            // Connect JavaScript execution delegate to ViewModel
            _viewModel.ExecuteMapJavaScript = ExecuteJavaScript;

            // Initialize ViewModel (connects to SignalR, loads data)
            await _viewModel.InitializeAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Initialization failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Initializes WebView2 control and loads map HTML
    /// </summary>
    private async System.Threading.Tasks.Task InitializeWebView2Async()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("[WebView2] Starting initialization...");

            // Ensure WebView2 runtime is initialized
            await MapWebView.EnsureCoreWebView2Async(null);

            System.Diagnostics.Debug.WriteLine("[WebView2] ✅ CoreWebView2 initialized");

            // ENABLE DevTools for debugging (F12 to open)
            MapWebView.CoreWebView2.Settings.AreDevToolsEnabled = true;

            // Register navigation events for debugging
            MapWebView.CoreWebView2.NavigationStarting += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"[WebView2] Navigation starting to: {e.Uri}");
            };

            MapWebView.CoreWebView2.NavigationCompleted += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"[WebView2] Navigation completed. Success: {e.IsSuccess}, HttpStatusCode: {e.HttpStatusCode}");
                if (!e.IsSuccess)
                {
                    System.Diagnostics.Debug.WriteLine($"[WebView2] ❌ Navigation failed! Error: {e.WebErrorStatus}");
                }
            };

            MapWebView.CoreWebView2.DOMContentLoaded += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine("[WebView2] ✅ DOM Content Loaded");
            };

            // Register message handler for JavaScript -> C# communication
            MapWebView.CoreWebView2.WebMessageReceived += WebView2_WebMessageReceived;

            // Load map HTML file
            var htmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "map.html");

            System.Diagnostics.Debug.WriteLine($"[WebView2] Looking for map.html at: {htmlPath}");

            if (!File.Exists(htmlPath))
            {
                System.Diagnostics.Debug.WriteLine($"[WebView2] ❌ File not found!");
                MessageBox.Show($"Map HTML file not found at: {htmlPath}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            System.Diagnostics.Debug.WriteLine($"[WebView2] ✅ File exists, navigating...");

            // Navigate to map
            var uri = new Uri(htmlPath).AbsoluteUri;
            System.Diagnostics.Debug.WriteLine($"[WebView2] Navigating to: {uri}");
            MapWebView.CoreWebView2.Navigate(uri);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[WebView2] ❌ Exception: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"[WebView2] Stack trace: {ex.StackTrace}");
            MessageBox.Show($"Failed to initialize map: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            throw;
        }
    }

    /// <summary>
    /// Handles messages from JavaScript (e.g., marker clicks)
    /// </summary>
    private void WebView2_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        try
        {
            // JavaScript sends object directly via postMessage({ event: ..., data: ... })
            // WebMessageAsJson returns JSON string representation of that object
            var jsonString = e.WebMessageAsJson;
            System.Diagnostics.Debug.WriteLine($"[WebView2] Received message: {jsonString}");

            // Deserialize directly to JavaScriptMessage object
            var message = JsonSerializer.Deserialize<JavaScriptMessage>(jsonString);

            if (message == null)
                return;

            // Handle different event types from JavaScript
            switch (message.Event)
            {
                case "MapReady":
                    System.Diagnostics.Debug.WriteLine("[WebView2] ✅ Received MapReady event from JavaScript");
                    _isMapReady = true;

                    // Notify ViewModel that map is ready
                    _viewModel?.OnMapReady();
                    break;

                case "MarkerClicked":
                    if (message.Data != null && message.Data.TryGetValue("employeeId", out var employeeIdObj))
                    {
                        if (employeeIdObj is JsonElement element && element.TryGetInt32(out int employeeId))
                        {
                            // Notify ViewModel about marker click
                            _viewModel?.OnMapMarkerClicked(employeeId);
                        }
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error handling web message: {ex.Message}");
        }
    }

    /// <summary>
    /// Executes JavaScript function in the map
    /// Called from ViewModel to update map state
    /// </summary>
    private void ExecuteJavaScript(string functionName, object parameters)
    {
        if (!_isMapReady)
        {
            System.Diagnostics.Debug.WriteLine($"[JS] Map not ready yet, cannot call {functionName}");
            return;
        }

        if (MapWebView.CoreWebView2 == null)
        {
            System.Diagnostics.Debug.WriteLine($"[JS] WebView2 not initialized, cannot call {functionName}");
            return;
        }

        try
        {
            // Serialize parameters to JSON
            var json = JsonSerializer.Serialize(parameters, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            // Build JavaScript call
            var script = $"{functionName}({json});";

            System.Diagnostics.Debug.WriteLine($"[JS] Executing: {script}");

            // Execute asynchronously
            _ = MapWebView.CoreWebView2.ExecuteScriptAsync(script);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[JS] Error executing JavaScript: {ex.Message}");
        }
    }

    /// <summary>
    /// Window closing event - cleanup resources
    /// </summary>
    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        try
        {
            // Dispose ViewModel (disconnects SignalR)
            _viewModel?.Dispose();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error during cleanup: {ex.Message}");
        }
    }

    /// <summary>
    /// DTO for messages from JavaScript
    /// </summary>
    private class JavaScriptMessage
    {
        [JsonPropertyName("event")]
        public string Event { get; set; } = string.Empty;
        [JsonPropertyName("data")]
        public System.Collections.Generic.Dictionary<string, object>? Data { get; set; }
    }
}
