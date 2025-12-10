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
    /// NEW: Uses date-range endpoint from backend
    /// Endpoint: GET /api/location/user/{userId}/date-range?startDate={from}&endDate={to}
    /// </summary>
    public async Task<List<LocationPoint>> GetEmployeeLocationsAsync(
        int employeeId,
        DateTime fromDate,
        DateTime toDate,
        int limit = 10000)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"[API] Fetching locations for employee {employeeId} from {fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}");

            // Format dates as UTC for API
            var startDate = fromDate.Date.ToString("yyyy-MM-dd");
            var endDate = toDate.Date.ToString("yyyy-MM-dd");

            // Use new date-range endpoint
            var url = $"/api/location/user/{employeeId}/date-range?startDate={startDate}&endDate={endDate}";
            System.Diagnostics.Debug.WriteLine($"[API] URL: {url}");

            // Backend returns: { userId, startDate, endDate, count, locations: [...] }
            var response = await _httpClient.GetFromJsonAsync<DateRangeResponse>(url);

            if (response == null || response.Locations == null || response.Locations.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("[API] No locations returned");
                return new List<LocationPoint>();
            }

            System.Diagnostics.Debug.WriteLine($"[API] ✅ Received {response.Locations.Count} locations");

            // Convert DTOs to domain models
            var locations = response.Locations
                .Select(dto => dto.ToLocationPoint())
                .OrderBy(l => l.Timestamp)
                .ToList();

            return locations;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[API] ❌ Error: {ex.Message}");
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
    /// Fetches locations for all employees on a specific date
    /// NEW: For viewing all employees on one day without selecting specific employee
    /// Endpoint: GET /api/location/all-users/date?date={date}
    /// </summary>
    public async Task<Dictionary<int, List<LocationPoint>>> GetAllEmployeesLocationsByDateAsync(DateTime date)
    {
        try
        {
            var dateString = date.Date.ToString("yyyy-MM-dd");
            var url = $"/api/location/all-users/date?date={dateString}";

            System.Diagnostics.Debug.WriteLine($"[API] Fetching all employees locations for {dateString}");
            System.Diagnostics.Debug.WriteLine($"[API] URL: {url}");

            // Backend returns: { date, userCount, totalLocations, users: [...] }
            var response = await _httpClient.GetFromJsonAsync<AllUsersDateResponse>(url);

            if (response == null || response.Users == null || response.Users.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("[API] No data returned");
                return new Dictionary<int, List<LocationPoint>>();
            }

            System.Diagnostics.Debug.WriteLine($"[API] ✅ Received data for {response.UserCount} employees, {response.TotalLocations} total locations");

            // Convert to dictionary: userId -> List<LocationPoint>
            var result = new Dictionary<int, List<LocationPoint>>();

            foreach (var userGroup in response.Users)
            {
                var locations = userGroup.Locations
                    .Select(dto => dto.ToLocationPoint())
                    .OrderBy(l => l.Timestamp)
                    .ToList();

                result[userGroup.UserId] = locations;

                System.Diagnostics.Debug.WriteLine($"[API] Employee {userGroup.UserId} ({userGroup.UserName}): {locations.Count} locations");
            }

            return result;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[API] ❌ Error: {ex.Message}");
            throw new Exception($"Failed to fetch all employees locations for date: {ex.Message}", ex);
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
