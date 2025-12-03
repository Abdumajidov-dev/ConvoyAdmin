using System;
using System.Collections.Generic;
using System.Linq;
using ConvoyAdmin.Wpf.Models;

namespace ConvoyAdmin.Wpf.Services;

/// <summary>
/// Service for calculating visits (dwell times) from location point data
/// A visit is defined as staying within 30 meters for a period of time
/// Time gaps more than 5 minutes start a new visit
/// </summary>
public class VisitCalculationService
{
    // Configuration constants
    private const double VISIT_RADIUS_METERS = 30.0;
    private const int MAX_TIME_GAP_MINUTES = 5;

    /// <summary>
    /// Calculates all visits from a list of location points for a single day
    /// Returns a list of Visit objects with dwell time information
    /// </summary>
    public List<Visit> CalculateVisits(List<LocationPoint> locationPoints)
    {
        if (locationPoints == null || locationPoints.Count == 0)
            return new List<Visit>();

        // Sort by timestamp to ensure chronological order
        var sortedPoints = locationPoints.OrderBy(p => p.Timestamp).ToList();

        var visits = new List<Visit>();
        Visit? currentVisit = null;
        int visitNumber = 1;

        foreach (var point in sortedPoints)
        {
            if (currentVisit == null)
            {
                // Start first visit
                currentVisit = StartNewVisit(point, visitNumber++);
            }
            else
            {
                // Check if this point belongs to current visit or starts a new one
                var timeGap = point.Timestamp - currentVisit.EndTime;
                var distanceFromCenter = CalculateDistanceInMeters(
                    currentVisit.CenterLatitude,
                    currentVisit.CenterLongitude,
                    point.Latitude,
                    point.Longitude);

                // Check if visit should end (time gap too large OR moved too far)
                if (timeGap.TotalMinutes > MAX_TIME_GAP_MINUTES || distanceFromCenter > VISIT_RADIUS_METERS)
                {
                    // End current visit and add to list
                    visits.Add(currentVisit);

                    // Start new visit
                    currentVisit = StartNewVisit(point, visitNumber++);
                }
                else
                {
                    // Continue current visit
                    AddPointToVisit(currentVisit, point);
                }
            }
        }

        // Add the last visit
        if (currentVisit != null)
        {
            visits.Add(currentVisit);
        }

        return visits;
    }

    /// <summary>
    /// Calculates daily summary including all visits and statistics
    /// </summary>
    public EmployeeDailySummary CalculateDailySummary(
        int employeeId,
        string employeeName,
        DateTime date,
        List<LocationPoint> locationPoints)
    {
        var visits = CalculateVisits(locationPoints);

        return new EmployeeDailySummary
        {
            EmployeeId = employeeId,
            EmployeeName = employeeName,
            Date = date.Date,
            Visits = visits,
            AllPoints = locationPoints
        };
    }

    /// <summary>
    /// Starts a new visit with the given point as the initial center
    /// </summary>
    private Visit StartNewVisit(LocationPoint point, int visitNumber)
    {
        return new Visit
        {
            VisitNumber = visitNumber,
            CenterLatitude = point.Latitude,
            CenterLongitude = point.Longitude,
            StartTime = point.Timestamp,
            EndTime = point.Timestamp,
            Points = new List<LocationPoint> { point.Clone() }
        };
    }

    /// <summary>
    /// Adds a point to an existing visit and updates visit properties
    /// Recalculates center as weighted average of all points
    /// </summary>
    private void AddPointToVisit(Visit visit, LocationPoint point)
    {
        visit.Points.Add(point.Clone());
        visit.EndTime = point.Timestamp;

        // Recalculate center as average of all points in visit
        // This allows the visit center to "drift" slightly as employee moves within radius
        visit.CenterLatitude = visit.Points.Average(p => p.Latitude);
        visit.CenterLongitude = visit.Points.Average(p => p.Longitude);
    }

    /// <summary>
    /// Calculates distance between two GPS coordinates using Haversine formula
    /// Returns distance in meters
    /// </summary>
    public double CalculateDistanceInMeters(
        double lat1, double lon1,
        double lat2, double lon2)
    {
        const double earthRadiusKm = 6371.0;

        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);

        var lat1Rad = DegreesToRadians(lat1);
        var lat2Rad = DegreesToRadians(lat2);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2) *
                Math.Cos(lat1Rad) * Math.Cos(lat2Rad);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        var distanceKm = earthRadiusKm * c;
        return distanceKm * 1000; // Convert to meters
    }

    /// <summary>
    /// Converts degrees to radians
    /// </summary>
    private double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }

    /// <summary>
    /// Filters visits to only include those with minimum duration
    /// Useful for excluding very short stops
    /// </summary>
    public List<Visit> FilterVisitsByMinimumDuration(List<Visit> visits, TimeSpan minimumDuration)
    {
        return visits.Where(v => v.Duration >= minimumDuration).ToList();
    }

    /// <summary>
    /// Gets the total distance traveled between all points (in meters)
    /// Useful for calculating route length
    /// </summary>
    public double CalculateTotalDistanceTraveled(List<LocationPoint> points)
    {
        if (points == null || points.Count < 2)
            return 0;

        var sortedPoints = points.OrderBy(p => p.Timestamp).ToList();
        double totalDistance = 0;

        for (int i = 0; i < sortedPoints.Count - 1; i++)
        {
            var p1 = sortedPoints[i];
            var p2 = sortedPoints[i + 1];

            totalDistance += CalculateDistanceInMeters(
                p1.Latitude, p1.Longitude,
                p2.Latitude, p2.Longitude);
        }

        return totalDistance;
    }
}
