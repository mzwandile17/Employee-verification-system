using EmployeeVerificationSystemApplicationLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EmployeeVerificationSystem.Web.Controllers
{
    // ============================================================
    // VerificationController
    // ============================================================
    // This controller handles employee verification processes.
    // It allows Admins, HR, and SuperAdmins to:
    //   - View verification history of specific employees.
    //   - Add new verification records (e.g., verified documents, photos, statuses).
    //
    // Verification helps track the progress of employee background checks
    // and ensures transparency between HR and administrative users.
    // ============================================================
    [Authorize(Roles = "SuperAdmin,Admin,HR")]
    public class VerificationController : Controller
    {
        // ------------------------------------------------------------
        // DEPENDENCY INJECTION
        // ------------------------------------------------------------
        private readonly VerificationService _verificationService; // Handles all verification logic and database operations
        private readonly EmployeeService _employeeService;          // Used to fetch employee details from the data layer

        /// <summary>
        /// Constructor initializes the services needed for verification actions.
        /// </summary>
        public VerificationController(VerificationService verificationService, EmployeeService employeeService)
        {
            _verificationService = verificationService;
            _employeeService = employeeService;
        }

        // ============================================================
        // ACTION: VIEW EMPLOYEE VERIFICATIONS
        // ============================================================
        /// <summary>
        /// Displays all verification records associated with a specific employee.
        /// </summary>
        /// <param name="id">The unique identifier of the employee.</param>
        /// <returns>
        /// A view containing a list of all verification records tied to the employee.
        /// Returns a 404 page if the employee does not exist.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> EmployeeVerifications(string id)
        {
            // Retrieve employee data from the EmployeeService
            var employee = await _employeeService.GetByIdAsync(id);

            // If employee ID is invalid or not found, return a NotFound result
            if (employee == null)
                return NotFound();

            // Pass the employee's verification records to the view
            return View(employee.VerificationRecords);
        }

        // ============================================================
        // ACTION: ADD NEW VERIFICATION RECORD
        // ============================================================
        /// <summary>
        /// Adds a new verification record for a given employee.
        /// Typically used when HR or Admin verifies a photo, ID, or background check.
        /// </summary>
        /// <param name="employeeId">The employee’s unique identifier.</param>
        /// <param name="photoUrl">URL of the verified image/document.</param>
        /// <param name="status">Verification status (e.g., "Approved", "Rejected", "Pending").</param>
        /// <param name="notes">Any remarks or comments made by the verifier.</param>
        /// <returns>
        /// Redirects to the employee’s verification history page after successful record creation.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> AddVerification(string employeeId, string photoUrl, string status, string notes)
        {
            // Identify the admin performing the verification using their session identity
            var adminId = User.Identity?.Name; // Firebase UID or Admin ID from login session

            // Add the new verification record using the service layer
            await _verificationService.AddVerificationRecordAsync(employeeId, adminId, photoUrl, status, notes);

            // Display confirmation message for successful record addition
            TempData["Message"] = "Verification record added successfully!";

            // Redirect back to the same employee's verification list page
            return RedirectToAction("EmployeeVerifications", new { id = employeeId });
        }
    }
}

