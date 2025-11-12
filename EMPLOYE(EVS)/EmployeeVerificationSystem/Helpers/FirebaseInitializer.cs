using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Storage.V1;

namespace EmployeeVerificationSystem.Helpers
{
    // ============================================================
    // FirebaseInitializer
    // ============================================================
    // Initializes Firebase Admin SDK for EVS and Treasury projects.
    // Ensures StorageClients are created and prevents multiple initializations.
    // Handles errors with robust try-catch blocks.
    // ============================================================
    public static class FirebaseInitializer
    {
        private static bool _initialized = false; // Prevent multiple initializations

        public static StorageClient EVSStorageClient { get; private set; }      // Storage client for EVS project
        public static StorageClient TreasuryStorageClient { get; private set; } // Storage client for Treasury project

        // ============================================================
        // Initialize
        // Reads service account paths and project IDs from IConfiguration.
        // Creates FirebaseApps and StorageClients.
        // ============================================================
        public static void Initialize(IConfiguration configuration)
        {
            try
            {
                // Skip if already initialized
                if (_initialized) return;

                // STEP 1: Read service account file paths from configuration
                string evsServiceAccountPath = configuration["Firebase:EVS:evsServiceAccountPath"];
                string treasuryServiceAccountPath = configuration["Firebase:Treasury:treasuryServiceAccountPath"];

                // STEP 2: Read Firestore project IDs from configuration
                string evsProjectId = configuration["Firestore:EvsProjectId"];
                string treasuryProjectId = configuration["Firestore:TreasuryProjectId"];

                // STEP 3: Validate that files exist and values are provided
                if (!File.Exists(evsServiceAccountPath))
                    throw new FileNotFoundException($"EVS service account file not found: {evsServiceAccountPath}");

                if (!File.Exists(treasuryServiceAccountPath))
                    throw new FileNotFoundException($"Treasury service account file not found: {treasuryServiceAccountPath}");

                if (string.IsNullOrEmpty(evsProjectId))
                    throw new ArgumentException("EVS ProjectId cannot be null or empty");

                if (string.IsNullOrEmpty(treasuryProjectId))
                    throw new ArgumentException("Treasury ProjectId cannot be null or empty");

                // STEP 4: Initialize EVS Firebase App (default app)
                var evsCredential = GoogleCredential.FromFile(evsServiceAccountPath);
                FirebaseApp.Create(new AppOptions
                {
                    Credential = evsCredential,
                    ProjectId = evsProjectId
                });

                // STEP 5: Initialize Treasury Firebase App (named app)
                var treasuryCredential = GoogleCredential.FromFile(treasuryServiceAccountPath);
                FirebaseApp.Create(new AppOptions
                {
                    Credential = treasuryCredential,
                    ProjectId = treasuryProjectId
                }, "Treasury");

                // STEP 6: Initialize StorageClients explicitly for both projects
                EVSStorageClient = StorageClient.Create(evsCredential);
                TreasuryStorageClient = StorageClient.Create(treasuryCredential);

                _initialized = true; // Mark as initialized
                Console.WriteLine("Firebase Admin SDK initialized for both EVS and Treasury. StorageClients ready.");
            }
            catch (FileNotFoundException fnfEx)
            {
                // Error when service account file is missing
                Console.Error.WriteLine($"[FirebaseInitializer] File not found: {fnfEx.Message}");
                throw;
            }
            catch (ArgumentException argEx)
            {
                // Error when configuration values are invalid
                Console.Error.WriteLine($"[FirebaseInitializer] Configuration error: {argEx.Message}");
                throw;
            }
            catch (FirebaseException fbEx)
            {
                // Firebase SDK specific errors
                Console.Error.WriteLine($"[FirebaseInitializer] Firebase SDK error: {fbEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                // Catch-all for any unexpected errors
                Console.Error.WriteLine($"[FirebaseInitializer] Unexpected error during Firebase initialization: {ex.Message}");
                throw;
            }
        }
    }
}

