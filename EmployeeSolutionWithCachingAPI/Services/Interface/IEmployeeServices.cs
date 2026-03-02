using EmployeeSolutionWithCachingAPI.Models;

namespace EmployeeSolutionWithCachingAPI.Services.Interface
{
    public interface IEmployeeServices
    {
        Task<List<Employee>> GetEmployeesMemoryAsync();
        Task<List<Employee>> GetEmployeesRedisAsync();
    }
}
