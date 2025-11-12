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
    // ApplicationRepository
    // =============================================================
    // Implements IApplicationRepository using Firestore as backend.
    // Provides CRUD operations for employee applications in the 
    // "Applications" collection.
    // =============================================================
    public class ApplicationRepository : IApplicationRepository
    {
        private readonly FirestoreDb _db;                            // Firestore database reference
        private const string CollectionName = "Applications";        // Firestore collection name

        // =============================================================
        // Constructor
        // =============================================================
        // Injects FirestoreProvider and initializes FirestoreDb
        // =============================================================
        public ApplicationRepository(FirestoreProvider provider)
        {
            _db = provider?.EvsDb ?? throw new ArgumentNullException(nameof(provider));
        }

        // =============================================================
        // GetAllAsync
        // =============================================================
        // Retrieves all applications and sets ApplicationId from doc ID
        // =============================================================
        public async Task<List<Application>> GetAllAsync()
        {
            try
            {
                var snapshot = await _db.Collection(CollectionName).GetSnapshotAsync();
                return snapshot.Documents.Select(doc =>
                {
                    var app = doc.ConvertTo<Application>();
                    app.ApplicationId = doc.Id;
                    return app;
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching all applications from Firestore.", ex);
            }
        }

        // =============================================================
        // GetByIdAsync
        // =============================================================
        // Retrieves a single application by ID; returns null if not found
        // =============================================================
        public async Task<Application?> GetByIdAsync(string applicationId)
        {
            if (string.IsNullOrEmpty(applicationId)) throw new ArgumentNullException(nameof(applicationId));

            try
            {
                var doc = await _db.Collection(CollectionName).Document(applicationId).GetSnapshotAsync();
                if (!doc.Exists) return null;

                var app = doc.ConvertTo<Application>();
                app.ApplicationId = doc.Id;
                return app;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching application with ID '{applicationId}' from Firestore.", ex);
            }
        }

        // =============================================================
        // GetByEmployeeIdAsync
        // =============================================================
        // Retrieves all applications for a specific employee
        // =============================================================
        public async Task<List<Application>> GetByEmployeeIdAsync(string employeeId)
        {
            if (string.IsNullOrEmpty(employeeId)) throw new ArgumentNullException(nameof(employeeId));

            try
            {
                var query = _db.Collection(CollectionName).WhereEqualTo("EmployeeId", employeeId);
                var snapshot = await query.GetSnapshotAsync();

                return snapshot.Documents.Select(doc =>
                {
                    var app = doc.ConvertTo<Application>();
                    app.ApplicationId = doc.Id;
                    return app;
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching applications for employee '{employeeId}' from Firestore.", ex);
            }
        }

        // =============================================================
        // GetByStatusAsync
        // =============================================================
        // Retrieves all applications with a specific status
        // =============================================================
        public async Task<List<Application>> GetByStatusAsync(string status)
        {
            if (string.IsNullOrEmpty(status)) throw new ArgumentNullException(nameof(status));

            try
            {
                var query = _db.Collection(CollectionName).WhereEqualTo("Status", status);
                var snapshot = await query.GetSnapshotAsync();

                return snapshot.Documents.Select(doc =>
                {
                    var app = doc.ConvertTo<Application>();
                    app.ApplicationId = doc.Id;
                    return app;
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching applications with status '{status}' from Firestore.", ex);
            }
        }

        // =============================================================
        // UpdateAsync
        // =============================================================
        // Updates an existing application or creates a new one if ApplicationId is empty
        // =============================================================
        public async Task UpdateAsync(Application application)
        {
            if (application == null) throw new ArgumentNullException(nameof(application));

            try
            {
                if (string.IsNullOrEmpty(application.ApplicationId))
                {
                    // Create new document
                    var docRef = await _db.Collection(CollectionName).AddAsync(application);
                    application.ApplicationId = docRef.Id;
                }
                else
                {
                    // Update existing document
                    await _db.Collection(CollectionName)
                        .Document(application.ApplicationId)
                        .SetAsync(application, SetOptions.Overwrite);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating application with ID '{application?.ApplicationId}' in Firestore.", ex);
            }
        }
    }
}
