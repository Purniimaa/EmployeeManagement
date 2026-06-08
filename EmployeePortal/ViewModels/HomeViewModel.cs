using EmployeePortal.Models;

namespace EmployeePortal.ViewModels
{
    public class HomeViewModel
    {
        public int TotalEmployees { get; set; }
        public int DepartmentsCount { get; set; }
        public Dictionary<string, int> EmployeeTypeCounts { get; set; } = new Dictionary<string, int>();
        public List<Employee> RecentEmployees { get; set; } = new List<Employee>();
    }
}
