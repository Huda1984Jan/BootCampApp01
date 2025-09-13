using System.ComponentModel.DataAnnotations;

namespace BootCamp_App.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; }
        public decimal Salary { get; set; } = 0;
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
