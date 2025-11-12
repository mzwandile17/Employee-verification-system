using EmployeeVerificationSystem.Core.Entities;
using EmployeeVerificationSystemCore.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemCore.Interfaces
{
    /// <summary>
    /// =============================================================
    /// IAdminRepository
    /// =============================================================
    /// Defines CRUD operations and management methods for Admin entities.
    /// Implementations typically interact with Firestore or other DB.
    /// =============================================================
    /// </summary>
    public interface IAdminRepository
    {
        /// <summary>
        /// Retrieves all admins from the database.
        /// </summary>
        /// <returns>List of all Admin objects</returns>
        Task<List<Admin>> GetAllAsync();

        /// <summary>
        /// Retrieves a single admin by unique identifier.
        /// </summary>
        /// <param name="id">Admin unique ID</param>
        /// <returns>Admin object if found, otherwise null</returns>
        Task<Admin> GetByIdAsync(string id);

        /// <summary>
        /// Creates a new admin record in the database.
        /// </summary>
        /// <param name="admin">Admin object to create</param>
        /// <returns>Task representing the async operation</returns>
        Task CreateAsync(Admin admin);

        /// <summary>
        /// Updates an existing admin record.
        /// </summary>
        /// <param name="admin">Admin object with updated values</param>
        /// <returns>Task representing the async operation</returns>
        Task UpdateAsync(Admin admin);

        /// <summary>
        /// Deactivates an admin (soft delete / disable login).
        /// </summary>
        /// <param name="id">Admin unique ID to deactivate</param>
        /// <returns>Task representing the async operation</returns>
        Task DeactivateAsync(string id);

        /// <summary>
        /// Deletes an admin permanently from the database.
        /// </summary>
        /// <param name="id">Admin unique ID to delete</param>
        /// <returns>Task representing the async operation</returns>
        Task DeleteAsync(string id);
    }
}
