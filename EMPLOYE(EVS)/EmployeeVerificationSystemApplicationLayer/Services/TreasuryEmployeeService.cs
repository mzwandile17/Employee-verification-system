using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemApplicationLayer.Services
{
    // =============================================================
    // TreasuryEmployeeService
    // =============================================================
    // Service layer for interacting with Treasury employee data.
    // Handles:
    // - Fetching all employees
    // - Fetching single employee by SourceId
    // - Checking if an employee exists
    // =============================================================
    public class TreasuryEmployeeService
    {
        private readonly ITreasuryEmployeeRepository _treasuryRepository; // Repository for Treasury employees

        // =============================================================
        // Constructor
        // =============================================================
        // Injects ITreasuryEmployeeRepository dependency
        // =============================================================
        public TreasuryEmployeeService(ITreasuryEmployeeRepository treasuryRepository)
        {
            _treasuryRepository = treasuryRepository ?? throw new ArgumentNullException(nameof(treasuryRepository));
        }

        // =============================================================
        // GetAllEmployeesAsync
        // =============================================================
        // Retrieves all employees from the Treasury database
        // =============================================================
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            try
            {
                return await _treasuryRepository.GetAllEmployeesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching employees from Treasury database.", ex);
            }
        }

        // =============================================================
        // GetEmployeeBySourceIdAsync
        // =============================================================
        // Retrieves a single employee by SourceId
        // Throws ArgumentNullException if sourceId is null or empty
        // =============================================================
        public async Task<Employee> GetEmployeeBySourceIdAsync(string sourceId)
        {
            if (string.IsNullOrEmpty(sourceId))
                throw new ArgumentNullException(nameof(sourceId), "SourceId cannot be null or empty.");

            try
            {
                return await _treasuryRepository.GetEmployeeByIdAsync(sourceId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching employee with SourceId '{sourceId}' from Treasury database.", ex);
            }
        }

        // =============================================================
        // EmployeeExistsAsync
        // =============================================================
        // Checks whether an employee exists in the Treasury database
        // Returns true if found, false otherwise
        // =============================================================
        public async Task<bool> EmployeeExistsAsync(string sourceId)
        {
            try
            {
                var employee = await GetEmployeeBySourceIdAsync(sourceId);
                return employee != null;
            }
            catch
            {
                // If any error occurs (e.g., employee not found), consider it non-existent
                return false;
            }
        }
    }
}


