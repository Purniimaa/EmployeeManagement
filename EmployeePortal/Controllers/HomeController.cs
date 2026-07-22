using EmployeePortal.Models;
using EmployeePortal.Services;
using EmployeePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EmployeePortal.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly EmployeeService _employeeService;

        public HomeController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new HomeViewModel
            {
                TotalEmployees = await _employeeService.GetTotalEmployeesAsync(),
                DepartmentsCount = await _employeeService.GetDepartmentsCountAsync(),
                EmployeeTypeCounts = await _employeeService.GetEmployeeTypeCountsAsync(),
                RecentEmployees = await _employeeService.GetRecentEmployeesAsync(5)
            };
            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
