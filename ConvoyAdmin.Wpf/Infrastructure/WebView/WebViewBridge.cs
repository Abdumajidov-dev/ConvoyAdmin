using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace ConvoyAdmin.Wpf.Infrastructure.WebView;

/// <summary>
/// WebView2 communication bridge implementation
/// Handles all low-level WebView2 interactions
/// </summary>
public class WebViewBridge : IWebViewBridge
{
    private readonly WebView2 _webView;
    private bool _isReady = false;

    public event EventHandler? MapReady;
    public event EventHandler<int>? MarkerClicked;

    public bool IsReady => _isReady;

    public WebViewBridge(WebView2 webView)
    {
        _webView = webView ?? throw new ArgumentNullException(nameof(webView));
    }

    /// <summary>
    /// Initializes WebView2 and loads map HTML
    /// </summary>
    public async Task InitializeAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("[WebViewBridge] Starting initialization...");

            // Ensure WebView2 runtime is initialized
            await _webView.EnsureCoreWebView2Async(null);

            System.Diagnostics.Debug.WriteLine("[WebViewBridge] ✅ CoreWebView2 initialized");

            // Enable DevTools for debugging
            _webView.CoreWebView2.Settings.AreDevToolsEnabled = true;

            // Register message handler
            _webView.CoreWebView2.WebMessageReceived += OnWebMessageReceived;

            // Register navigation events for debugging
            _webView.CoreWebView2.NavigationStarting += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"[WebViewBridge] Navigation starting to: {e.Uri}");
            };

            _webView.CoreWebView2.NavigationCompleted += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"[WebViewBridge] Navigation completed. Success: {e.IsSuccess}");
                if (!e.IsSuccess)
                {
                    System.Diagnostics.Debug.WriteLine($"[WebViewBridge] ❌ Navigation failed! Error: {e.WebErrorStatus}");
                }
            };

            // Load map HTML file
            var htmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "map.html");

            System.Diagnostics.Debug.WriteLine($"[WebViewBridge] Loading map from: {htmlPath}");

            if (!File.Exists(htmlPath))
            {
                throw new FileNotFoundException($"Map HTML file not found at: {htmlPath}");
            }

            var uri = new Uri(htmlPath).AbsoluteUri;
            _webView.CoreWebView2.Navigate(uri);

            System.Diagnostics.Debug.WriteLine("[WebViewBridge] ✅ Initialization complete");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[WebViewBridge] ❌ Initialization failed: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Executes JavaScript function with serialized parameters
    /// </summary>
    public async Task ExecuteJavaScriptAsync(string functionName, object parameters)
    {
        if (!_isReady)
        {
            System.Diagnostics.Debug.WriteLine($"[WebViewBridge] Map not ready, cannot call {functionName}");
            return;
        }

        if (_webView.CoreWebView2 == null)
        {
            System.Diagnostics.Debug.WriteLine($"[WebViewBridge] WebView2 not initialized");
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

            System.Diagnostics.Debug.WriteLine($"[WebViewBridge] Executing: {script}");

            // Execute asynchronously
            await _webView.CoreWebView2.ExecuteScriptAsync(script);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[WebViewBridge] Error executing JavaScript: {ex.Message}");
        }
    }

    /// <summary>
    /// Handles messages from JavaScript
    /// </summary>
    private void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        try
        {
            // JavaScript sends object directly via postMessage
            var jsonString = e.WebMessageAsJson;
            System.Diagnostics.Debug.WriteLine($"[WebViewBridge] Received message: {jsonString}");

            // Deserialize to message object
            var message = JsonSerializer.Deserialize<JavaScriptMessage>(jsonString);

            if (message == null)
                return;

            // Route message to appropriate event
            switch (message.Event)
            {
                case "MapReady":
                    System.Diagnostics.Debug.WriteLine("[WebViewBridge] ✅ Map is ready");
                    _isReady = true;
                    MapReady?.Invoke(this, EventArgs.Empty);
                    break;

                case "MarkerClicked":
                    if (message.Data != null && message.Data.TryGetValue("employeeId", out var employeeIdObj))
                    {
                        if (employeeIdObj is JsonElement element && element.TryGetInt32(out int employeeId))
                        {
                            System.Diagnostics.Debug.WriteLine($"[WebViewBridge] Marker clicked: {employeeId}");
                            MarkerClicked?.Invoke(this, employeeId);
                        }
                    }
                    break;

                default:
                    System.Diagnostics.Debug.WriteLine($"[WebViewBridge] Unknown event: {message.Event}");
                    break;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[WebViewBridge] Error handling web message: {ex.Message}");
        }
    }
}
