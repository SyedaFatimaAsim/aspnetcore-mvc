namespace WebApplication2.Models
{
    public class EmployeeRepository : IEmployeeRepository
    {

        List<Employee> _employees;

        public EmployeeRepository()
        {
            _employees = new List<Employee>()
            {
                new Employee() { Id=1, Email= "abc@gmail.com", Department=ENDepartment.HR, Name ="Fatima" },
                 new Employee() { Id=1, Email= "fa@gmail.com", Department=ENDepartment.HR, Name ="Ayesha" },
                  new Employee() { Id=1, Email= "mar@gmail.com", Department=ENDepartment.HR, Name ="Mariha" },
            };
        }

        public Employee Add(Employee emp)
        {
            emp.Id = _employees.Max(x => x.Id)+1;
            _employees.Add(emp);

            return emp;
        }

        public Employee Delete(int id)
        {
            Employee emp = _employees.FirstOrDefault(x => x.Id == id);
            if(emp is not null)
              _employees.Remove(emp);

            return emp;
        }

        public List<Employee> GetAllEmployee()
        {
            return _employees;
        }

        public Employee GetEmployeeById(int id)
        {
            return _employees.Find(x => x.Id == id);
        }

        public Employee Update(Employee changedEmp)
        {
            Employee emp = _employees.FirstOrDefault(x => x.Id == changedEmp.Id);
            if (emp is not null)
            {
                emp.Name = changedEmp.Name;
                emp.Email = changedEmp.Email;
                emp.Department = changedEmp.Department;
            }

            return emp;
        }
    }
}
