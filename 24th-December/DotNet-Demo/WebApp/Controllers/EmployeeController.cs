using Microsoft.AspNetCore.Mvc;
using WebApp.Models;

namespace WebApp.Controllers
{
    public class EmployeeController : Controller
    {
        private static readonly List<Employee> Employees = new();

        [HttpGet]
        public IActionResult Register()
        {
            return View(new Employee());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            Employees.Add(employee);
            return View("Details", employee);
        }

        [HttpGet]
        public IActionResult Details(Employee employee)
        {
            return View(employee);
        }
    }
}
