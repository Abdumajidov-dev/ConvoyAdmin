using System;

namespace ConvoyAdmin.Wpf.Models;

/// <summary>
/// Represents an employee/driver in the system
/// </summary>
public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Full name for display purposes
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>
    /// Current location (for real-time tracking)
    /// </summary>
    public LocationPoint? CurrentLocation { get; set; }

    /// <summary>
    /// Last update timestamp (for determining online/offline status)
    /// </summary>
    public DateTime? LastUpdateTime { get; set; }

    /// <summary>
    /// Indicates if employee is currently being tracked in real-time
    /// Consider online if last update was within 2 minutes
    /// </summary>
    public bool IsOnline => LastUpdateTime.HasValue &&
                           (DateTime.UtcNow - LastUpdateTime.Value).TotalMinutes < 2;
}
