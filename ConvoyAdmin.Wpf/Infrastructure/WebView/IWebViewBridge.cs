using System;
using System.Threading.Tasks;

namespace ConvoyAdmin.Wpf.Infrastructure.WebView;

/// <summary>
/// Abstraction for WebView2 communication
/// Separates WebView2 specifics from business logic
/// </summary>
public interface IWebViewBridge
{
    /// <summary>
    /// Event raised when map is ready to receive commands
    /// </summary>
    event EventHandler? MapReady;

    /// <summary>
    /// Event raised when user clicks on a marker
    /// </summary>
    event EventHandler<int>? MarkerClicked;

    /// <summary>
    /// Executes JavaScript function with parameters
    /// </summary>
    /// <param name="functionName">JavaScript function name</param>
    /// <param name="parameters">Parameters object to serialize</param>
    Task ExecuteJavaScriptAsync(string functionName, object parameters);

    /// <summary>
    /// Initializes WebView2 control
    /// </summary>
    Task InitializeAsync();

    /// <summary>
    /// Checks if WebView2 is ready
    /// </summary>
    bool IsReady { get; }
}
