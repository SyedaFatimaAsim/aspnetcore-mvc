namespace WebApplication2.Models
{
    public interface IEmployeeRepository
    {
        public List<Employee> GetAllEmployee();
        public Employee GetEmployeeById(int id);
        public Employee Add(Employee emp);
        public Employee Update(Employee changedEmp);
        public Employee Delete(int id);
    }
}
