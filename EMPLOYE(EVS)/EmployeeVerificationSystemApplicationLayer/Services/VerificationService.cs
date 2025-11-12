using EmployeeVerificationSystem.Core.Entities;
using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemApplicationLayer.Services
{
    // =============================================================
    // VerificationService
    // =============================================================
    // Handles adding and managing employee verification records.
    // =============================================================
    public class VerificationService
    {
        private readonly IVerificationRepository _verificationRepository; // Repository for verification records

        // =============================================================
        // Constructor
        // =============================================================
        // Injects the verification repository
        // =============================================================
        public VerificationService(IVerificationRepository verificationRepository)
        {
            _verificationRepository = verificationRepository ?? throw new ArgumentNullException(nameof(verificationRepository));
        }

        // =============================================================
        // AddVerificationRecordAsync
        // =============================================================
        // Adds a verification record for a specific employee
        // =============================================================
        public async Task AddVerificationRecordAsync(
            string employeeId,
            string? adminId,
            string? photoUrl,
            string status,
            string? notes)
        {
            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentNullException(nameof(employeeId), "EmployeeId cannot be null or empty.");

            // Normalize status to standard EmployeeStatus constants
            status = NormalizeStatus(status);

            try
            {
                var record = new VerificationRecord
                {
                    VerifiedByAdminId = adminId ?? "System",
                    Status = status,
                    Notes = notes ?? "",
                    VerificationDate = Timestamp.FromDateTime(DateTime.UtcNow)
                };

                // Save verification record via repository
                await _verificationRepository.AddVerificationRecordAsync(employeeId, record);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to add verification record for EmployeeId '{employeeId}': {ex.Message}", ex);
            }
        }

        // =============================================================
        // GetVerificationRecordsAsync
        // =============================================================
        // Retrieves all verification records for a specific employee
        // =============================================================
        public async Task<List<VerificationRecord>> GetVerificationRecordsAsync(string employeeId)
        {
            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentNullException(nameof(employeeId), "EmployeeId cannot be null or empty.");

            try
            {
                return await _verificationRepository.GetVerificationRecordsAsync(employeeId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve verification records for EmployeeId '{employeeId}': {ex.Message}", ex);
            }
        }

        // =============================================================
        // NormalizeStatus (helper)
        // =============================================================
        // Converts any raw string into a valid EmployeeStatus constant
        // =============================================================
        private string NormalizeStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return EmployeeStatus.Pending;

            return status.ToLower() switch
            {
                "approved" or "verified" => EmployeeStatus.Verified,
                "pending" => EmployeeStatus.Pending,
                "rejected" => EmployeeStatus.Rejected,
                "not started" or "notstarted" => EmployeeStatus.NotStarted,
                "ghost" => EmployeeStatus.Ghost,
                _ => EmployeeStatus.Pending
            };
        }
    }
}



