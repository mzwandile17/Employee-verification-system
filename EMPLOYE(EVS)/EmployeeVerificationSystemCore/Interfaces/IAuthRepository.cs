using EmployeeVerificationSystemCore.Entities;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemCore.Interfaces
{
    /// <summary>
    /// =============================================================
    /// IAuthRepository
    /// =============================================================
    /// Defines authentication-related operations for Admin accounts.
    /// Implementations handle login verification and admin retrieval.
    /// =============================================================
    /// </summary>
    public interface IAuthRepository
    {
        /// <summary>
        /// Authenticates an admin by verifying email and password.
        /// </summary>
        /// <param name="email">Admin's email address</param>
        /// <param name="password">Admin's password (hashed or plain depending on implementation)</param>
        /// <returns>
        /// Admin object if authentication is successful; otherwise null.
        /// </returns>
        Task<Admin> LoginAsync(string email, string password);

        /// <summary>
        /// Retrieves an admin by their email address.
        /// Used for password recovery or email-based operations.
        /// </summary>
        /// <param name="email">Admin's email address</param>
        /// <returns>
        /// Admin object if found; otherwise null.
        /// </returns>
        Task<Admin> GetAdminByEmailAsync(string email);
    }
}
