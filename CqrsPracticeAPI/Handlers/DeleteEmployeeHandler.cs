using CqrsPracticeAPI.Commands;
using CqrsPracticeAPI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace CqrsPracticeAPI.Handlers
{
    public class DeleteEmployeeHandler
    {
        private readonly AppDbContext _context;

        public DeleteEmployeeHandler(AppDbContext context)
        {
            _context = context;
        }

        public bool Handler(DeleteEmployeeCommand command)
        {
            
            var emp = _context.Employees
               .FirstOrDefault(e => e.EmpID == command.EmpID);

            if (emp == null)
            {
                return false;
            }
            _context.Employees.Remove(emp);
            _context.SaveChanges();
            return true;
        }

    }
}
