using System;
using System.Web.Mvc;
using WaterlilyEmployeeApp.Service.Interfaces;
using WaterlilyEmployeeApp.Service.Services;
using WaterlilyEmployeeApp.Web.Models;

namespace WaterlilyEmployeeApp.Web.Controllers
{
    public class WorkingDayController : Controller
    {
        private readonly IWorkingDayService _workingDayService;

        public WorkingDayController()
        {
            _workingDayService = new WorkingDayService();
        }

        // GET: WorkingDay
        public ActionResult Index()
        {
            return View(new WorkingDayViewModel
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today
            });
        }

        // POST: WorkingDay
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(WorkingDayViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Check if dates are selected
                if (!model.StartDate.HasValue || !model.EndDate.HasValue)
                {
                    ModelState.AddModelError("", "Please select both start date and end date.");
                    return View(model);
                }

                // Calculate working days
                model.WorkingDays = _workingDayService.CalculateWorkingDays(
                    model.StartDate.Value,
                    model.EndDate.Value
                );

                model.Message = $"Working Days: {model.WorkingDays}";
                TempData["SuccessMessage"] = "Calculation complete!";
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                TempData["ErrorMessage"] = ex.Message;
            }

            return View(model);
        }
    }
}