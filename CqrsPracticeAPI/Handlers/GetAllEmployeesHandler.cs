using CqrsPracticeAPI.Data;
using CqrsPracticeAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CqrsPracticeAPI.Handlers
{
    public class GetAllEmployeesHandler
    {
        private readonly AppDbContext _context;

        public GetAllEmployeesHandler(AppDbContext context)
        {
            _context = context;
        }
        public List<Employee> GetAllEmployees()
        {
            var data = _context.Employees.ToList();
            return data;
        }
    }
}
