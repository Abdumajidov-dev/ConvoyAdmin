using System;
using System.Threading.Tasks;
using ConvoyAdmin.Wpf.Models;

namespace ConvoyAdmin.Wpf.Services.RealTime;

/// <summary>
/// SignalR real-time communication abstraction
/// </summary>
public interface ISignalRService
{
    /// <summary>
    /// Event raised when location update is received from SignalR
    /// </summary>
    event EventHandler<LocationUpdateDto>? LocationUpdateReceived;

    /// <summary>
    /// Event raised when connection state changes
    /// </summary>
    event EventHandler<ConnectionStateChangedEventArgs>? ConnectionStateChanged;

    /// <summary>
    /// Connects to SignalR hub and joins Admin group
    /// </summary>
    Task ConnectAsync();

    /// <summary>
    /// Disconnects from SignalR hub
    /// </summary>
    Task DisconnectAsync();

    /// <summary>
    /// Gets current connection state
    /// </summary>
    string ConnectionState { get; }
}

/// <summary>
/// Event args for connection state changes
/// </summary>
public class ConnectionStateChangedEventArgs : EventArgs
{
    public string State { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
