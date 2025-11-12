using EmployeeVerificationSystemApplicationLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EmployeeVerificationSystem.Web.Controllers
{
    // ============================================================
    // EmployeeController
    // ============================================================
    // This controller manages operations related to Employee records.
    // It allows the user to:
    //   - View a list of all employees.
    //   - View detailed info for a specific employee.
    //   - Synchronize employee data from the external Treasury system.
    //
    // NOTE: Authorization is currently commented out, but in production,
    // it should restrict access to Admin and HR roles for data security.
    //[Authorize(Roles = "SuperAdmin,Admin,HR")]
    public class EmployeeController : Controller
    {
        // ------------------------------------------------------------
        // DEPENDENCY INJECTION
        // ------------------------------------------------------------
        private readonly EmployeeService _employeeService;  // Handles Firestore CRUD operations and syncing logic

        /// <summary>
        /// Constructor initializes required service through dependency injection.
        /// </summary>
        public EmployeeController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // ============================================================
        // ACTION: INDEX
        // ============================================================
        /// <summary>
        /// Displays a list of all employees stored in the Firestore database.
        /// This view typically shows employee names, IDs, departments, and statuses.
        /// </summary>
        /// <returns>Returns the Index view populated with all employees.</returns>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Retrieve all employee documents from Firestore
            var employees = await _employeeService.GetAllAsync();

            // Pass the employee list to the view
            return View(employees);
        }

        // ============================================================
        // ACTION: DETAILS
        // ============================================================
        /// <summary>
        /// Displays full details of a specific employee.
        /// </summary>
        /// <param name="id">The unique Employee ID from Firestore.</param>
        /// <returns>
        /// Returns the Details view with employee data.
        /// If the employee does not exist, returns a 404 NotFound result.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            // Attempt to fetch employee by ID
            var employee = await _employeeService.GetByIdAsync(id);

            // If not found, return HTTP 404
            if (employee == null)
                return NotFound();

            // Render details view with the employee object
            return View(employee);
        }

        // ============================================================
        // ACTION: SYNC (POST)
        // ============================================================
        /// <summary>
        /// Synchronizes employee data from the external Treasury system
        /// and updates the Firestore database.
        /// </summary>
        /// <remarks>
        /// This action should be called by authorized admin users only,
        /// since it performs bulk updates from an external data source.
        /// </remarks>
        /// <returns>
        /// Redirects to the Index view with a success message on completion.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> Sync()
        {
            // Trigger synchronization process through the service layer
            await _employeeService.SyncFromTreasuryAsync();

            // Display a success message using TempData
            TempData["Message"] = "Employees synced from Treasury successfully!";

            // Redirect user back to employee list
            return RedirectToAction(nameof(Index));
        }
    }
}
