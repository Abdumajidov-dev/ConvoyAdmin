using System;
using System.Collections.Generic;
using System.Linq;

namespace ConvoyAdmin.Wpf.Models;

/// <summary>
/// Daily summary report for an employee including all visits and statistics
/// </summary>
public class EmployeeDailySummary
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public List<Visit> Visits { get; set; } = new();
    public List<LocationPoint> AllPoints { get; set; } = new();

    /// <summary>
    /// Total time spent at all visits
    /// </summary>
    public TimeSpan TotalTimeSpent => TimeSpan.FromTicks(Visits.Sum(v => v.Duration.Ticks));

    /// <summary>
    /// Total number of visits
    /// </summary>
    public int VisitsCount => Visits.Count;

    /// <summary>
    /// Formatted total time (e.g., "5h 42m")
    /// </summary>
    public string TotalTimeFormatted
    {
        get
        {
            var total = TotalTimeSpent;
            if (total.TotalHours >= 1)
                return $"{(int)total.TotalHours}h {total.Minutes}m";
            else if (total.TotalMinutes >= 1)
                return $"{(int)total.TotalMinutes}m";
            else
                return $"{(int)total.TotalSeconds}s";
        }
    }

    /// <summary>
    /// First location timestamp
    /// </summary>
    public DateTime? FirstLocationTime => AllPoints.OrderBy(p => p.Timestamp).FirstOrDefault()?.Timestamp;

    /// <summary>
    /// Last location timestamp
    /// </summary>
    public DateTime? LastLocationTime => AllPoints.OrderByDescending(p => p.Timestamp).FirstOrDefault()?.Timestamp;
}
