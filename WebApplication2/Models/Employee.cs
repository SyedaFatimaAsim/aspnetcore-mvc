using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required, MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        public string Name { get; set; }
        [Display(Name = "Office Email")]
        [RegularExpression(@"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$",
               ErrorMessage = "Invalid email format")]
        [Required]
        public string Email { get; set; }
        [Required]
        public ENDepartment? Department { get; set; } // to make Department option we need to make it nullable

        
        public string? PhotoPath { get; set; }
    }
}
