using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; }

        [Required, StringLength(50)]
        public string Department { get; set; }

        [Required]
        public decimal Salary { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }
    }
}
