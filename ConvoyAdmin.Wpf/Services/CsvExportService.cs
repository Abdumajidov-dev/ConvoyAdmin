using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ConvoyAdmin.Wpf.Models;

namespace ConvoyAdmin.Wpf.Services;

/// <summary>
/// Service for exporting employee daily reports to CSV format
/// </summary>
public class CsvExportService
{
    /// <summary>
    /// Exports employee daily summary to CSV file
    /// Includes summary statistics and detailed visit information
    /// </summary>
    public void ExportDailySummaryToCsv(EmployeeDailySummary summary, string filePath)
    {
        if (summary == null)
            throw new ArgumentNullException(nameof(summary));

        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty", nameof(filePath));

        var csv = new StringBuilder();

        // Header section with summary information
        csv.AppendLine("Employee Daily Report");
        csv.AppendLine($"Employee Name,{EscapeCsv(summary.EmployeeName)}");
        csv.AppendLine($"Date,{summary.Date:yyyy-MM-dd}");
        csv.AppendLine($"Total Visits,{summary.VisitsCount}");
        csv.AppendLine($"Total Time Spent,{summary.TotalTimeFormatted}");
        csv.AppendLine($"First Activity,{summary.FirstLocationTime:HH:mm:ss}");
        csv.AppendLine($"Last Activity,{summary.LastLocationTime:HH:mm:ss}");
        csv.AppendLine();

        // Visits section
        csv.AppendLine("Visit Details");
        csv.AppendLine("Visit #,Location (Lat),Location (Lon),Start Time,End Time,Duration,Points Count");

        foreach (var visit in summary.Visits)
        {
            csv.AppendLine($"{visit.VisitNumber}," +
                          $"{visit.CenterLatitude:F6}," +
                          $"{visit.CenterLongitude:F6}," +
                          $"{visit.StartTime:HH:mm:ss}," +
                          $"{visit.EndTime:HH:mm:ss}," +
                          $"{visit.DurationFormatted}," +
                          $"{visit.Points.Count}");
        }

        csv.AppendLine();

        // All location points section
        csv.AppendLine("All Location Points");
        csv.AppendLine("Timestamp,Latitude,Longitude,Speed (km/h),Accuracy (m)");

        foreach (var point in summary.AllPoints.OrderBy(p => p.Timestamp))
        {
            csv.AppendLine($"{point.Timestamp:yyyy-MM-dd HH:mm:ss}," +
                          $"{point.Latitude:F6}," +
                          $"{point.Longitude:F6}," +
                          $"{point.Speed?.ToString("F2") ?? "N/A"}," +
                          $"{point.Accuracy?.ToString("F1") ?? "N/A"}");
        }

        // Write to file
        File.WriteAllText(filePath, csv.ToString(), Encoding.UTF8);
    }

    /// <summary>
    /// Exports multiple employees' data to a single CSV file
    /// Useful for daily reports of entire team
    /// </summary>
    public void ExportMultipleEmployeesToCsv(List<EmployeeDailySummary> summaries, string filePath)
    {
        if (summaries == null || summaries.Count == 0)
            throw new ArgumentException("No summaries to export", nameof(summaries));

        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty", nameof(filePath));

        var csv = new StringBuilder();

        // Header
        csv.AppendLine("Multi-Employee Daily Report");
        csv.AppendLine($"Date,{summaries.First().Date:yyyy-MM-dd}");
        csv.AppendLine($"Total Employees,{summaries.Count}");
        csv.AppendLine();

        // Summary table
        csv.AppendLine("Employee Name,Total Visits,Total Time,First Activity,Last Activity");

        foreach (var summary in summaries.OrderBy(s => s.EmployeeName))
        {
            csv.AppendLine($"{EscapeCsv(summary.EmployeeName)}," +
                          $"{summary.VisitsCount}," +
                          $"{summary.TotalTimeFormatted}," +
                          $"{summary.FirstLocationTime:HH:mm:ss}," +
                          $"{summary.LastLocationTime:HH:mm:ss}");
        }

        // Write to file
        File.WriteAllText(filePath, csv.ToString(), Encoding.UTF8);
    }

    /// <summary>
    /// Exports raw location points to CSV
    /// Useful for further analysis in Excel or other tools
    /// </summary>
    public void ExportLocationPointsToCsv(
        List<LocationPoint> points,
        string employeeName,
        DateTime date,
        string filePath)
    {
        if (points == null || points.Count == 0)
            throw new ArgumentException("No location points to export", nameof(points));

        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty", nameof(filePath));

        var csv = new StringBuilder();

        // Header
        csv.AppendLine($"Location Data Export - {employeeName}");
        csv.AppendLine($"Date,{date:yyyy-MM-dd}");
        csv.AppendLine($"Total Points,{points.Count}");
        csv.AppendLine();

        // Data
        csv.AppendLine("Timestamp,Latitude,Longitude,Speed (km/h),Accuracy (m)");

        foreach (var point in points.OrderBy(p => p.Timestamp))
        {
            csv.AppendLine($"{point.Timestamp:yyyy-MM-dd HH:mm:ss}," +
                          $"{point.Latitude:F6}," +
                          $"{point.Longitude:F6}," +
                          $"{point.Speed?.ToString("F2") ?? "N/A"}," +
                          $"{point.Accuracy?.ToString("F1") ?? "N/A"}");
        }

        // Write to file
        File.WriteAllText(filePath, csv.ToString(), Encoding.UTF8);
    }

    /// <summary>
    /// Exports visit details to CSV
    /// Focused report on dwell times only
    /// </summary>
    public void ExportVisitsToCsv(
        List<Visit> visits,
        string employeeName,
        DateTime date,
        string filePath)
    {
        if (visits == null || visits.Count == 0)
            throw new ArgumentException("No visits to export", nameof(visits));

        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty", nameof(filePath));

        var csv = new StringBuilder();

        // Header
        csv.AppendLine($"Visit Report - {employeeName}");
        csv.AppendLine($"Date,{date:yyyy-MM-dd}");
        csv.AppendLine($"Total Visits,{visits.Count}");
        csv.AppendLine($"Total Time,{TimeSpan.FromTicks(visits.Sum(v => v.Duration.Ticks)):hh\\:mm\\:ss}");
        csv.AppendLine();

        // Data
        csv.AppendLine("Visit #,Location (Lat),Location (Lon),Start Time,End Time,Duration,Points Count");

        foreach (var visit in visits)
        {
            csv.AppendLine($"{visit.VisitNumber}," +
                          $"{visit.CenterLatitude:F6}," +
                          $"{visit.CenterLongitude:F6}," +
                          $"{visit.StartTime:HH:mm:ss}," +
                          $"{visit.EndTime:HH:mm:ss}," +
                          $"{visit.DurationFormatted}," +
                          $"{visit.Points.Count}");
        }

        // Write to file
        File.WriteAllText(filePath, csv.ToString(), Encoding.UTF8);
    }

    /// <summary>
    /// Escapes special characters in CSV fields
    /// </summary>
    private string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        // If value contains comma, quote, or newline, wrap in quotes and escape quotes
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }

    /// <summary>
    /// Generates a suggested filename for CSV export
    /// </summary>
    public string GenerateSuggestedFileName(string employeeName, DateTime date, string reportType = "daily")
    {
        var safeName = string.Join("_", employeeName.Split(Path.GetInvalidFileNameChars()));
        var dateStr = date.ToString("yyyy-MM-dd");
        return $"{safeName}_{reportType}_report_{dateStr}.csv";
    }
}
