namespace EmployeePortal.Models
{
    public class Department
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }

        public ICollection<Designation>? Departments { get; set; } = new List<Designation>();

        public List<Employee>? Employees { get; set; }

    }
}
