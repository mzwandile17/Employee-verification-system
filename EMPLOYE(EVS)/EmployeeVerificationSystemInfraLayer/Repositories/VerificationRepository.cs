using EmployeeVerificationSystem.Core.Entities;
using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemInfrastructure.Repositories
{
    // =============================================================
    // VerificationRepository
    // =============================================================
    // Implements IVerificationRepository using Firestore.
    // Provides methods to add and retrieve verification records
    // for employees.
    // =============================================================
    public class VerificationRepository : IVerificationRepository
    {
        // =============================================================
        // DEPENDENCY INJECTION
        // =============================================================
        private readonly FirestoreDb _db;                   // Firestore database instance
        private readonly CollectionReference _collection;   // Firestore collection for verification records
        private const string CollectionName = "VerificationRecords";

        // =============================================================
        // Constructor
        // =============================================================
        public VerificationRepository(FirestoreProvider provider)
        {
            if (provider == null) throw new ArgumentNullException(nameof(provider));

            _db = provider.EvsDb ?? throw new ArgumentNullException(nameof(provider.EvsDb));
            _collection = _db.Collection(CollectionName);
        }

        // =============================================================
        // AddVerificationRecordAsync
        // =============================================================
        // Adds a new verification record for a specific employee
        // =============================================================
        public async Task AddVerificationRecordAsync(string employeeId, VerificationRecord record)
        {
            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentException("Employee ID cannot be null or empty.", nameof(employeeId));

            if (record == null)
                throw new ArgumentNullException(nameof(record));

            try
            {
                // Ensure default values
                record.VerifiedByAdminId ??= "System";
                record.Status ??= EmployeeStatus.NotStarted;
                record.VerificationDate = record.VerificationDate.Equals(default(Timestamp))
                    ? Timestamp.FromDateTime(DateTime.UtcNow)
                    : record.VerificationDate;

                // Create new Firestore document
                var docRef = _collection.Document();
                await docRef.SetAsync(new
                {
                    EmployeeId = employeeId,
                    record.VerifiedByAdminId,
                    record.VerificationDate,
                    record.Status,
                    record.Notes
                }, SetOptions.MergeAll);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding verification record for employee {employeeId}: {ex.Message}", ex);
            }
        }

        // =============================================================
        // GetVerificationRecordsAsync
        // =============================================================
        // Retrieves all verification records for a specific employee
        // ordered by VerificationDate descending
        // =============================================================
        public async Task<List<VerificationRecord>> GetVerificationRecordsAsync(string employeeId)
        {
            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentException("Employee ID cannot be null or empty.", nameof(employeeId));

            try
            {
                var query = _collection
                    .WhereEqualTo("EmployeeId", employeeId)
                    .OrderByDescending("VerificationDate");

                var snapshot = await query.GetSnapshotAsync();
                var records = new List<VerificationRecord>();

                foreach (var doc in snapshot.Documents)
                {
                    var data = doc.ToDictionary();
                    var record = new VerificationRecord
                    {
                        VerifiedByAdminId = data.ContainsKey("VerifiedByAdminId") ? data["VerifiedByAdminId"]?.ToString() : "System",
                        VerificationDate = data.ContainsKey("VerificationDate") && data["VerificationDate"] is Timestamp ts
                            ? ts
                            : Timestamp.FromDateTime(DateTime.UtcNow),
                        Status = data.ContainsKey("Status") ? data["Status"]?.ToString() ?? EmployeeStatus.NotStarted : EmployeeStatus.NotStarted,
                        Notes = data.ContainsKey("Notes") ? data["Notes"]?.ToString() ?? "" : ""
                    };

                    // Normalize legacy statuses
                    record.Status = record.Status.ToLower() switch
                    {
                        "approved" or "verified" => EmployeeStatus.Verified,
                        "pending" => EmployeeStatus.Pending,
                        "rejected" => EmployeeStatus.Rejected,
                        "not started" or "notstarted" => EmployeeStatus.NotStarted,
                        _ => EmployeeStatus.Pending
                    };

                    records.Add(record);
                }

                return records.OrderByDescending(r => r.VerificationDate.ToDateTime()).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving verification records for employee {employeeId}: {ex.Message}", ex);
            }
        }
    }
}
