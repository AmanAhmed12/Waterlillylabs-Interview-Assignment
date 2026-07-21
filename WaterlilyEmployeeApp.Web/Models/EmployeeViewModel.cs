using System.ComponentModel.DataAnnotations;

namespace WaterlilyEmployeeApp.Web.Models
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Employee Name")]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Job Position")]
        public string JobPosition { get; set; }
    }
}