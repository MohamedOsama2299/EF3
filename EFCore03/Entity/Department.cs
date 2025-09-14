using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore03.Entity
{
   public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreateAt { get; set; }= DateTime.UtcNow;
        public virtual List <Employee2> Employees2 { get; set; } 
    }
}
