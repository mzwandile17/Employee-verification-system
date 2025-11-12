using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemApplication.Services
{
    // =============================================================
    // AdminService
    // =============================================================
    // Handles business logic for managing admin accounts in the
    // Employee Verification System.
    // All repository calls are encapsulated here to separate concerns
    // from controllers.
    // =============================================================
    public class AdminService
    {
        private readonly IAdminRepository _adminRepository; // Repository for admin CRUD operations

        // =============================================================
        // Constructor
        // =============================================================
        // Injects repository dependency. Throws exception if null.
        // =============================================================
        public AdminService(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository ?? throw new ArgumentNullException(nameof(adminRepository));
        }

        // =============================================================
        // AuthenticateAsync
        // =============================================================
        // Authenticate admin by email and password
        // Only active admins (IsActive == true) are allowed
        // Throws ArgumentException if email or password is invalid
        // =============================================================
        public async Task<Admin> AuthenticateAsync(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                throw new ArgumentException("Email or password is invalid.");

            // Retrieve all admins from repository
            var allAdmins = await _adminRepository.GetAllAsync();

            // Match admin by email (case-insensitive), password, and active status
            var admin = allAdmins.FirstOrDefault(a =>
                a.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                a.Password == password && // TODO: consider hashing for production
                a.IsActive); // Only active admins

            return admin;
        }

        // =============================================================
        // GetAllAdminsAsync
        // =============================================================
        // Retrieve all admin accounts
        // =============================================================
        public Task<List<Admin>> GetAllAdminsAsync()
        {
            return _adminRepository.GetAllAsync(); // Delegates directly to repository
        }

        // =============================================================
        // GetByIdAsync
        // =============================================================
        // Retrieve a single admin by ID
        // =============================================================
        public Task<Admin> GetByIdAsync(string id)
        {
            return _adminRepository.GetByIdAsync(id);
        }

        // =============================================================
        // DeleteAsync
        // =============================================================
        // Permanently delete an admin by ID
        // Throws exception if ID is null
        // =============================================================
        public Task DeleteAsync(string id)
        {
            if (id == null) throw new ArgumentNullException(nameof(id));
            return _adminRepository.DeleteAsync(id);
        }

        // =============================================================
        // CreateAdminAsync
        // =============================================================
        // Create a new admin account
        // Throws exception if admin object is null
        // =============================================================
        public Task CreateAdminAsync(Admin admin)
        {
            if (admin == null) throw new ArgumentNullException(nameof(admin));
            return _adminRepository.CreateAsync(admin);
        }

        // =============================================================
        // UpdateAdminAsync
        // =============================================================
        // Update an existing admin's details
        // Throws exception if admin object is null
        // =============================================================
        public Task UpdateAdminAsync(Admin admin)
        {
            if (admin == null) throw new ArgumentNullException(nameof(admin));
            return _adminRepository.UpdateAsync(admin);
        }

        // =============================================================
        // DeactivateAdminAsync
        // =============================================================
        // Soft delete: deactivate an admin account without removing it
        // Throws exception if ID is null or empty
        // =============================================================
        public Task DeactivateAdminAsync(string id)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentNullException(nameof(id));
            return _adminRepository.DeactivateAsync(id);
        }
    }
}
