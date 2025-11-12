using EmployeeVerificationSystemApplicationLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeeVerificationSystemApplicationLayer.Services;

namespace EmployeeVerificationSystemWeb.Controllers
{
    // ============================================================
    // MaintenanceController
    // Handles Firestore cleanup tasks
    // Only accessible to SuperAdmin and Admin roles
    // ============================================================
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class MaintenanceController : Controller
    {
        private readonly MaintenanceService _maintenanceService; // Service for Firestore maintenance

        // Constructor injects the MaintenanceService
        public MaintenanceController(MaintenanceService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        // ============================================================
        // POST: ClearFirestoreData
        // Clears Firestore collections if allowed (every 3 months)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> ClearFirestoreData()
        {
            // Check if cleanup is allowed
            var canClear = await _maintenanceService.ShouldRunCleanupAsync();
            if (!canClear)
            {
                TempData["Error"] = "You cannot clear the data yet. 3 months have not passed.";
                return RedirectToAction("Dashboard", "Admin");
            }

            try
            {
                // Perform the cleanup
                await _maintenanceService.ClearCollectionsAsync();
                TempData["Message"] = "Firestore collections cleared successfully!";
            }
            catch (System.Exception ex)
            {
                TempData["Error"] = $"Error clearing data: {ex.Message}";
            }

            // Redirect back to the dashboard
            return RedirectToAction("Dashboard", "Admin");
        }
    }
}

