using EmployeeVerificationSystem.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemCore.Interfaces
{
    /// <summary>
    /// =============================================================
    /// INotificationRepository
    /// =============================================================
    /// Defines operations for managing notifications for employees.
    /// Notifications can be created, updated, retrieved, and filtered
    /// by read/unread status.
    /// =============================================================
    /// </summary>
    public interface INotificationRepository
    {
        /// <summary>
        /// Creates a new notification for an employee.
        /// </summary>
        /// <param name="notification">Notification object containing employee ID, message, type, etc.</param>
        Task CreateAsync(Notification notification);

        /// <summary>
        /// Retrieves a notification by its unique ID.
        /// </summary>
        /// <param name="notificationId">Unique identifier of the notification</param>
        /// <returns>Notification object if found; otherwise null.</returns>
        Task<Notification> GetByIdAsync(string notificationId);

        /// <summary>
        /// Updates an existing notification in the database.
        /// Typically used to mark notifications as read or modify content.
        /// </summary>
        /// <param name="notification">Updated Notification object</param>
        Task UpdateAsync(Notification notification);

        /// <summary>
        /// Retrieves all notifications for a specific employee.
        /// </summary>
        /// <param name="employeeId">Unique identifier of the employee</param>
        /// <returns>List of Notification objects associated with the employee</returns>
        Task<List<Notification>> GetByEmployeeIdAsync(string employeeId);

        /// <summary>
        /// Retrieves only unread notifications for a specific employee.
        /// Useful for showing pending alerts or messages.
        /// </summary>
        /// <param name="employeeId">Unique identifier of the employee</param>
        /// <returns>List of unread Notification objects</returns>
        Task<List<Notification>> GetUnreadByEmployeeIdAsync(string employeeId);
    }
}
