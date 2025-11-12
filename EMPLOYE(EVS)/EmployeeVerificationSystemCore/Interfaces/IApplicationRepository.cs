using EmployeeVerificationSystemCore.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemCore.Interfaces
{
    /// <summary>
    /// =============================================================
    /// IApplicationRepository
    /// =============================================================
    /// Defines CRUD and query operations for employee applications.
    /// Implementations interact with Firestore or other database systems.
    /// =============================================================
    /// </summary>
    public interface IApplicationRepository
    {
        /// <summary>
        /// Retrieves all applications in the system.
        /// </summary>
        /// <returns>List of all Application objects</returns>
        Task<List<Application>> GetAllAsync();

        /// <summary>
        /// Retrieves all applications for a specific employee.
        /// </summary>
        /// <param name="employeeId">Unique ID of the employee</param>
        /// <returns>List of Application objects associated with the employee</returns>
        Task<List<Application>> GetByEmployeeIdAsync(string employeeId);

        /// <summary>
        /// Retrieves a single application by its unique ID.
        /// </summary>
        /// <param name="applicationId">Unique ID of the application</param>
        /// <returns>Application object if found, otherwise null</returns>
        Task<Application> GetByIdAsync(string applicationId);

        /// <summary>
        /// Updates an existing application record.
        /// </summary>
        /// <param name="application">Application object with updated values</param>
        /// <returns>Task representing the async operation</returns>
        Task UpdateAsync(Application application);

        /// <summary>
        /// Retrieves all applications filtered by a specific status.
        /// </summary>
        /// <param name="status">Status to filter by (e.g., Pending, Approved, Rejected)</param>
        /// <returns>List of Application objects matching the status</returns>
        Task<List<Application>> GetByStatusAsync(string status);
    }
}
