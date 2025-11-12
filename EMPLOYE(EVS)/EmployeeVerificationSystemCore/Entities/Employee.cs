using EmployeeVerificationSystem.Core.Entities;
using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EmployeeVerificationSystemCore.Entities
{
    [FirestoreData]
    public class Employee
    {
        [FirestoreProperty("EmployeeId")]
        public string EmployeeId { get; set; }

        [FirestoreProperty("FirstName")]
        public string FirstName { get; set; }

        [FirestoreProperty("LastName")]
        public string LastName { get; set; }

        [FirestoreProperty("email")]
        public string email { get; set; }

        [FirestoreProperty("Department")]
        public string Department { get; set; }

        [FirestoreProperty("Position")]
        public string Position { get; set; }

        [FirestoreProperty("ContactNumber")]
        public string ContactNumber { get; set; }

        [FirestoreProperty("ReferencePhoto")]
        public string ReferencePhoto { get; set; }

        [FirestoreProperty("Gender")]
        public string Gender { get; set; }

        [FirestoreProperty("MaritalStatus")]
        public string MaritalStatus { get; set; }

        [FirestoreProperty("DateOfBirth")]
        public Timestamp? DateOfBirth { get; set; } 

        [FirestoreProperty("Status")]
        public string Status { get; set; } = "Pending";
        [FirestoreProperty("IdNumber")]
        public string IdNumber { get; set; }
        [FirestoreProperty("WorkId")]
        public string WorkId { get; set; }

        [FirestoreProperty("Race")]
        public string Race { get; set; }

        [FirestoreProperty("Password")]
        public string Password { get; set; }

        [FirestoreProperty("SourceId")]
        public string SourceId { get; set; }

        [FirestoreProperty("LastSyncedAt")]
        public Timestamp LastSyncedAt { get; set; }

       
        [FirestoreProperty("PhotoVerification")]
        public string PhotoVerification { get; set; }

        [FirestoreProperty("VerificationRecords")]
        public List<VerificationRecord> VerificationRecords { get; set; } = new List<VerificationRecord>();

    }

}

