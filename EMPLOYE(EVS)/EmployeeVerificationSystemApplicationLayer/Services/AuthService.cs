using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using System;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemApplication.Services
{
    // =============================================================
    // AuthService
    // =============================================================
    // Provides authentication-related operations for Admins.
    // Encapsulates login and retrieval logic via IAuthRepository.
    // =============================================================
    public class AuthService
    {
        private readonly IAuthRepository _authRepository; // Repository for admin authentication

        // =============================================================
        // Constructor
        // =============================================================
        // Injects repository dependency. Throws exception if null.
        // =============================================================
        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository ?? throw new ArgumentNullException(nameof(authRepository));
        }

        // =============================================================
        // LoginAsync
        // =============================================================
        // Authenticate an admin by verifying email and password.
        // Returns Admin object if successful; null otherwise.
        // =============================================================
        public async Task<Admin> LoginAsync(string email, string password)
        {
            // Validate inputs to avoid unnecessary repository calls
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;

            // Delegate authentication to repository
            var admin = await _authRepository.LoginAsync(email, password);

            return admin;
        }

        // =============================================================
        // GetAdminByEmailAsync
        // =============================================================
        // Retrieve an admin by email. Useful for password recovery.
        // Returns Admin object if found; null if not found or invalid input.
        // =============================================================
        public async Task<Admin> GetAdminByEmailAsync(string email)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(email))
                return null;

            // Fetch admin from repository
            var admin = await _authRepository.GetAdminByEmailAsync(email);

            return admin;
        }
    }
}

