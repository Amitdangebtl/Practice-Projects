using CqrsPracticeAPI.Queries;

namespace CqrsPracticeAPI.Commands
{
    public class UpdateEmployeeCommand
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string Email { get; set; }
        public int Salary { get; set; }
    }
}
