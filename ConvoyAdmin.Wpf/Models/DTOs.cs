using System;
using System.Collections.Generic;

namespace ConvoyAdmin.Wpf.Models;

/// <summary>
/// DTO for receiving real-time location updates via SignalR
/// Backend sends: { userId, latitude, longitude, timestamp, speed, accuracy }
/// </summary>
public class LocationUpdateDto
{
    // Backend sends with lowercase property names
    // SignalR automatically maps these
    public int UserId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime Timestamp { get; set; }
    public double? Speed { get; set; }
    public double? Accuracy { get; set; }
}

/// <summary>
/// DTO for API response when fetching users
/// Backend uses "Phone" not "PhoneNumber"
/// </summary>
public class UserResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Backend sends "Phone", not "PhoneNumber"
    public string Phone { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true; // Default to true if not sent
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// DTO for API response when fetching locations
/// Backend returns double values directly, not strings
/// </summary>
public class LocationResponseDto
{
    public int Id { get; set; }
    public int UserId { get; set; }

    // Backend sends these as double, not string
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public DateTime Timestamp { get; set; }

    // These can be null
    public double? Speed { get; set; }
    public double? Accuracy { get; set; }

    /// <summary>
    /// Converts DTO to domain model
    /// </summary>
    public LocationPoint ToLocationPoint()
    {
        return new LocationPoint
        {
            Id = this.Id,
            UserId = this.UserId,
            Latitude = this.Latitude,
            Longitude = this.Longitude,
            Timestamp = this.Timestamp,
            Speed = this.Speed,
            Accuracy = this.Accuracy
        };
    }
}

/// <summary>
/// Request DTO for fetching historical location data
/// </summary>
public class LocationHistoryRequest
{
    public int UserId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
}

/// <summary>
/// Response DTO for date-range endpoint
/// Backend returns: { userId, startDate, endDate, count, locations: [...] }
/// </summary>
public class DateRangeResponse
{
    public int UserId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Count { get; set; }
    public List<LocationResponseDto> Locations { get; set; } = new();
}

/// <summary>
/// Response DTO for all-users date endpoint
/// Backend returns: { date, userCount, totalLocations, users: [...] }
/// </summary>
public class AllUsersDateResponse
{
    public string Date { get; set; } = string.Empty;
    public int UserCount { get; set; }
    public int TotalLocations { get; set; }
    public List<UserLocationsGroup> Users { get; set; } = new();
}

/// <summary>
/// User locations group within AllUsersDateResponse
/// </summary>
public class UserLocationsGroup
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int LocationCount { get; set; }
    public List<LocationResponseDto> Locations { get; set; } = new();
}
