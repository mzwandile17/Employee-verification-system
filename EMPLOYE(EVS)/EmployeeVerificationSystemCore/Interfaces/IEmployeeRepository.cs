using EmployeeVerificationSystemCore.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemCore.Interfaces
{
    /// <summary>
    /// =============================================================
    /// IEmployeeRepository
    /// =============================================================
    /// Defines CRUD and utility operations for Employee entities
    /// stored in the EVS database.
    /// =============================================================
    /// </summary>
    public interface IEmployeeRepository
    {
        /// <summary>
        /// Retrieves a single employee by their unique Employee ID.
        /// </summary>
        /// <param name="employeeId">Unique identifier of the employee</param>
        /// <returns>
        /// Employee object if found; otherwise null.
        /// </returns>
        Task<Employee> GetByIdAsync(string employeeId);

        /// <summary>
        /// Updates an existing employee record in the EVS database.
        /// Typically used after syncing with Treasury or updating verification/photo data.
        /// </summary>
        /// <param name="employee">Employee object with updated data</param>
        Task UpdateAsync(Employee employee);

        /// <summary>
        /// Retrieves all employees stored in the EVS database.
        /// </summary>
        /// <returns>List of all Employee objects</returns>
        Task<List<Employee>> GetAllAsync();

        /// <summary>
        /// Updates the reference photo URL of an employee.
        /// </summary>
        /// <param name="employeeId">Unique identifier of the employee</param>
        /// <param name="photoUrl">New photo URL to associate with the employee</param>
        Task UpdatePhotoAsync(string employeeId, string photoUrl);
    }
}
