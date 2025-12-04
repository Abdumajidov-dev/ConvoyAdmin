using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using ConvoyAdmin.Wpf.Models;

namespace ConvoyAdmin.Wpf.Services.Api;

/// <summary>
/// HTTP API client for Convoy backend
/// Handles employee and location data retrieval
/// </summary>
public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public ApiService(string baseUrl, string authToken)
    {
        _baseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(_baseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };

        // Add authorization header with JWT token
        if (!string.IsNullOrEmpty(authToken))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authToken);
        }
    }

    /// <summary>
    /// Gets all active employees from API
    /// </summary>
    public async Task<List<Employee>> GetEmployeesAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("[ApiService] Fetching employees from /api/user");

            var response = await _httpClient.GetFromJsonAsync<List<UserResponseDto>>("/api/user");

            if (response == null || response.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("[ApiService] ⚠️ No employees returned");
                return new List<Employee>();
            }

            System.Diagnostics.Debug.WriteLine($"[ApiService] ✅ Fetched {response.Count} employees");

            // Convert DTOs to domain models
            var employees = response.Select(dto => new Employee
            {
                Id = dto.Id,
                FirstName = ParseFirstName(dto.Name),
                LastName = ParseLastName(dto.Name),
                PhoneNumber = dto.Phone,
                IsActive = dto.IsActive,
                CreatedAt = dto.CreatedAt
            }).ToList();

            return employees;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ApiService] ❌ Failed to fetch employees: {ex.Message}");
            throw new Exception($"Failed to fetch employees: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Gets location history for specific employee
    /// </summary>
    public async Task<List<LocationPoint>> GetEmployeeLocationsAsync(int employeeId, int limit = 100)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"[ApiService] Fetching locations for employee {employeeId}, limit={limit}");

            var response = await _httpClient.GetFromJsonAsync<List<LocationResponseDto>>(
                $"/api/location/user/{employeeId}?limit={limit}");

            if (response == null || response.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("[ApiService] No locations found");
                return new List<LocationPoint>();
            }

            System.Diagnostics.Debug.WriteLine($"[ApiService] ✅ Fetched {response.Count} locations");

            var locations = response
                .Select(dto => dto.ToLocationPoint())
                .OrderBy(l => l.Timestamp)
                .ToList();

            return locations;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ApiService] ❌ Failed to fetch locations: {ex.Message}");
            throw new Exception($"Failed to fetch locations for employee {employeeId}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Gets latest location for all employees
    /// Used to initialize map with last known positions
    /// </summary>
    public async Task<Dictionary<int, LocationPoint>> GetLatestLocationsAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("[ApiService] Fetching latest locations");

            var response = await _httpClient.GetFromJsonAsync<List<LocationResponseDto>>("/api/location/latest");

            if (response == null || response.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("[ApiService] No latest locations found");
                return new Dictionary<int, LocationPoint>();
            }

            System.Diagnostics.Debug.WriteLine($"[ApiService] ✅ Fetched {response.Count} latest locations");

            // Convert to dictionary keyed by UserId
            return response
                .Select(dto => dto.ToLocationPoint())
                .GroupBy(l => l.UserId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(l => l.Timestamp).First()
                );
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            // Endpoint doesn't exist - return empty, SignalR will populate markers
            System.Diagnostics.Debug.WriteLine("[ApiService] /api/location/latest endpoint not found");
            return new Dictionary<int, LocationPoint>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ApiService] Error fetching latest locations: {ex.Message}");
            return new Dictionary<int, LocationPoint>();
        }
    }

    // Helper methods
    private string ParseFirstName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName)) return string.Empty;
        var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 ? parts[0] : string.Empty;
    }

    private string ParseLastName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName)) return string.Empty;
        var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 1 ? string.Join(" ", parts.Skip(1)) : string.Empty;
    }
}
