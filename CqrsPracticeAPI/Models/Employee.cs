using System.ComponentModel.DataAnnotations;

namespace CqrsPracticeAPI.Models
{
    public class Employee
    {
        [Key]
        public int EmpID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Salary { get; set; }
    }
}
