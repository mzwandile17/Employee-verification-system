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
    // EmployeeRepository
    // =============================================================
    // Implements IEmployeeRepository using Firestore.
    // Provides methods to create, read, and update employee records
    // in the "Employees" collection.
    // =============================================================
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly FirestoreDb _db;
        private readonly CollectionReference _employeesCollection;
        private const string CollectionName = "Employees";

        // =============================================================
        // Constructor
        // =============================================================
        // Initializes FirestoreDb and Employees collection reference
        // =============================================================
        public EmployeeRepository(FirestoreProvider provider)
        {
            _db = provider?.EvsDb ?? throw new ArgumentNullException(nameof(provider));
            _employeesCollection = _db.Collection(CollectionName);
        }

        // =============================================================
        // GetAllAsync
        // =============================================================
        // Retrieves all employees from Firestore
        // Attempts ConvertTo<Employee>, falls back to manual mapping if conversion fails
        // =============================================================
        public async Task<List<Employee>> GetAllAsync()
        {
            var employees = new List<Employee>();
            var snapshot = await _employeesCollection.GetSnapshotAsync();

            foreach (var doc in snapshot.Documents)
            {
                try
                {
                    var emp = doc.ConvertTo<Employee>();
                    emp.EmployeeId = doc.Id;
                    employees.Add(emp);
                }
                catch
                {
                    var data = doc.ToDictionary();
                    employees.Add(MapDocumentToEmployee(doc.Id, data));
                }
            }

            return employees;
        }

        // =============================================================
        // GetByIdAsync
        // =============================================================
        // Retrieves a single employee by EmployeeId
        // Returns null if not found
        // =============================================================
        public async Task<Employee?> GetByIdAsync(string employeeId)
        {
            if (string.IsNullOrEmpty(employeeId)) throw new ArgumentNullException(nameof(employeeId));

            var doc = await _employeesCollection.Document(employeeId).GetSnapshotAsync();
            if (!doc.Exists) return null;

            try
            {
                var emp = doc.ConvertTo<Employee>();
                emp.EmployeeId = doc.Id;
                return emp;
            }
            catch
            {
                var data = doc.ToDictionary();
                return MapDocumentToEmployee(doc.Id, data);
            }
        }

        // =============================================================
        // UpdateAsync
        // =============================================================
        // Updates an existing employee (merges fields to avoid overwriting)
        // Throws ArgumentNullException if Employee or EmployeeId is null
        // =============================================================
        public async Task UpdateAsync(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException(nameof(employee));
            if (string.IsNullOrEmpty(employee.EmployeeId))
                throw new ArgumentNullException(nameof(employee.EmployeeId), "EmployeeId cannot be null or empty.");

            await _employeesCollection.Document(employee.EmployeeId)
                .SetAsync(employee, SetOptions.MergeAll);
        }

        // =============================================================
        // UpdatePhotoAsync
        // =============================================================
        // Updates the employee's ReferencePhoto and LastSyncedAt fields
        // =============================================================
        public async Task UpdatePhotoAsync(string employeeId, string photoUrl)
        {
            if (string.IsNullOrEmpty(employeeId)) throw new ArgumentNullException(nameof(employeeId));

            var updates = new Dictionary<string, object>
            {
                { "ReferencePhoto", photoUrl ?? "" },
                { "LastSyncedAt", Timestamp.FromDateTime(DateTime.UtcNow) }
            };

            await _employeesCollection.Document(employeeId).UpdateAsync(updates);
        }

        // =============================================================
        // Helper: MapDocumentToEmployee
        // =============================================================
        // Maps a Firestore document dictionary to an Employee object
        // =============================================================
        private Employee MapDocumentToEmployee(string docId, Dictionary<string, object> data)
        {
            return new Employee
            {
                EmployeeId = data.GetValueOrDefault("EmployeeId")?.ToString() ?? docId,
                FirstName = data.GetValueOrDefault("FirstName")?.ToString() ?? "",
                LastName = data.GetValueOrDefault("LastName")?.ToString() ?? "",
                email = data.GetValueOrDefault("Email")?.ToString() ?? "",
                Department = data.GetValueOrDefault("Department")?.ToString() ?? "",
                Position = data.GetValueOrDefault("Position")?.ToString() ?? "",
                ContactNumber = data.GetValueOrDefault("ContactNumber")?.ToString() ?? "",
                ReferencePhoto = data.GetValueOrDefault("ReferencePhoto")?.ToString() ?? "",
                Status = data.GetValueOrDefault("Status")?.ToString() ?? EmployeeStatus.NotStarted,
                DateOfBirth = ParseTimestamp(data, "DateOfBirth"),
                LastSyncedAt = ParseTimestamp(data, "LastSyncedAt"),
                PhotoVerification = data.GetValueOrDefault("PhotoVerification")?.ToString() ?? ""
            };
        }

        // =============================================================
        // Helper: ParseTimestamp
        // =============================================================
        // Parses a Firestore Timestamp or string into a Timestamp object
        // Defaults to current UTC time if parsing fails
        // =============================================================
        private Timestamp ParseTimestamp(Dictionary<string, object> data, string key)
        {
            if (!data.ContainsKey(key) || data[key] == null)
                return Timestamp.FromDateTime(DateTime.UtcNow);

            if (data[key] is Timestamp ts) return ts;

            if (DateTime.TryParse(data[key].ToString(), out var parsed))
                return Timestamp.FromDateTime(parsed.ToUniversalTime());

            return Timestamp.FromDateTime(DateTime.UtcNow);
        }
    }
}

