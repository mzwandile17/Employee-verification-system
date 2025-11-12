using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using Google.Cloud.Firestore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemInfrastructure.Repositories
{
    // =============================================================
    // AuthRepository
    // =============================================================
    // Implements IAuthRepository using Firestore.
    // Provides login and admin retrieval functionality.
    // =============================================================
    public class AuthRepository : IAuthRepository
    {
        private readonly FirestoreDb _firestoreDb;                 // Firestore DB reference
        private const string CollectionName = "Admins";            // Firestore collection name

        // =============================================================
        // Constructor
        // =============================================================
        // Injects FirestoreProvider and initializes FirestoreDb
        // =============================================================
        public AuthRepository(FirestoreProvider provider)
        {
            _firestoreDb = provider?.EvsDb ?? throw new ArgumentNullException(nameof(provider), "Firestore provider cannot be null.");
        }

        // =============================================================
        // LoginAsync
        // =============================================================
        // Verifies email and password; returns Admin if valid.
        // Throws UnauthorizedAccessException if invalid credentials or inactive.
        // =============================================================
        public async Task<Admin> LoginAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Email or password cannot be empty.");

            try
            {
                var query = _firestoreDb.Collection(CollectionName)
                                        .WhereEqualTo("Email", email)
                                        .Limit(1);

                var snapshot = await query.GetSnapshotAsync();

                if (snapshot == null || snapshot.Documents.Count == 0)
                    throw new UnauthorizedAccessException("Invalid email or password.");

                var doc = snapshot.Documents.First();
                var admin = doc.ConvertTo<Admin>();
                admin.AdminId = doc.Id;

                // Plain password comparison (consider hashing in production)
                if (admin.Password != password)
                    throw new UnauthorizedAccessException("Invalid email or password.");

                if (!admin.IsActive)
                    throw new UnauthorizedAccessException("Your account has been deactivated. Contact support.");

                return admin;
            }
            catch (Exception ex) when (!(ex is UnauthorizedAccessException || ex is ArgumentException))
            {
                throw new Exception($"Error during login process: {ex.Message}", ex);
            }
        }

        // =============================================================
        // GetAdminByEmailAsync
        // =============================================================
        // Fetches an admin by email (used for password recovery).
        // Returns null if not found.
        // =============================================================
        public async Task<Admin> GetAdminByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty.");

            try
            {
                var query = _firestoreDb.Collection(CollectionName)
                                        .WhereEqualTo("Email", email)
                                        .Limit(1);

                var snapshot = await query.GetSnapshotAsync();

                if (snapshot == null || snapshot.Documents.Count == 0)
                    return null; // No admin found

                var doc = snapshot.Documents.First();
                var admin = doc.ConvertTo<Admin>();
                admin.AdminId = doc.Id;

                return admin;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching admin by email: {ex.Message}", ex);
            }
        }
    }
}

