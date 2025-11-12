using EmployeeVerificationSystem.Core.Entities;
using EmployeeVerificationSystemCore.Entities;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemCore.Interfaces
{
    /// <summary>
    /// =============================================================
    /// IVerificationRepository
    /// =============================================================
    /// Defines operations for managing verification records of employees.
    /// Verification records track the status of employee identity, 
    /// document verification, photos, and other related information.
    /// =============================================================
    /// </summary>
    public interface IVerificationRepository
    {
        /// <summary>
        /// Adds a new verification record for a specific employee.
        /// This is typically used when verifying identity documents, 
        /// updating status, or recording notes/photos during verification.
        /// </summary>
        /// <param name="employeeId">
        /// The unique identifier of the employee to which this record belongs.
        /// </param>
        /// <param name="record">
        /// A <see cref="VerificationRecord"/> object containing details such as:
        /// - VerifiedByAdminId: Admin who performed the verification
        /// - PhotoUrl: URL of the reference or verification photo
        /// - Status: Current verification status (Pending, Approved, Rejected, etc.)
        /// - Notes: Any additional notes or remarks
        /// - VerificationDate: Timestamp of the verification action
        /// </param>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation.
        /// </returns>
        Task AddVerificationRecordAsync(string employeeId, VerificationRecord record);
        Task<List<VerificationRecord>> GetVerificationRecordsAsync(string employeeId);
    }
}
