using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemApplication.Services
{
    // =============================================================
    // EmployeeSyncService
    // =============================================================
    // Handles synchronization of employees from Treasury to EVS.
    // Ensures all Treasury employees exist in the EVS repository.
    // =============================================================
    public class EmployeeSyncService
    {
        private readonly ITreasuryEmployeeRepository _treasuryRepo; // Treasury employee source
        private readonly IEmployeeRepository _evsRepo;             // EVS employee repository

        // =============================================================
        // Constructor
        // =============================================================
        // Injects Treasury and EVS repositories
        // =============================================================
        public EmployeeSyncService(ITreasuryEmployeeRepository treasuryRepo, IEmployeeRepository evsRepo)
        {
            _treasuryRepo = treasuryRepo ?? throw new System.ArgumentNullException(nameof(treasuryRepo));
            _evsRepo = evsRepo ?? throw new System.ArgumentNullException(nameof(evsRepo));
        }

        // =============================================================
        // SyncEmployeesAsync
        // =============================================================
        // Synchronizes all employees from Treasury to EVS.
        // - Updates or adds employees in EVS repository.
        // - Returns a list of synced employees.
        // =============================================================
        public async Task<List<Employee>> SyncEmployeesAsync()
        {
            // Fetch all employees from Treasury
            var treasuryEmployees = await _treasuryRepo.GetAllEmployeesAsync();

            // Track employees successfully synced
            var syncedEmployees = new List<Employee>();

            // Loop through each Treasury employee
            foreach (var emp in treasuryEmployees)
            {
                // Update or add the employee in EVS repository
                await _evsRepo.UpdateAsync(emp);

                // Track synced employee
                syncedEmployees.Add(emp);
            }

            return syncedEmployees;
        }
    }
}
