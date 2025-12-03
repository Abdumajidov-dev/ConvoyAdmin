using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR.Client;
using ConvoyAdmin.Wpf.Models;

namespace ConvoyAdmin.Wpf.Services;

/// <summary>
/// Service for managing SignalR real-time connection to the Convoy backend
/// Handles connection lifecycle, automatic reconnection, and location updates
/// </summary>
public class SignalRService : IDisposable
{
    private HubConnection? _hubConnection;
    private readonly string _hubUrl;
    private readonly string _authToken;
    private bool _isDisposed;

    /// <summary>
    /// Event fired when a new location update is received from any employee
    /// This is called on a background thread - UI updates must use Dispatcher
    /// </summary>
    public event EventHandler<LocationUpdateDto>? LocationUpdateReceived;

    /// <summary>
    /// Event fired when connection state changes
    /// </summary>
    public event EventHandler<ConnectionStateChangedEventArgs>? ConnectionStateChanged;

    /// <summary>
    /// Current connection state
    /// </summary>
    public HubConnectionState ConnectionState =>
        _hubConnection?.State ?? HubConnectionState.Disconnected;

    public SignalRService(string hubUrl, string authToken)
    {
        _hubUrl = hubUrl ?? throw new ArgumentNullException(nameof(hubUrl));
        _authToken = authToken ?? throw new ArgumentNullException(nameof(authToken));
    }

    /// <summary>
    /// Connects to SignalR hub and joins the Admin group
    /// CRITICAL: Must join Admin group to receive location broadcasts
    /// </summary>
    public async Task ConnectAsync()
    {
        if (_hubConnection != null)
        {
            await DisconnectAsync();
        }

        // Build hub connection with authentication and auto-reconnect
        _hubConnection = new HubConnectionBuilder()
            .WithUrl(_hubUrl, options =>
            {
                // Add JWT token to connection
                options.AccessTokenProvider = () => Task.FromResult<string?>(_authToken);
            })
            .WithAutomaticReconnect(new[] { TimeSpan.Zero, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10) })
            .Build();

        // Register event handlers
        RegisterEventHandlers();

        // Register SignalR method handlers
        RegisterSignalRMethods();

        try
        {
            // Start connection
            await _hubConnection.StartAsync();
            OnConnectionStateChanged("Connected");

            // CRITICAL: Join Admin group to receive location broadcasts
            await JoinAdminGroupAsync();
        }
        catch (Exception ex)
        {
            OnConnectionStateChanged($"Connection failed: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Disconnects from SignalR hub and leaves Admin group
    /// </summary>
    public async Task DisconnectAsync()
    {
        if (_hubConnection == null)
            return;

        try
        {
            // Leave Admin group before disconnecting
            if (_hubConnection.State == HubConnectionState.Connected)
            {
                await _hubConnection.InvokeAsync("LeaveAdminGroup");
            }

            await _hubConnection.StopAsync();
            OnConnectionStateChanged("Disconnected");
        }
        catch (Exception ex)
        {
            OnConnectionStateChanged($"Disconnect error: {ex.Message}");
        }
        finally
        {
            await _hubConnection.DisposeAsync();
            _hubConnection = null;
        }
    }

    /// <summary>
    /// Joins the Admin group to receive location broadcasts
    /// Must be called after connection and after every reconnection
    /// </summary>
    private async Task JoinAdminGroupAsync()
    {
        if (_hubConnection?.State != HubConnectionState.Connected)
            return;

        try
        {
            await _hubConnection.InvokeAsync("JoinAdminGroup");
            OnConnectionStateChanged("Joined Admin group");
        }
        catch (Exception ex)
        {
            OnConnectionStateChanged($"Failed to join Admin group: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Registers connection lifecycle event handlers
    /// </summary>
    private void RegisterEventHandlers()
    {
        if (_hubConnection == null)
            return;

        _hubConnection.Closed += OnConnectionClosed;
        _hubConnection.Reconnecting += OnReconnecting;
        _hubConnection.Reconnected += OnReconnected;
    }

    /// <summary>
    /// Registers SignalR method handlers for incoming messages
    /// </summary>
    private void RegisterSignalRMethods()
    {
        if (_hubConnection == null)
            return;

        System.Diagnostics.Debug.WriteLine("[SignalR] Registering method handlers...");

        // Listen for location updates from employees
        // This is broadcast to Admin group only when any employee sends location
        // Backend sends: { userId, latitude, longitude, timestamp, speed, accuracy }
        _hubConnection.On<LocationUpdateDto>("LocationUpdated", (update) =>
        {
            System.Diagnostics.Debug.WriteLine($"[SignalR] ✅ LocationUpdated received: UserId={update.UserId}, Lat={update.Latitude}, Lng={update.Longitude}, Time={update.Timestamp}");
            OnLocationUpdated(update);
        });

        // Optional: Listen for confirmation messages
        _hubConnection.On<string>("AdminGroupJoined", (message) =>
        {
            System.Diagnostics.Debug.WriteLine($"[SignalR] ✅ AdminGroupJoined: {message}");
            OnConnectionStateChanged($"Admin confirmation: {message}");
        });

        System.Diagnostics.Debug.WriteLine("[SignalR] Method handlers registered successfully");
    }

    /// <summary>
    /// Handles incoming location updates from SignalR
    /// NOTE: This runs on a background thread
    /// </summary>
    private void OnLocationUpdated(LocationUpdateDto locationUpdate)
    {
        // Raise event for ViewModel to handle
        // ViewModel must use Dispatcher.Invoke for UI updates
        LocationUpdateReceived?.Invoke(this, locationUpdate);
    }

    /// <summary>
    /// Handles connection closed event
    /// </summary>
    private Task OnConnectionClosed(Exception? exception)
    {
        var message = exception != null
            ? $"Connection lost: {exception.Message}"
            : "Connection closed";

        OnConnectionStateChanged(message);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Handles reconnecting event
    /// </summary>
    private Task OnReconnecting(Exception? exception)
    {
        var message = exception != null
            ? $"Reconnecting: {exception.Message}"
            : "Reconnecting...";

        OnConnectionStateChanged(message);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Handles reconnected event
    /// CRITICAL: Must rejoin Admin group after reconnection
    /// </summary>
    private Task OnReconnected(string? connectionId)
    {
        OnConnectionStateChanged($"Reconnected (ID: {connectionId})");

        // CRITICAL: Rejoin Admin group after reconnection
        // Without this, we won't receive location updates after reconnect
        _ = Task.Run(async () =>
        {
            try
            {
                await JoinAdminGroupAsync();
            }
            catch (Exception ex)
            {
                OnConnectionStateChanged($"Failed to rejoin Admin group: {ex.Message}");
            }
        });

        return Task.CompletedTask;
    }

    /// <summary>
    /// Raises connection state changed event
    /// </summary>
    private void OnConnectionStateChanged(string message)
    {
        ConnectionStateChanged?.Invoke(this, new ConnectionStateChangedEventArgs
        {
            State = ConnectionState,
            Message = message,
            Timestamp = DateTime.Now
        });
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        // Disconnect synchronously on dispose
        if (_hubConnection != null)
        {
            try
            {
                DisconnectAsync().GetAwaiter().GetResult();
            }
            catch
            {
                // Suppress exceptions on dispose
            }
        }
    }
}

/// <summary>
/// Event args for connection state changes
/// </summary>
public class ConnectionStateChangedEventArgs : EventArgs
{
    public HubConnectionState State { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}
