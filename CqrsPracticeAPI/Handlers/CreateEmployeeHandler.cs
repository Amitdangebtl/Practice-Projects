using CqrsPracticeAPI.Data;
using CqrsPracticeAPI.Models;
using CqrsPracticeAPI.Commands;
using Microsoft.AspNetCore.Mvc;

namespace CqrsPracticeAPI.Handlers
{
    public class CreateEmployeeHandler
    {
        private readonly AppDbContext _appDbContext;
        public CreateEmployeeHandler(AppDbContext context)
        {
            _appDbContext = context;
        }
        public void Create(CreateEmployeeCommand createEmployeeCommand)
        {
            var emp = new Employee
            {
                Name = createEmployeeCommand.Name,
                Email = createEmployeeCommand.Email,
                Salary = createEmployeeCommand.Salary
            };
            _appDbContext.Employees.Add(emp);
            _appDbContext.SaveChanges();
        }
    }
}
