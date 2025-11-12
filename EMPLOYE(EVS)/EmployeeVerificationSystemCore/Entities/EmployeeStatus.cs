using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemCore.Entities
{
    public static class EmployeeStatus
    {
        public const string NotStarted = "NotStarted";
        public const string Pending = "Pending";
        public const string Verified = "Approved";
        public const string Rejected = "Rejected";
        public const string Ghost = "Ghost";
    }
}
