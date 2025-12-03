using System;
using System.Collections.Generic;

namespace ConvoyAdmin.Wpf.Models;

/// <summary>
/// Represents a visit (dwell time) at a specific location
/// A visit is defined as staying within 30 meters for a period of time
/// </summary>
public class Visit
{
    public int VisitNumber { get; set; }
    public double CenterLatitude { get; set; }
    public double CenterLongitude { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    /// <summary>
    /// All location points that belong to this visit
    /// </summary>
    public List<LocationPoint> Points { get; set; } = new();

    /// <summary>
    /// Duration of the visit
    /// </summary>
    public TimeSpan Duration => EndTime - StartTime;

    /// <summary>
    /// Formatted duration string (e.g., "1h 23m")
    /// </summary>
    public string DurationFormatted
    {
        get
        {
            var duration = Duration;
            if (duration.TotalHours >= 1)
                return $"{(int)duration.TotalHours}h {duration.Minutes}m";
            else if (duration.TotalMinutes >= 1)
                return $"{(int)duration.TotalMinutes}m";
            else
                return $"{(int)duration.TotalSeconds}s";
        }
    }

    /// <summary>
    /// Formatted time range (e.g., "09:30 - 10:45")
    /// </summary>
    public string TimeRange => $"{StartTime:HH:mm} - {EndTime:HH:mm}";
}
