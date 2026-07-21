using System.Linq;
using System.Web.Mvc;
using WaterlilyEmployeeApp.Repository;
using WaterlilyEmployeeApp.Service.Interfaces;
using WaterlilyEmployeeApp.Service.Services;
using WaterlilyEmployeeApp.Web.Models;

namespace WaterlilyEmployeeApp.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController()
        {
            _employeeService = new EmployeeService();
        }

        // GET: Employee
        public ActionResult Index()
        {
            var employees = _employeeService.GetAllEmployees()
                .Select(e => new EmployeeViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    JobPosition = e.JobPosition
                }).ToList();

            return View(employees);
        }

        // GET: Employee/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EmployeeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Employee employee = new Employee
            {
                Name = model.Name,
                Email = model.Email,
                JobPosition = model.JobPosition
            };

            _employeeService.AddEmployee(employee);
            TempData["SuccessMessage"] = "Employee created successfully.";
            return RedirectToAction("Index");
        }

        // GET: Employee/Edit/5
        public ActionResult Edit(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);

            if (employee == null)
            {
                return HttpNotFound();
            }

            EmployeeViewModel model = new EmployeeViewModel
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                JobPosition = employee.JobPosition
            };

            return View(model);
        }

        // POST: Employee/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EmployeeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Employee employee = new Employee
            {
                Id = model.Id,
                Name = model.Name,
                Email = model.Email,
                JobPosition = model.JobPosition
            };

            _employeeService.UpdateEmployee(employee);
            TempData["SuccessMessage"] = "Employee updated successfully.";
            return RedirectToAction("Index");
        }
        // GET: Employee/Delete/5
        public ActionResult Delete(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);

            if (employee == null)
            {
                return HttpNotFound();
            }

            EmployeeViewModel model = new EmployeeViewModel
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                JobPosition = employee.JobPosition
            };

            return View(model);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            _employeeService.DeleteEmployee(id);
            TempData["SuccessMessage"] = "Employee deleted successfully.";
            return RedirectToAction("Index");
        }
    }
}