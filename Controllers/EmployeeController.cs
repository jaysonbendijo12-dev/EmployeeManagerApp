

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;

namespace EmployeeManagerApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // DISPLAY AND SEARCH EMPLOYEES
        public IActionResult Index(string searchString)
        {
            var employeeList = _context.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                employeeList = employeeList.Where(e =>
                    e.FullName.Contains(searchString) ||
                    e.Department.Contains(searchString));
            }

            ViewData["CurrentFilter"] = searchString;

            return View(employeeList.ToList());
        }

        // SHOW CREATE FORM
        public IActionResult Create()
        {
            return View();
        }

        // SAVE NEW EMPLOYEE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(employee);
        }

        // SHOW EDIT FORM
        public IActionResult Edit(int id)
        {
            var employee = _context.Employees.Find(id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // UPDATE EMPLOYEE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee updatedEmployee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Update(updatedEmployee);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(updatedEmployee);
        }

        // DELETE EMPLOYEE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var employee = _context.Employees.Find(id);

            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
