using System;
using System.ComponentModel.DataAnnotations;

namespace WaterlilyEmployeeApp.Web.Models
{
    public class WorkingDayViewModel
    {
        [Required]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        public DateTime? EndDate { get; set; }

        public int WorkingDays { get; set; }

        public string Message { get; set; }
    }
}