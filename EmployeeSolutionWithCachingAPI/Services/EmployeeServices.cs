using EmployeeSolutionWithCachingAPI.Models;
using EmployeeSolutionWithCachingAPI.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace EmployeeSolutionWithCachingAPI.Services
{
    public class EmployeeServices : IEmployeeServices
    {
        private readonly EmployeeDbContext _context;
        public readonly IMemoryCache memoryCache;
        private readonly IDistributedCache _redis;

        public EmployeeServices(EmployeeDbContext context, IMemoryCache memoryCache, IDistributedCache redis)
        {
            _context = context;
            this.memoryCache = memoryCache;
            _redis = redis;
        }
        public async Task<List<Employee>> GetEmployeesMemoryAsync()
        {
            if(!memoryCache.TryGetValue("employees",out List<Employee>employee))
            {
                employee = await _context.Employees.ToListAsync();
                memoryCache.Set("employees", employee, TimeSpan.FromSeconds(2));
            }
            return employee;
        }
        public async Task<List<Employee>>GetEmployeesRedisAsync()
        {
            var cachedData = await _redis.GetStringAsync("employees");
            if(cachedData == null)
            {
                var employee = await _context.Employees.ToListAsync();
                await _redis.SetStringAsync("employee", JsonSerializer.Serialize(employee), new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
                });

                return employee;
            }
            return JsonSerializer.Deserialize<List<Employee>>(cachedData);
        }
    }
}
