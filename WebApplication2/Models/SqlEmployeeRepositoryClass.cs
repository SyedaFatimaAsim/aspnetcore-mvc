
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace WebApplication2.Models
{
    public class SqlEmployeeRepositoryClass : IEmployeeRepository
    {
        AppDbContext _dbContext;
        public SqlEmployeeRepositoryClass(AppDbContext appDbContext)
        {
            _dbContext = appDbContext;

        }

        public Employee Add(Employee emp)
        {
           _dbContext.Employees.Add(emp);
            _dbContext.SaveChanges();
            return emp;
        }

        public Employee Delete(int id)
        {
            Employee emp = _dbContext.Employees.Find(id);
            if (emp != null)
            {
                _dbContext.Employees.Remove(emp);
                _dbContext.SaveChanges();
            }

            return emp;
        }

        public List<Employee> GetAllEmployee()
        {
            return _dbContext.Employees.ToList();
        }

        public Employee GetEmployeeById(int id)
        {
            return _dbContext.Employees.Find(id);
        }

        public Employee Update(Employee changedEmp)
        {
            var emp = _dbContext.Employees.Attach(changedEmp);
            emp.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            _dbContext.SaveChanges();

            return changedEmp;
        }
    }
}
