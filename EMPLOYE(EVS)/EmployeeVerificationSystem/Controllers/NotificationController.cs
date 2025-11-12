using EmployeeVerificationSystemApplication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EmployeeVerificationSystem.Web.Controllers
{
    // ============================================================
    // NotificationController
    // ============================================================
    // This controller manages system notifications between Admins
    // and Employees. It handles:
    //   - Displaying notifications for specific employees.
    //   - Sending new notifications from Admins to Employees.
    //
    // Access is restricted to authorized roles (SuperAdmin, Admin, HR)
    // to maintain message confidentiality and control who can send alerts.
    // ============================================================
    [Authorize(Roles = "SuperAdmin,Admin,HR")]
    public class NotificationController : Controller
    {
        // ------------------------------------------------------------
        // DEPENDENCY INJECTION
        // ------------------------------------------------------------
        private readonly NotificationService _notificationService; 

        /// <summary>
        /// Constructor initializes the NotificationService dependency.
        /// </summary>
        public NotificationController(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        // ============================================================
        // ACTION: EMPLOYEE NOTIFICATIONS
        // ============================================================
        /// <summary>
        /// Retrieves all notifications related to a specific employee.
        /// </summary>
        /// <param name="employeeId">Unique identifier of the employee.</param>
        /// <returns>
        /// A view containing a list of notifications (e.g. approval,
        /// rejection, verification updates) associated with the employee.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> EmployeeNotifications(string employeeId)
        {
            // Fetch notifications for the given employee from the database
            var notifications = await _notificationService.GetNotificationsForEmployeeAsync(employeeId);

            // Pass the notification list to the view for rendering
            return View(notifications);
        }

        // ============================================================
        // ACTION: SEND NOTIFICATION
        // ============================================================
        /// <summary>
        /// Sends a new notification from an Admin to an Employee.
        /// </summary>
        /// <param name="employeeId">The employee receiving the notification.</param>
        /// <param name="message">The message or body of the notification.</param>
        /// <param name="type">The category/type (e.g. "ApplicationApproved", "ApplicationRejected").</param>
        /// <returns>
        /// Redirects to the EmployeeNotifications view with a success message.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> Send(string employeeId, string message, string type)
        {
            // Identify the Admin sending the message (from login session)
            var adminId = User.Identity.Name;

            // Send notification using the NotificationService
            await _notificationService.SendNotificationAsync(employeeId, adminId, message, type);

            // Set success message to display on the redirected view
            TempData["Message"] = "Notification sent successfully!";

            // Redirect back to the employee’s notification list
            return RedirectToAction("EmployeeNotifications", new { employeeId });
        }
    }
}
