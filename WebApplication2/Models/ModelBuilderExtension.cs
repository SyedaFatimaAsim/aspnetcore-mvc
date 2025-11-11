using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Models
{
    public static class ModelBuilderExtension
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().HasData(
               new Employee()
               {
                   Id = 1,
                   Name = "Umer",
                   Department = ENDepartment.Development,
                   Email = "umer@gmail.com",
                   PhotoPath = ""

               },
                new Employee()
                {
                    Id = 2,
                    Name = "Ali Riaz",
                    Department = ENDepartment.Development,
                    Email = "ali@gmail.com",
                    PhotoPath="",

                }
              );
        }
    }
}
