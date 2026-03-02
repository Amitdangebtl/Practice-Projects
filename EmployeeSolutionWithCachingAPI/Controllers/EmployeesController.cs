using EmployeeSolutionWithCachingAPI.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeSolutionWithCachingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeServices _services;
        public EmployeesController(IEmployeeServices services)
        {
            _services = services;
        }

        [HttpGet("Memory")]
        public async Task<IActionResult> GetMemory()
        {
            var data = await _services.GetEmployeesMemoryAsync();
            return Ok(data);
        }

        [HttpGet("Redis")]
        public async Task<IActionResult> GetRedis()
        {
            var data = await _services.GetEmployeesMemoryAsync();
            return Ok(data);
        }
    }
    
}
