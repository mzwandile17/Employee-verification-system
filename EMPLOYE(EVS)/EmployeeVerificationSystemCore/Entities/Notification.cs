using Google.Cloud.Firestore;


namespace EmployeeVerificationSystem.Core.Entities
{
    [FirestoreData]
    public class Notification
    {
        [FirestoreDocumentId]
        public string NotificationId { get; set; }
        [FirestoreProperty("EmployeeId")]
        public string EmployeeId { get; set; }
        [FirestoreProperty("AdminId")]
        public string AdminId { get; set; }
        [FirestoreProperty("Message")]
        public string Message { get; set; }
        [FirestoreProperty("Type")]
        public string Type { get; set; } // ApplicationRejected, Reminder, etc.
        [FirestoreProperty("IsRead")]
        public bool IsRead { get; set; } = false;
        [FirestoreProperty("CreatedAt")]
        public Timestamp CreatedAt { get; set; } = Timestamp.FromDateTime(DateTime.UtcNow);
    }
}
