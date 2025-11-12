using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemInfrastructure.FirestoreRepositories
{
    // =============================================================
    // TreasuryEmployeeRepository
    // =============================================================
    // Implements ITreasuryEmployeeRepository using Firestore.
    // Provides methods to fetch all Treasury employees and
    // fetch a single employee by SourceId.
    // =============================================================
    public class TreasuryEmployeeRepository : ITreasuryEmployeeRepository
    {
        // =============================================================
        // DEPENDENCY INJECTION
        // =============================================================
        private readonly FirestoreDb _firestoreDb;
        private const string CollectionName = "Employees";

        // =============================================================
        // Constructor
        // =============================================================
        public TreasuryEmployeeRepository(FirestoreProvider provider)
        {
            _firestoreDb = provider?.TreasuryDb
                ?? throw new ArgumentNullException(nameof(provider.TreasuryDb), "Treasury Firestore database is not initialized.");
        }

        // =============================================================
        // GetAllEmployeesAsync
        // =============================================================
        // Retrieves all employees from Treasury Firestore
        // =============================================================
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            try
            {
                var snapshot = await _firestoreDb.Collection(CollectionName).GetSnapshotAsync();

                return snapshot.Documents.Select(doc =>
                {
                    var emp = doc.ConvertTo<Employee>();
                    emp.EmployeeId = doc.Id; // Firestore document ID
                    return emp;
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching all Treasury employees: {ex.Message}", ex);
            }
        }

        // =============================================================
        // GetEmployeeByIdAsync
        // =============================================================
        // Retrieves a single employee by SourceId
        // Returns null if not found
        // =============================================================
        public async Task<Employee> GetEmployeeByIdAsync(string sourceId)
        {
            if (string.IsNullOrEmpty(sourceId)) throw new ArgumentNullException(nameof(sourceId));

            try
            {
                var query = _firestoreDb.Collection(CollectionName)
                                        .WhereEqualTo("SourceId", sourceId);

                var snapshot = await query.GetSnapshotAsync();
                var doc = snapshot.Documents.FirstOrDefault();

                if (doc == null) return null;

                var emp = doc.ConvertTo<Employee>();
                emp.EmployeeId = doc.Id; // Firestore document ID
                return emp;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Treasury employee with SourceId '{sourceId}': {ex.Message}", ex);
            }
        }
    }
}
