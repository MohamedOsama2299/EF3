using EF3.Contexts;
using EF3.Entity;

namespace EF3
{
    internal class Program
    {
        static void Main()
        {
            //3 Ways to Generate Schema
            //TPC: Table Per Concrete Class
            //TPH: Table Per Hierarchy
            ////TPCC: Table Per Concert Class
            //using AppDbContext context = new AppDbContext();
            ////FullTimeEmployee emp1 = new FullTimeEmployee() { Name = "Mohamed", Salary = 4000, Address = "Cairo", Email = "Mohamed@gmail.com" };
            ////FullTimeEmployee emp2 = new FullTimeEmployee() { Name = "Ahmed", Salary = 1000, Address = "Mansoura", Email = "Ahmed@gmail.com" };
            ////PartTimeEmployee emp3 = new PartTimeEmployee() { Name = "Ali", HourlyRate = 50  , Address = "Alex", Email = "Ali2323@gmail.com" };
            ////PartTimeEmployee emp4 = new PartTimeEmployee() { Name = "Omar", HourlyRate = 20, Address = "Tanta", Email = "Omar455@gmail.com}" };
            //PartTimeEmployee emp5 = new PartTimeEmployee() { Name = "Amira", HourlyRate = 40, Address = "Tanta", Email = "amira455@gmail.com}" };
            //context.Add(emp5);

            ////context.Add(emp1);
            ////context.Add(emp2);
            ////context.Add(emp3);
            ////context.Add(emp4);
            //context.SaveChanges();
        }
    }
}
