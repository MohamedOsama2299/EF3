using EFCore03.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace EFCore03
{
    internal class Program
    {
        static void Main()
        {

            //using var context = new AppDbContext2();
            //            var department = new List<Entity.Department>
            //{
            //    new Entity.Department { Name = "HR" },
            //    new Entity.Department { Name = "PR" },
            //    new Entity.Department { Name = "IT" },
            //};

            //            var employees = new List<Entity.Employee2>
            //{
            //    new Entity.Employee2 { Name = "Ahmed Ali", Address = "Cairo", Age = 29, Salary = 12000, WorkFor = department[0] },
            //    new Entity.Employee2 { Name = "Omar Ali", Address = "Giza", Age = 32, Salary = 12000, WorkFor = department[1] },
            //    new Entity.Employee2 { Name = "Mona Ali", Address = "Cairo", Age = 25, Salary = 13000, WorkFor = department[2] },
            //    new Entity.Employee2 { Name = "Ahmed khaled", Address = "Nasr City", Age = 30, Salary = 17000, WorkFor = department[0] },
            //    new Entity.Employee2 { Name = "Mariam Ahmed ", Address = "Alex", Age = 29, Salary = 10000, WorkFor = department[1] },
            //    new Entity.Employee2 { Name = "Maha Ahmed ", Address = "Alex", Age = 29, Salary = 14000, WorkFor = department[2] },
            //    new Entity.Employee2 { Name = "Mohamed Ali", Address = "Cairo", Age = 33, Salary = 18000, WorkFor = department[0] },
            //};
            //            context.Departments.AddRange(department);
            //            context.Employees2.AddRange(employees);
            //            context.SaveChanges();
            //var employee= context.Employees2.FirstOrDefault(e => e.Id == 10);
            //Console.WriteLine(employee?.Id??0);
            //Console.WriteLine(employee?.Name??"NA");
            //Console.WriteLine(employee?.Salary ??0.0f);
            //Console.WriteLine(employee?.Address??"NA");
            //Console.WriteLine(employee?.HiringDate??DateTime.Now);
            //Console.WriteLine(employee?.DeptId??0);
            //Console.WriteLine(employee?.WorkFor?.Name ??"NA");

            //var department = context.Departments.FirstOrDefault(D=>D.Id==100);
            //Console.WriteLine(department.Name);

            //foreach(var item in department.Employees2)
            //{
            //    Console.WriteLine(item);
            //}
            //Don't :loading Any navigational   Property
            //EF Core loading  navigational   Property
            //2.Eager Loading
            //3.Lazing Loading


            #region Explicit Loading
            ////1.Explicit Loading
            //var employee = context.Employees2.FirstOrDefault(e => e.Id == 10);
            //context.Entry(employee).Reference("WorkFor").Load();
            //    Console.WriteLine(employee?.Id ?? 0);
            //Console.WriteLine(employee?.Name ?? "NA");
            //Console.WriteLine(employee?.Salary ?? 0.0f);
            //Console.WriteLine(employee?.Address ?? "NA");
            //Console.WriteLine(employee?.HiringDate ?? DateTime.Now);
            //Console.WriteLine(employee?.DeptId ?? 0);
            //Console.WriteLine(employee?.WorkFor?.Name ?? "NA");


            //var department = context.Departments.FirstOrDefault(D => D.Id == );

            //context.Entry(department).Collection(D => D.Employees2).Load();
            //Console.WriteLine(department.Name);

            //foreach (var item in department.Employees2)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            //    Don't :loading Any navigational   Property
            //    EF Core loading navigational   Property
            //1.Explicit Loading
            //    2.Eager Loading
            //    3.Lazing Loading
            //}

            #region Eager Loading
            //2.Eager Loading
            //var employee = context.Employees2.Include(E => E.WorkFor).FirstOrDefault(e => e.Id == 10);
            //Console.WriteLine(employee?.Id ?? 0);
            //Console.WriteLine(employee?.Name ?? "NA");
            //Console.WriteLine(employee?.Salary ?? 0.0f);
            //Console.WriteLine(employee?.Address ?? "NA");
            //Console.WriteLine(employee?.HiringDate ?? DateTime.Now);
            //Console.WriteLine(employee?.DeptId ?? 0);
            //Console.WriteLine(employee?.WorkFor?.Name ?? "NA");

            //var department = context.Departments.Include(D => D.Employees2).FirstOrDefault(D => D.Id == 100);
            //Console.WriteLine(department.Name);

            //foreach (var item in department.Employees2)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region Lazing Loading
            ////3.Lazing Loading
            ////3.1Install-Package Microsoft.EntityFrameworkCore.Proxies
            ////3.2 Update OnConfig(),Use use UseLazyLoadingProxies()
            ////3.3 Make all entities Public  
            ////3.4 Make all navigational properties virtual


            //var employee = context.Employees2.FirstOrDefault(e => e.Id == 10);
            //Console.WriteLine(employee?.Id ?? 0);
            //Console.WriteLine(employee?.Name ?? "NA");
            //Console.WriteLine(employee?.Salary ?? 0.0f);
            //Console.WriteLine(employee?.Address ?? "NA");
            //Console.WriteLine(employee?.HiringDate ?? DateTime.Now);
            //Console.WriteLine(employee?.DeptId ?? 0);
            //Console.WriteLine(employee?.WorkFor?.Name ?? "NA");

            //var department = context.Departments.FirstOrDefault(D => D.Id == 100);
            //Console.WriteLine(department.Name);

            //foreach (var item in department.Employees2)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region join operators--join

            //join operators--join
            //using var context = new AppDbContext2();
            //context.Employees2.Join(context.Departments,E=>E.DeptId,D=>D.Id,(E,D)=>new
            //{
            //  EmpId=  E.Id,
            //   EmpName= E.Name,
            //   EmpSalary= E.Salary,
            //    DeptName=D.Name

            //}); 
            #endregion

        }
    }
}