using EmployeeVerificationSystem.Core.Entities;
using EmployeeVerificationSystemApplicationLayer.Services;
using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemWeb.Controllers
{
    // ============================================================
    // ApplicationController
    // Handles employee application processing:
    // - List pending/not started applications
    // - View details of a single application
    // - Approve or reject applications
    // Notes:
    // - Ghost employees are flagged by GhostEmployeeMonitor background job
    // - Controller does not handle Ghost logic, only respects stored status
    // ============================================================
    [Authorize(Roles = "SuperAdmin,Admin,HR")] // Only authorized roles
    public class ApplicationController : Controller
    {
        private readonly ApplicationService _applicationService;         // Application CRUD and queries
        private readonly IEmployeeRepository _employeeRepository;         // Employee data repository
        private readonly INotificationRepository _notificationRepository; // Notifications repository
        private readonly VerificationService _verificationService;       // Verification history service

        // Constructor injection for dependencies
        public ApplicationController(
            ApplicationService applicationService,
            IEmployeeRepository employeeRepository,
            INotificationRepository notificationRepository,
            VerificationService verificationService)
        {
            _applicationService = applicationService ?? throw new ArgumentNullException(nameof(applicationService));
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
            _notificationRepository = notificationRepository ?? throw new ArgumentNullException(nameof(notificationRepository));
            _verificationService = verificationService ?? throw new ArgumentNullException(nameof(verificationService));
        }

        // ============================================================
        // INDEX: Show all pending or not started applications
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                // Fetch applications with Pending or NotStarted status
                var pendingApps = await _applicationService.GetByStatusAsync(EmployeeStatus.Pending);
                var notStartedApps = await _applicationService.GetByStatusAsync(EmployeeStatus.NotStarted);

                // Combine lists and remove duplicates by ApplicationId
                var allApps = pendingApps.Concat(notStartedApps)
                                         .GroupBy(a => a.ApplicationId)
                                         .Select(g => g.First())
                                         .ToList();

                // Fetch employees for these applications
                var employees = new Dictionary<string, Employee>();
                var uniqueEmployeeIds = allApps.Select(a => a.EmployeeId).Distinct();

                foreach (var id in uniqueEmployeeIds)
                {
                    var emp = await _employeeRepository.GetByIdAsync(id);
                    if (emp != null && emp.Status != EmployeeStatus.Ghost)
                    {
                        // Only include employees who are not Ghost
                        employees[id] = emp;
                    }
                }

                // Filter applications to only those with valid employees
                var filteredApps = allApps.Where(a => employees.ContainsKey(a.EmployeeId)).ToList();

                // Pass employee data to the view
                ViewBag.Employees = employees;
                return View(filteredApps);
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Error fetching applications: {ex.Message}";
                return View(new List<Application>());
            }
        }

        // ============================================================
        // DETAILS: Show a single application
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Invalid Application ID");

            var app = await _applicationService.GetByIdAsync(id);
            if (app == null)
                return NotFound();

            var emp = await _employeeRepository.GetByIdAsync(app.EmployeeId);
            if (emp == null)
                return NotFound("Employee not found");

            // Ghost status is managed by background job; controller just reads it
            ViewBag.IsGhost = emp.Status == EmployeeStatus.Ghost;
            ViewBag.Employee = emp;

            return View(app);
        }

        // ============================================================
        // REVIEW: Approve or Reject an application
        // ============================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Review(string id, string decision, string? reason)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(decision))
                return BadRequest("Missing required parameters");

            try
            {
                var app = await _applicationService.GetByIdAsync(id);
                if (app == null)
                    return NotFound("Application not found");

                var emp = await _employeeRepository.GetByIdAsync(app.EmployeeId);
                if (emp == null)
                    return NotFound("Employee not found");

                // Prevent review actions on Ghost employees
                if (emp.Status == EmployeeStatus.Ghost)
                {
                    TempData["Message"] = "This employee is marked as Ghost and cannot be reviewed.";
                    return RedirectToAction(nameof(Index));
                }

                // Determine new status and notification
                string newStatus;
                string notificationMessage;
                string notificationType;

                if (decision.Equals("approve", StringComparison.OrdinalIgnoreCase))
                {
                    newStatus = EmployeeStatus.Verified;
                    notificationMessage = "Your application has been approved.";
                    notificationType = "ApplicationApproved";
                }
                else if (decision.Equals("reject", StringComparison.OrdinalIgnoreCase))
                {
                    newStatus = EmployeeStatus.Rejected;
                    notificationMessage = $"Your application was rejected. Reason: {reason ?? "No reason provided"}";
                    notificationType = "ApplicationRejected";
                }
                else
                {
                    TempData["Message"] = "Invalid decision type.";
                    return RedirectToAction(nameof(Index));
                }

                // Apply status updates to employee and application
                emp.Status = newStatus;
                app.Status = newStatus;
                app.UpdatedAt = Timestamp.FromDateTime(DateTime.UtcNow);

                await _employeeRepository.UpdateAsync(emp);
                await _applicationService.UpdateAsync(app);

                // Add verification record
                await _verificationService.AddVerificationRecordAsync(
                    emp.EmployeeId,
                    User.Identity?.Name ?? "System",
                    null,
                    newStatus,
                    decision.Equals("approve", StringComparison.OrdinalIgnoreCase)
                        ? "Application approved by admin"
                        : $"Application rejected. Reason: {reason ?? "N/A"}"
                );

                // Send notification to employee
                await _notificationRepository.CreateAsync(new Notification
                {
                    EmployeeId = emp.EmployeeId,
                    AdminId = User.Identity?.Name ?? "System",
                    Message = notificationMessage,
                    Type = notificationType,
                    CreatedAt = Timestamp.FromDateTime(DateTime.UtcNow)
                });

                TempData["Message"] = $"Application successfully {decision}ed.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Error processing decision: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}

