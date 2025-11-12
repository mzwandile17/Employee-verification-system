using EmployeeVerificationSystemApplication.Services;
using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemInfrastructure.Repositories;
using EmployeeVerificationSystemInfrastructure.FirestoreRepositories;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeVerificationSystemApplicationLayer.Services;

namespace EmployeeVerificationSystemWeb.Controllers
{
    // ============================================================
    // AdminController
    // Handles admin operations such as:
    // - Displaying the dashboard with employee status summary
    // - Managing admins (create, deactivate, delete)
    // - Syncing employees from Treasury
    // - Generating employee reports and CSV downloads
    // Note: Ghost employee status is determined by background job GhostEmployeeMonitor
    // ============================================================
    [Authorize(Roles = "SuperAdmin,Admin,HR")] // Only allow users with these roles
    public class AdminController : Controller
    {
        // Dependency injections for all required services
        private readonly AdminService _adminService;                   // Handles admin CRUD
        private readonly EmployeeService _employeeService;             // Handles employee data
        private readonly ApplicationService _applicationService;       // Handles verification applications
        private readonly NotificationService _notificationService;     // Handles system notifications
        private readonly VerificationService _verificationService;     // Manages verification records
        private readonly TreasuryEmployeeService _treasuryEmployeeService; // Syncs Treasury employees
        private readonly MaintenanceService _maintenanceService;       // Firestore cleanup tasks

        // Constructor to inject services
        public AdminController(
            AdminService adminService,
            EmployeeService employeeService,
            ApplicationService applicationService,
            NotificationService notificationService,
            VerificationService verificationService,
            TreasuryEmployeeService treasuryEmployeeService,
            MaintenanceService maintenanceService)
        {
            _adminService = adminService;
            _employeeService = employeeService;
            _applicationService = applicationService;
            _notificationService = notificationService;
            _verificationService = verificationService;
            _treasuryEmployeeService = treasuryEmployeeService;
            _maintenanceService = maintenanceService;
        }

        // ============================================================
        // ADMIN DASHBOARD
        // ============================================================
        public async Task<IActionResult> Dashboard(string searchQuery)
        {
            try
            {
                // Fetch all employees and applications
                var employees = await _employeeService.GetAllAsync();
                var applications = await _applicationService.GetAllAsync();

                // Store current admin role
                ViewBag.AdminRole = User.FindFirst(ClaimTypes.Role)?.Value ?? "Admin";

                foreach (var emp in employees)
                {
                    var app = applications.FirstOrDefault(a => a.EmployeeId == emp.EmployeeId);

                    // Preserve Ghost status if already set by background job
                    if (emp.Status == EmployeeStatus.Ghost)
                        continue;

                    // Determine current status based on application documents
                    if (app != null)
                    {
                        bool hasStarted = !string.IsNullOrEmpty(app.IdentityDocument)
                                         || !string.IsNullOrEmpty(app.EmploymentContract)
                                         || !string.IsNullOrEmpty(app.ProofOfAddress);

                        emp.Status = hasStarted
                            ? app.Status ?? EmployeeStatus.Pending
                            : EmployeeStatus.NotStarted;
                    }
                    else
                    {
                        emp.Status = EmployeeStatus.NotStarted;
                    }
                }

                // Dashboard numeric counts
                ViewBag.NotStartedCount = employees.Count(e => e.Status == EmployeeStatus.NotStarted);
                ViewBag.VerifiedCount = employees.Count(e => e.Status == EmployeeStatus.Verified);
                ViewBag.UnverifiedCount = employees.Count(e => e.Status == EmployeeStatus.Pending);
                ViewBag.RejectedCount = employees.Count(e => e.Status == EmployeeStatus.Rejected);
                ViewBag.GhostCount = employees.Count(e => e.Status == EmployeeStatus.Ghost);

                // Filter employees by search query if provided
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    searchQuery = searchQuery.ToLower();
                    employees = employees.Where(e =>
                        (!string.IsNullOrEmpty(e.FirstName) && e.FirstName.ToLower().Contains(searchQuery)) ||
                        (!string.IsNullOrEmpty(e.LastName) && e.LastName.ToLower().Contains(searchQuery)) ||
                        (!string.IsNullOrEmpty(e.EmployeeId) && e.EmployeeId.ToLower().Contains(searchQuery)) ||
                        (!string.IsNullOrEmpty(e.Department) && e.Department.ToLower().Contains(searchQuery))
                    ).ToList();

                    ViewBag.SearchQuery = searchQuery;
                }

                // Show Clear Firestore Data button only if maintenance threshold reached
                ViewBag.CanClear = await _maintenanceService.ShouldRunCleanupAsync();

                return View(employees);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading dashboard: {ex.Message}";
                return View(new List<Employee>());
            }
        }

        // ============================================================
        // MANAGE ADMINS
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> Manage()
        {
            try
            {
                var admins = await _adminService.GetAllAdminsAsync();
                var currentAdminRole = User.FindFirst(ClaimTypes.Role)?.Value ?? "";

                if (!string.Equals(currentAdminRole, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
                    return Forbid(); // Non-SuperAdmin users cannot access

                ViewBag.AdminRole = currentAdminRole;
                return View(admins);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading admins: {ex.Message}";
                return View(new List<Admin>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> Deactivate(string id)
        {
            try
            {
                await _adminService.DeactivateAdminAsync(id); // Deactivate admin
                TempData["Message"] = "Admin account deactivated successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deactivating admin: {ex.Message}";
            }

            return RedirectToAction("Manage");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _adminService.DeleteAsync(id); // Permanently delete admin
                TempData["Message"] = "Admin deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting admin: {ex.Message}";
            }

            return RedirectToAction("Manage");
        }

        // ============================================================
        // CREATE ADMIN
        // ============================================================
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(string fullName, string email, string password, string role)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullName))
            {
                TempData["Error"] = "Please fill in all fields.";
                return View();
            }

            try
            {
                var admin = new Admin
                {
                    FullName = fullName,
                    Email = email,
                    Password = password,
                    Role = role
                };

                await _adminService.CreateAdminAsync(admin); // Save new admin
                TempData["Message"] = "Admin created successfully!";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating admin: {ex.Message}";
                return View();
            }
        }

        // ============================================================
        // SYNC EMPLOYEES FROM TREASURY
        // ============================================================
        [HttpGet]
        public IActionResult SyncEmployees() => View();

        [HttpPost]
        public async Task<IActionResult> SyncEmployeesData()
        {
            try
            {
                var treasuryEmployees = await _treasuryEmployeeService.GetAllEmployeesAsync();

                await _employeeService.SyncFromTreasuryAsync(); // Sync employees

                // Only send essential info to front end
                var employees = treasuryEmployees.Select(t => new
                {
                    FullName = $"{t.FirstName} {t.LastName}",
                    EmployeeId = t.EmployeeId,
                    Department = t.Department ?? "Unknown"
                }).ToList();

                return Json(new
                {
                    success = true,
                    message = "Employees synced successfully.",
                    employees,
                    count = employees.Count
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============================================================
        // EMPLOYEE REPORT
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> EmployeeReport()
        {
            try
            {
                var applications = await _applicationService.GetAllAsync();

                // Compute counts by status
                ViewBag.TotalApproved = applications.Count(a => a.Status?.Equals("Approved", StringComparison.OrdinalIgnoreCase) == true);
                ViewBag.TotalRejected = applications.Count(a => a.Status?.Equals("Rejected", StringComparison.OrdinalIgnoreCase) == true);
                ViewBag.TotalGhost = applications.Count(a => a.Status?.Equals("Ghost", StringComparison.OrdinalIgnoreCase) == true);
                ViewBag.TotalPending = applications.Count(a => a.Status?.Equals("Pending", StringComparison.OrdinalIgnoreCase) == true);

                return View("EmployeeReport", applications);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error generating report: {ex.Message}";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpGet]
        public async Task<IActionResult> DownloadReport()
        {
            try
            {
                var applications = await _applicationService.GetAllAsync();
                var csvLines = new List<string>
                {
                    "EmployeeId,FirstName,LastName,Email,ContactNumber,Department,Position,Status,SubmissionDate,UpdatedAt,LastSyncedAt"
                };

                foreach (var app in applications)
                {
                    var employee = await _employeeService.GetByIdAsync(app.EmployeeId);
                    string lastSynced = employee?.LastSyncedAt != null
                        ? employee.LastSyncedAt.ToDateTime().ToString("yyyy-MM-dd HH:mm")
                        : "N/A";

                    // Build CSV row
                    csvLines.Add(
                        $"\"{employee?.EmployeeId ?? "N/A"}\"," +
                        $"\"{employee?.FirstName ?? "N/A"}\"," +
                        $"\"{employee?.LastName ?? "N/A"}\"," +
                        $"\"{employee?.email ?? "N/A"}\"," +
                        $"\"{employee?.ContactNumber ?? "N/A"}\"," +
                        $"\"{employee?.Department ?? "N/A"}\"," +
                        $"\"{employee?.Position ?? "N/A"}\"," +
                        $"\"{app.Status ?? "Unknown"}\"," +
                        $"\"{app.SubmissionDate.ToDateTime().ToString("yyyy-MM-dd HH:mm") ?? "N/A"}\"," +
                        $"\"{app.UpdatedAt.ToDateTime().ToString("yyyy-MM-dd HH:mm") ?? "N/A"}\"," +
                        $"\"{lastSynced}\""
                    );
                }

                var csvData = string.Join(Environment.NewLine, csvLines);
                var bytes = System.Text.Encoding.UTF8.GetBytes(csvData);
                string fileName = $"Employee_Report_{DateTime.UtcNow:yyyyMMddHHmmss}.csv";

                return File(bytes, "text/csv", fileName); // Return CSV file
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error generating CSV report: {ex.Message}";
                return RedirectToAction("EmployeeReport");
            }
        }
    }
}
