using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EFCore03.Contexts
{
    internal class AppDbContext2 : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Entity.Employee2> Employees2 { get; set; }
        public DbSet<Entity.Department> Departments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies();
            optionsBuilder.UseSqlServer("Server=MOHAMEDOSAMA\\SQLEXPRESS03;Database=Inhertance_Example_Db;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
