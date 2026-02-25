using CqrsPracticeAPI.Commands;
using CqrsPracticeAPI.Data;
using CqrsPracticeAPI.Models;
using Microsoft.EntityFrameworkCore;


namespace CqrsPracticeAPI.Handlers
{
    public class UpdateEmployeeHandler
    {
        private readonly AppDbContext _dbContext;

        public UpdateEmployeeHandler(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public bool Handle(UpdateEmployeeCommand command)
        {

            var emp = _dbContext.Employees
                .FirstOrDefault(e => e.EmpID == command.EmpId);

            if (emp == null)
                return false;

            emp.Name = command.EmpName;
            emp.Email = command.Email;
            emp.Salary = command.Salary;

            _dbContext.SaveChanges();

            return true;
        }
    }
}