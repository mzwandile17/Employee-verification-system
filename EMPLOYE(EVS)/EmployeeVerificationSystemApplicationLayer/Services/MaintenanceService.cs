using Google.Cloud.Firestore;
using EmployeeVerificationSystemInfrastructure;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemApplicationLayer.Services
{
    // =============================================================
    // MaintenanceService
    // =============================================================
    // Handles Firestore cleanup operations for EVS.
    // - Deletes old employees and applications (older than 3 months)
    // - Checks whether cleanup is required
    // =============================================================
    public class MaintenanceService
    {
        private readonly FirestoreProvider _firestoreProvider; // Provides Firestore database instance

        // =============================================================
        // Constructor
        // =============================================================
        // Injects FirestoreProvider dependency
        // =============================================================
        public MaintenanceService(FirestoreProvider firestoreProvider)
        {
            _firestoreProvider = firestoreProvider;
        }

        // =============================================================
        // ClearCollectionsAsync
        // =============================================================
        // Deletes employees and applications older than 3 months
        // =============================================================
        public async Task ClearCollectionsAsync()
        {
            var db = _firestoreProvider.EvsDb; // Get Firestore database instance

            // Fetch all employees
            var employees = await db.Collection("Employees").GetSnapshotAsync();

            foreach (var empDoc in employees.Documents)
            {
                // Check LastSyncedAt field to determine age
                if (empDoc.TryGetValue("LastSyncedAt", out Timestamp lastSynced))
                {
                    // Delete if older than 90 days (~3 months)
                    if ((DateTime.UtcNow - lastSynced.ToDateTime()).TotalDays >= 90)
                    {
                        await empDoc.Reference.DeleteAsync(); // Delete employee document

                        // Also delete corresponding application document
                        var appDoc = await db.Collection("Applications")
                                             .Document(empDoc.Id)
                                             .GetSnapshotAsync();
                        if (appDoc.Exists)
                            await appDoc.Reference.DeleteAsync();
                    }
                }
            }
        }

        // =============================================================
        // ShouldRunCleanupAsync
        // =============================================================
        // Determines if cleanup is needed (any employee older than 3 months)
        // =============================================================
        public async Task<bool> ShouldRunCleanupAsync()
        {
            var db = _firestoreProvider.EvsDb; // Get Firestore database instance
            var employees = await db.Collection("Employees").GetSnapshotAsync();

            foreach (var empDoc in employees.Documents)
            {
                if (empDoc.TryGetValue("LastSyncedAt", out Timestamp lastSynced))
                {
                    // Return true if any employee is older than 90 days
                    if ((DateTime.UtcNow - lastSynced.ToDateTime()).TotalDays >= 90)
                        return true;
                }
            }

            return false; // No old employees found
        }
    }
}
