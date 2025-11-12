using EmployeeVerificationSystemCore.Entities;
using Google.Cloud.Firestore;

namespace EmployeeVerificationSystem.Core.Entities
{
    [FirestoreData]
    public class VerificationRecord
    {
        [FirestoreProperty("VerifiedByAdminId")]
        public string VerifiedByAdminId { get; set; }
        [FirestoreProperty("PhotoUrl")]
       
        public Timestamp VerificationDate { get; set; } = Timestamp.FromDateTime(DateTime.UtcNow);
        [FirestoreProperty("Status")]
        public string Status { get; set; } = EmployeeStatus.Pending;
        [FirestoreProperty("Notes")]
        public string Notes { get; set; }
    }
}


