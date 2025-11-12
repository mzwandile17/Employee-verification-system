using Google.Cloud.Firestore;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore.V1;
using System;

namespace EmployeeVerificationSystemInfrastructure
{
    /// <summary>
    /// =============================================================
    /// FirestoreProvider
    /// =============================================================
    /// Provides initialized Firestore database instances for:
    /// 1. EVS system (Employee Verification System)
    /// 2. Treasury system
    /// 
    /// Responsibilities:
    /// - Handles authentication using service account JSON files
    /// - Creates Firestore clients for each project
    /// - Exposes the FirestoreDb instances for use by repositories
    /// 
    /// This allows your repositories to interact with Firestore without
    /// worrying about credentials or client setup.
    /// =============================================================
    /// </summary>
    public class FirestoreProvider
    {
        // =============================================================
        // PUBLIC PROPERTIES
        // =============================================================

        /// <summary>
        /// Firestore database instance for the EVS system.
        /// Repositories that deal with EVS data (Employees, Admins, Applications)
        /// will use this instance.
        /// </summary>
        public FirestoreDb EvsDb { get; }

        /// <summary>
        /// Firestore database instance for the Treasury system.
        /// Repositories that fetch Treasury employee data will use this instance.
        /// </summary>
        public FirestoreDb TreasuryDb { get; }

        // =============================================================
        // CONSTRUCTOR
        // =============================================================
        /// <summary>
        /// Initializes Firestore instances for both EVS and Treasury.
        /// </summary>
        /// <param name="evsServiceAccountPath">Path to the EVS service account JSON file.</param>
        /// <param name="evsProjectId">Google Cloud project ID for the EVS database.</param>
        /// <param name="treasuryServiceAccountPath">Path to the Treasury service account JSON file.</param>
        /// <param name="treasuryProjectId">Google Cloud project ID for the Treasury database.</param>
        public FirestoreProvider(
            string evsServiceAccountPath,
            string evsProjectId,
            string treasuryServiceAccountPath,
            string treasuryProjectId)
        {
            // ==============================
            // EVS FIRESTORE INITIALIZATION
            // ==============================
            try
            {
                // Load the credentials from the JSON file for EVS
                var evsCredential = GoogleCredential.FromFile(evsServiceAccountPath);

                // Build a Firestore client using the credentials
                var evsClient = new FirestoreClientBuilder
                {
                    Credential = evsCredential
                }.Build();

                // Create the FirestoreDb instance for EVS
                EvsDb = FirestoreDb.Create(evsProjectId, evsClient);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to initialize EVS Firestore: {ex.Message}", ex);
            }

            // ==============================
            // TREASURY FIRESTORE INITIALIZATION
            // ==============================
            try
            {
                // Load the credentials from the JSON file for Treasury
                var treasuryCredential = GoogleCredential.FromFile(treasuryServiceAccountPath);

                // Build a Firestore client using the credentials
                var treasuryClient = new FirestoreClientBuilder
                {
                    Credential = treasuryCredential
                }.Build();

                // Create the FirestoreDb instance for Treasury
                TreasuryDb = FirestoreDb.Create(treasuryProjectId, treasuryClient);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to initialize Treasury Firestore: {ex.Message}", ex);
            }
        }
    }
}
