using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemApplicationLayer.Services
{
    // =============================================================
    // ApplicationService
    // =============================================================
    // Handles business logic related to Employee Applications.
    // Encapsulates repository calls and provides methods for CRUD 
    // operations and status updates (Approve/Reject).
    // =============================================================
    public class ApplicationService
    {
        private readonly IApplicationRepository _applicationRepository; // Repository for application CRUD operations

        // =============================================================
        // Constructor
        // =============================================================
        // Injects repository dependency. Throws exception if null.
        // =============================================================
        public ApplicationService(IApplicationRepository applicationRepository)
        {
            _applicationRepository = applicationRepository ?? throw new ArgumentNullException(nameof(applicationRepository));
        }

        // =============================================================
        // GetAllAsync
        // =============================================================
        // Retrieve all applications
        // =============================================================
        public async Task<List<Application>> GetAllAsync()
        {
            return await _applicationRepository.GetAllAsync(); // Delegates directly to repository
        }

        // =============================================================
        // GetByEmployeeIdAsync
        // =============================================================
        // Retrieve all applications for a specific employee by ID
        // =============================================================
        public async Task<List<Application>> GetByEmployeeIdAsync(string employeeId)
        {
            return await _applicationRepository.GetByEmployeeIdAsync(employeeId);
        }

        // =============================================================
        // GetByStatusAsync
        // =============================================================
        // Retrieve all applications with a specific status (Pending/Approved/Rejected)
        // =============================================================
        public async Task<List<Application>> GetByStatusAsync(string status)
        {
            return await _applicationRepository.GetByStatusAsync(status);
        }

        // =============================================================
        // GetByIdAsync
        // =============================================================
        // Retrieve a single application by its unique ID
        // =============================================================
        public async Task<Application?> GetByIdAsync(string applicationId)
        {
            return await _applicationRepository.GetByIdAsync(applicationId);
        }

        // =============================================================
        // UpdateAsync
        // =============================================================
        // Update an existing application
        // Throws exception if application is null
        // =============================================================
        public async Task UpdateAsync(Application app)
        {
            if (app == null) throw new ArgumentNullException(nameof(app));
            await _applicationRepository.UpdateAsync(app);
        }

        // =============================================================
        // ApproveAsync
        // =============================================================
        // Approve an application: set status to Verified and update timestamp
        // Throws exception if application is null
        // =============================================================
        public async Task ApproveAsync(Application app)
        {
            if (app == null) throw new ArgumentNullException(nameof(app));

            app.Status = EmployeeStatus.Verified; // Set status to verified
            app.UpdatedAt = Timestamp.FromDateTime(DateTime.UtcNow); // Update timestamp

            await _applicationRepository.UpdateAsync(app); // Persist changes
        }

        // =============================================================
        // RejectAsync
        // =============================================================
        // Reject an application: set status to Rejected and update timestamp
        // Optional reason can be stored/logged elsewhere
        // Throws exception if application is null
        // =============================================================
        public async Task RejectAsync(Application app, string reason)
        {
            if (app == null) throw new ArgumentNullException(nameof(app));

            app.Status = EmployeeStatus.Rejected; // Set status to rejected
            app.UpdatedAt = Timestamp.FromDateTime(DateTime.UtcNow); // Update timestamp

            // Optional: store rejection reason in logs or database

            await _applicationRepository.UpdateAsync(app); // Persist changes
        }
    }
}
