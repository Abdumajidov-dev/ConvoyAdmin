using System;

namespace ConvoyAdmin.Wpf.Models;

/// <summary>
/// Represents a single GPS location point
/// </summary>
public class LocationPoint
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime Timestamp { get; set; } // UTC
    public double? Speed { get; set; } // km/h
    public double? Accuracy { get; set; } // meters

    /// <summary>
    /// Creates a copy of this location point
    /// </summary>
    public LocationPoint Clone()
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
