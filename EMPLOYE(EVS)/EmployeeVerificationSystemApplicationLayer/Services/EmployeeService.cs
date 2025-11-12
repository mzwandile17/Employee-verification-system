using EmployeeVerificationSystem.Core.Entities;
using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemApplicationLayer.Services
{
    // =============================================================
    // EmployeeService
    // =============================================================
    // Handles business logic for Employee data.
    // Includes syncing Treasury employees, CRUD operations,
    // and updating photos.
    // =============================================================
    public class EmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;           // EVS employee data
        private readonly ITreasuryEmployeeRepository _treasuryRepository;   // Treasury source
        private readonly IApplicationRepository _applicationRepository;     // Employee applications
        private readonly IVerificationRepository _verificationRepository;   // Verification records

        // =============================================================
        // Constructor
        // =============================================================
        public EmployeeService(
            IEmployeeRepository employeeRepository,
            ITreasuryEmployeeRepository treasuryRepository,
            IApplicationRepository applicationRepository,
            IVerificationRepository verificationRepository)
        {
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
            _treasuryRepository = treasuryRepository ?? throw new ArgumentNullException(nameof(treasuryRepository));
            _applicationRepository = applicationRepository ?? throw new ArgumentNullException(nameof(applicationRepository));
            _verificationRepository = verificationRepository ?? throw new ArgumentNullException(nameof(verificationRepository));
        }

        // =============================================================
        // SyncFromTreasuryAsync
        // =============================================================
        // Synchronizes all Treasury employees into EVS.
        // - Updates existing employees
        // - Creates applications and verification records for new employees
        // =============================================================
        public async Task SyncFromTreasuryAsync()
        {
            var treasuryEmployees = await _treasuryRepository.GetAllEmployeesAsync();
            var evsEmployees = await _employeeRepository.GetAllAsync();

            foreach (var treasuryEmp in treasuryEmployees)
            {
                // Check if employee already exists in EVS
                var existingEmployee = evsEmployees.FirstOrDefault(e => e.EmployeeId == treasuryEmp.EmployeeId);

                var evsEmployee = new Employee
                {
                    EmployeeId = treasuryEmp.EmployeeId, // keep Treasury ID
                    FirstName = treasuryEmp.FirstName ?? "N/A",
                    LastName = treasuryEmp.LastName ?? "N/A",
                    email = treasuryEmp.email ?? "",
                    Department = treasuryEmp.Department ?? "Unknown",
                    Position = treasuryEmp.Position ?? "",
                    ContactNumber = treasuryEmp.ContactNumber ?? "",
                    ReferencePhoto = treasuryEmp.ReferencePhoto ?? "",
                    Gender = treasuryEmp.Gender ?? "Not specified",
                    MaritalStatus = treasuryEmp.MaritalStatus ?? "Not specified",
                    DateOfBirth = treasuryEmp.DateOfBirth,
                    Status = existingEmployee?.Status ?? EmployeeStatus.NotStarted, // preserve status if exists
                    SourceId = treasuryEmp.SourceId ?? "",
                    LastSyncedAt = Timestamp.FromDateTime(DateTime.UtcNow),
                    VerificationRecords = existingEmployee?.VerificationRecords ?? new List<VerificationRecord>(),
                    IdNumber = treasuryEmp.IdNumber ?? "",
                    WorkId = treasuryEmp.WorkId ?? "",
                    Race = treasuryEmp.Race ?? "",
                    Password = treasuryEmp.Password ?? "",
                    PhotoVerification = treasuryEmp.PhotoVerification ?? ""
                };

                // Safe update: merge instead of overwrite
                await _employeeRepository.UpdateAsync(evsEmployee);

                // Create application/verification only for new employees
                if (existingEmployee == null)
                {
                    var application = new EmployeeVerificationSystemCore.Entities.Application
                    {
                        EmployeeId = evsEmployee.EmployeeId,
                        Status = EmployeeStatus.NotStarted,
                        SubmissionDate = Timestamp.FromDateTime(DateTime.UtcNow),
                        UpdatedAt = Timestamp.FromDateTime(DateTime.UtcNow),
                        IdentityDocument = "",
                        EmploymentContract = "",
                        ProofOfAddress = ""
                    };
                    await _applicationRepository.UpdateAsync(application);

                    var verification = new VerificationRecord
                    {
                        VerifiedByAdminId = "System",
                        Status = EmployeeStatus.NotStarted,
                        VerificationDate = Timestamp.FromDateTime(DateTime.UtcNow),
                        Notes = "Initial verification record"
                    };
                    await _verificationRepository.AddVerificationRecordAsync(evsEmployee.EmployeeId, verification);
                }
            }
        }

        // =============================================================
        // GetAllAsync
        // =============================================================
        // Retrieves all employees from EVS
        // =============================================================
        public Task<List<Employee>> GetAllAsync() => _employeeRepository.GetAllAsync();

        // =============================================================
        // GetByIdAsync
        // =============================================================
        // Retrieves a single employee by EmployeeId
        // =============================================================
        public Task<Employee?> GetByIdAsync(string employeeId) => _employeeRepository.GetByIdAsync(employeeId);

        // =============================================================
        // UpdateAsync
        // =============================================================
        // Updates employee details
        // =============================================================
        public Task UpdateAsync(Employee employee) => _employeeRepository.UpdateAsync(employee);

        // =============================================================
        // UpdatePhotoAsync
        // =============================================================
        // Updates an employee's reference photo URL
        // Throws ArgumentNullException if parameters are invalid
        // =============================================================
        public async Task UpdatePhotoAsync(string employeeId, string photoUrl)
        {
            if (string.IsNullOrEmpty(employeeId)) throw new ArgumentNullException(nameof(employeeId));
            if (string.IsNullOrEmpty(photoUrl)) throw new ArgumentNullException(nameof(photoUrl));

            await _employeeRepository.UpdatePhotoAsync(employeeId, photoUrl);
        }
    }
}
