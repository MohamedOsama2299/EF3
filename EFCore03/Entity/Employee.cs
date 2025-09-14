using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore03.Entity
{
  public class Employee2
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; } 
        public int? Age { get; set; }
        public string Address{ get; set; }
        public DateTime HiringDate { get; set; }
        public int DeptId { get; set; }
        public virtual Department WorkFor  { get; set; }
    }
}
