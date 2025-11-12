using Google.Cloud.Firestore;


namespace EmployeeVerificationSystemCore.Entities
{
    [FirestoreData]
    public class Application
    {
        [FirestoreDocumentId]
        public string ApplicationId { get; set; }

        [FirestoreProperty("EmployeeId")]
        public string EmployeeId { get; set; }

        [FirestoreProperty("Status")]
        public string Status { get; set; } = "Pending"; // "Pending", "UnderReview", "Approved", "Rejected"

        [FirestoreProperty("SubmissionDate")]
        public Timestamp SubmissionDate { get; set; } = Timestamp.FromDateTime(DateTime.UtcNow);

        [FirestoreProperty("UpdatedAt")]
        public Timestamp UpdatedAt { get; set; } = Timestamp.FromDateTime(DateTime.UtcNow);

        [FirestoreProperty("IdentityDocument")]
        public string IdentityDocument{get;set;}

        [FirestoreProperty("EmploymentContract")]
        public string EmploymentContract { get; set; }
        [FirestoreProperty("ProofOfAddress")]
        public string ProofOfAddress { get; set; }

    }
}
