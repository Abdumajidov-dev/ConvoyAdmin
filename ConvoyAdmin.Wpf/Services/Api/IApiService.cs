using System.Collections.Generic;
using System.Threading.Tasks;
using ConvoyAdmin.Wpf.Models;

namespace ConvoyAdmin.Wpf.Services.Api;

/// <summary>
/// API client abstraction for backend communication
/// </summary>
public interface IApiService
{
    /// <summary>
    /// Gets all active employees from API
    /// </summary>
    Task<List<Employee>> GetEmployeesAsync();

    /// <summary>
    /// Gets location history for specific employee
    /// </summary>
    Task<List<LocationPoint>> GetEmployeeLocationsAsync(int employeeId, int limit = 100);

    /// <summary>
    /// Gets latest location for all employees
    /// </summary>
    Task<Dictionary<int, LocationPoint>> GetLatestLocationsAsync();
}
