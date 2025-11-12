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
    // AdminRepository
    // =============================================================
    // Implements IAdminRepository using Firestore as the backend.
    // Provides CRUD and soft delete operations on the "Admins" collection.
    // =============================================================
    public class AdminRepository : IAdminRepository
    {
        private readonly FirestoreDb _firestoreDb;                    // Firestore database reference
        private const string CollectionName = "Admins";               // Firestore collection name

        // =============================================================
        // Constructor
        // =============================================================
        // Injects FirestoreProvider and initializes FirestoreDb
        // =============================================================
        public AdminRepository(FirestoreProvider provider)
        {
            _firestoreDb = provider.EvsDb ?? throw new ArgumentNullException(nameof(provider));
        }

        // =============================================================
        // GetAllAsync
        // =============================================================
        // Retrieves all admins including inactive ones
        // =============================================================
        public async Task<List<Admin>> GetAllAsync()
        {
            try
            {
                var snapshot = await _firestoreDb.Collection(CollectionName).GetSnapshotAsync();
                return snapshot.Documents.Select(d => d.ConvertTo<Admin>()).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching all admins from Firestore.", ex);
            }
        }

        // =============================================================
        // GetActiveAdminsAsync
        // =============================================================
        // Retrieves only active admins (IsActive = true)
        // =============================================================
        public async Task<List<Admin>> GetActiveAdminsAsync()
        {
            try
            {
                var snapshot = await _firestoreDb.Collection(CollectionName)
                    .WhereEqualTo("IsActive", true)
                    .GetSnapshotAsync();

                return snapshot.Documents.Select(d => d.ConvertTo<Admin>()).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching active admins from Firestore.", ex);
            }
        }

        // =============================================================
        // GetByIdAsync
        // =============================================================
        // Retrieves a single admin by ID; returns null if not found
        // =============================================================
        public async Task<Admin> GetByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentNullException(nameof(id));

            try
            {
                var doc = await _firestoreDb.Collection(CollectionName).Document(id).GetSnapshotAsync();
                return doc.Exists ? doc.ConvertTo<Admin>() : null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching admin with ID '{id}' from Firestore.", ex);
            }
        }

        // =============================================================
        // CreateAsync
        // =============================================================
        // Creates a new admin document in Firestore
        // =============================================================
        public async Task CreateAsync(Admin admin)
        {
            if (admin == null) throw new ArgumentNullException(nameof(admin));

            try
            {
                await _firestoreDb.Collection(CollectionName).AddAsync(admin);
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating new admin in Firestore.", ex);
            }
        }

        // =============================================================
        // UpdateAsync
        // =============================================================
        // Updates an existing admin document (overwrite)
        // =============================================================
        public async Task UpdateAsync(Admin admin)
        {
            if (admin == null) throw new ArgumentNullException(nameof(admin));

            try
            {
                var docRef = _firestoreDb.Collection(CollectionName).Document(admin.AdminId);
                await docRef.SetAsync(admin, SetOptions.Overwrite);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating admin with ID '{admin.AdminId}' in Firestore.", ex);
            }
        }

        // =============================================================
        // DeactivateAsync
        // =============================================================
        // Soft delete: marks admin as inactive (IsActive = false)
        // Updates the UpdatedAt timestamp
        // =============================================================
        public async Task DeactivateAsync(string id)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentNullException(nameof(id));

            try
            {
                var docRef = _firestoreDb.Collection(CollectionName).Document(id);
                var update = new Dictionary<string, object>
                {
                    { "IsActive", false },
                    { "UpdatedAt", Timestamp.FromDateTime(DateTime.UtcNow) }
                };
                await docRef.UpdateAsync(update);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deactivating admin with ID '{id}' in Firestore.", ex);
            }
        }

        // =============================================================
        // DeleteAsync
        // =============================================================
        // Hard delete: removes admin document from Firestore completely
        // =============================================================
        public async Task DeleteAsync(string id)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentNullException(nameof(id));

            try
            {
                await _firestoreDb.Collection(CollectionName).Document(id).DeleteAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting admin with ID '{id}' from Firestore.", ex);
            }
        }
    }
}
