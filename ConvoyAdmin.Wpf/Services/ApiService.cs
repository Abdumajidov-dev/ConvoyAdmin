using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using ConvoyAdmin.Wpf.Models;

namespace ConvoyAdmin.Wpf.Services;

/// <summary>
/// Service for making HTTP API requests to the Convoy backend
/// Handles user data and historical location data retrieval
/// </summary>
public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public ApiService(string baseUrl, string authToken)
    {
        _baseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(_baseUrl)
        };

        // Add authorization header with JWT token
        if (!string.IsNullOrEmpty(authToken))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authToken);
        }

        // Set timeout for requests
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
    }

    /// <summary>
    /// Fetches all active employees/users from the API
    /// Endpoint: GET /api/user
    /// </summary>
    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("[API] Fetching all employees from /api/user");

            var response = await _httpClient.GetFromJsonAsync<List<UserResponseDto>>("/api/user");

            if (response == null || response.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("[API] ⚠️ No employees returned from API");
                return new List<Employee>();
            }

            System.Diagnostics.Debug.WriteLine($"[API] ✅ Fetched {response.Count} employees");

            // Convert DTOs to domain models
            var employees = response.Select(dto => new Employee
            {
                Id = dto.Id,
                FirstName = ParseFirstName(dto.Name),
                LastName = ParseLastName(dto.Name),
                PhoneNumber = dto.Phone, // Backend sends "Phone"
                IsActive = dto.IsActive,
                CreatedAt = dto.CreatedAt
            }).ToList();

            foreach (var emp in employees)
            {
                System.Diagnostics.Debug.WriteLine($"[API] Employee: ID={emp.Id}, Name={emp.FullName}, Phone={emp.PhoneNumber}");
            }

            return employees;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[API] ❌ Failed to fetch employees: {ex.Message}");
            throw new Exception($"Failed to fetch employees: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Fetches a specific employee by ID
    /// Endpoint: GET /api/user/{id}
    /// </summary>
    public async Task<Employee?> GetEmployeeByIdAsync(int employeeId)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<UserResponseDto>($"/api/user/{employeeId}");

            if (response == null)
                return null;

            return new Employee
            {
                Id = response.Id,
                FirstName = ParseFirstName(response.Name),
                LastName = ParseLastName(response.Name),
                PhoneNumber = response.Phone, // Backend sends "Phone"
                IsActive = response.IsActive,
                CreatedAt = response.CreatedAt
            };
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to fetch employee {employeeId}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Fetches historical location data for a specific employee within a date range
    /// Endpoint: GET /api/location/user/{userId}?limit={limit}
    /// Note: Backend might not support from/to filtering, so we filter client-side
    /// </summary>
    public async Task<List<LocationPoint>> GetEmployeeLocationsAsync(
        int employeeId,
        DateTime fromDate,
        DateTime toDate,
        int limit = 10000)
    {
        try
        {
            // Fetch locations from API
            var response = await _httpClient.GetFromJsonAsync<List<LocationResponseDto>>(
                $"/api/location/user/{employeeId}?limit={limit}");

            if (response == null || response.Count == 0)
                return new List<LocationPoint>();

            // Convert DTOs to domain models
            var locations = response.Select(dto => dto.ToLocationPoint()).ToList();

            // Filter by date range (UTC comparison)
            var fromDateUtc = fromDate.ToUniversalTime();
            var toDateUtc = toDate.ToUniversalTime().AddDays(1).AddSeconds(-1); // End of day

            return locations
                .Where(l => l.Timestamp >= fromDateUtc && l.Timestamp <= toDateUtc)
                .OrderBy(l => l.Timestamp)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to fetch locations for employee {employeeId}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Fetches the latest location for all employees
    /// Endpoint: GET /api/location/latest
    /// Used for initializing real-time map with last known positions
    /// NOTE: If this endpoint doesn't exist on backend, will return empty dictionary
    /// </summary>
    public async Task<Dictionary<int, LocationPoint>> GetLatestLocationsAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<LocationResponseDto>>("/api/location/latest");

            if (response == null || response.Count == 0)
                return new Dictionary<int, LocationPoint>();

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
            // Endpoint doesn't exist on backend - return empty dictionary
            // Real-time updates will populate markers via SignalR
            return new Dictionary<int, LocationPoint>();
        }
        catch (Exception ex)
        {
            // Log error but don't crash - real-time mode will work via SignalR
            System.Diagnostics.Debug.WriteLine($"Failed to fetch latest locations: {ex.Message}");
            return new Dictionary<int, LocationPoint>();
        }
    }

    /// <summary>
    /// Parses first name from full name
    /// Assumes format: "FirstName LastName" or "FirstName"
    /// </summary>
    private string ParseFirstName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return string.Empty;

        var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 ? parts[0] : string.Empty;
    }

    /// <summary>
    /// Parses last name from full name
    /// Assumes format: "FirstName LastName"
    /// </summary>
    private string ParseLastName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return string.Empty;

        var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 1 ? string.Join(" ", parts.Skip(1)) : string.Empty;
    }
}
