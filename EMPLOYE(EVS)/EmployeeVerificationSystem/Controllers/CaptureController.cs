using System;
using System.Linq;
using System.Threading.Tasks;
using Google.Cloud.Storage.V1;
using Microsoft.AspNetCore.Mvc;
using EmployeeVerificationSystemCore.Interfaces;
using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemApplicationLayer.Services;

namespace EmployeeVerificationSystemWeb.Controllers
{
    // ============================================================
    // CaptureController
    // ============================================================
    // Handles image capturing and uploading for employee profiles.
    // The workflow is:
    //  1. Select an employee.
    //  2. Capture or upload a photo.
    //  3. Upload it to Firebase Storage.
    //  4. Save the photo URL in Firestore (employee record).
    public class CaptureController : Controller
    {
        // ------------------------------------------------------------
        // DEPENDENCY INJECTIONS
        // ------------------------------------------------------------
        private readonly EmployeeService _employeeService;  // Provides Firestore-based operations for Employee data
        private readonly StorageClient _storageClient;       // Google Cloud Storage client for file uploads
        private readonly string _bucketName;                 // Firebase Storage bucket name

        /// <summary>
        /// Initializes controller dependencies and ensures required services are provided.
        /// </summary>
        public CaptureController(
            EmployeeService employeeService,
            StorageClient storageClient)
        {
            _employeeService = employeeService ?? throw new ArgumentNullException(nameof(employeeService));
            _storageClient = storageClient ?? throw new ArgumentNullException(nameof(storageClient));
            _bucketName = "evs-firebaseo.firebasestorage.app"; //  Replace with your Firebase Storage bucket
        }

        // ============================================================
        // ACTION: SELECT EMPLOYEE (Optional)
        // ============================================================
        /// <summary>
        /// Displays a list of all employees so the user can choose one
        /// before proceeding to capture a photo.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> SelectEmployee()
        {
            // Fetch all employee records via EmployeeService
            var employees = await _employeeService.GetAllAsync();

            // Pass the data to the SelectEmployee view
            return View("SelectEmployee", employees);
        }

        // ============================================================
        // ACTION: CAPTURE VIEW
        // ============================================================
        /// <summary>
        /// Displays the camera capture or upload interface for the selected employee.
        /// Ensures the employee exists before allowing capture.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Capture(string id)
        {
            // --------------------------------------------------------
            // Validate the employee ID input
            // --------------------------------------------------------
            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "Employee ID is missing.";
                return RedirectToAction("Dashboard");
            }

            try
            {
                // Fetch employee data from Firestore
                var employee = await _employeeService.GetByIdAsync(id);

                // If not found, redirect with an error message
                if (employee == null)
                {
                    TempData["Error"] = "Employee not found.";
                    return RedirectToAction("Dashboard");
                }

                // Pass employee data to the view (for display + photo upload)
                return View(employee);
            }
            catch (Exception ex)
            {
                // Log or display any runtime errors
                TempData["Error"] = $"Error loading employee: {ex.Message}";
                return RedirectToAction("Dashboard");
            }
        }

        // ============================================================
        // ACTION: UPLOAD PHOTO
        // ============================================================
        /// <summary>
        /// Handles photo upload from the camera or file picker.
        /// Saves image in Firebase Storage and updates Firestore
        /// with the public URL.
        /// </summary>
        [HttpPost]
        [RequestSizeLimit(10 * 1024 * 1024)] // Limits uploads to 10MB
        public async Task<IActionResult> UploadPhoto()
        {
            try
            {
                // --------------------------------------------------------
                // Extract uploaded file and employee ID from request
                // --------------------------------------------------------
                var file = Request.Form.Files.FirstOrDefault();
                var employeeId = Request.Form["employeeId"].FirstOrDefault();

                if (string.IsNullOrEmpty(employeeId))
                    return BadRequest(new { success = false, message = "Missing employeeId." });

                if (file == null || file.Length == 0)
                    return BadRequest(new { success = false, message = "No file uploaded." });

                // --------------------------------------------------------
                // Create a unique file name for Firebase Storage
                // --------------------------------------------------------
                var objectName = $"uploads/{employeeId}_{DateTime.UtcNow.Ticks}.jpg";

                // --------------------------------------------------------
                // Upload file stream to Firebase Storage bucket
                // --------------------------------------------------------
                using var stream = file.OpenReadStream();

                await _storageClient.UploadObjectAsync(
                    bucket: _bucketName,                           // Target Firebase Storage bucket
                    objectName: objectName,                        // Path inside bucket
                    contentType: file.ContentType ?? "image/jpeg", // File type
                    source: stream);                               // File stream

                // --------------------------------------------------------
                // Construct public download URL for uploaded image
                // --------------------------------------------------------
                var photoUrl =
                    $"https://firebasestorage.googleapis.com/v0/b/{_bucketName}/o/{Uri.EscapeDataString(objectName)}?alt=media";

                // --------------------------------------------------------
                // Save photo URL in the employee record (Firestore)
                // --------------------------------------------------------
                await _employeeService.UpdatePhotoAsync(employeeId, photoUrl);

                // --------------------------------------------------------
                // Return success response to the client (AJAX or JS)
                // --------------------------------------------------------
                return Json(new { success = true, photoUrl });
            }
            catch (Exception ex)
            {
                // Catch unexpected errors (network, permissions, etc.)
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}

