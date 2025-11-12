using Google.Cloud.Firestore;

namespace EmployeeVerificationSystemCore.Entities
{
    [FirestoreData]
    public class Admin
    {
        [FirestoreDocumentId]
        public string AdminId { get; set; }

        [FirestoreProperty("FullName")]
        public string FullName { get; set; }

        [FirestoreProperty("Email")]
        public string Email { get; set; }

        [FirestoreProperty("Role")] // "SuperAdmin", "Admin", "HR"
        public string Role { get; set; }

        [FirestoreProperty("Password")]
        public string Password { get; set; }

        [FirestoreProperty("IsActive")]
        public bool IsActive { get; set; } = true;

        [FirestoreProperty("CreatedAt")]
        public Timestamp CreatedAt { get; set; } = Timestamp.FromDateTime(DateTime.UtcNow);

        [FirestoreProperty("UpdatedAt")]
        public Timestamp UpdatedAt { get; set; } = Timestamp.FromDateTime(DateTime.UtcNow);
    }
}
