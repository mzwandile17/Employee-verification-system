using EmployeeVerificationSystemCore.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemCore.Interfaces
{
    public interface ITreasuryEmployeeRepository
    {
        Task<List<Employee>> GetAllEmployeesAsync();
        Task<Employee> GetEmployeeByIdAsync(string sourceId);
    }
}
