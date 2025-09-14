using EFCore03.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore03.Configrations
{
    internal class EmployeeConfigrations : IEntityTypeConfiguration<Entity.Employee2>
    {
        public void Configure(EntityTypeBuilder<Employee2> builder)
        {
            builder.Property(D=>D.Id).UseIdentityColumn(20, 10);
            builder.Property(P => P.Name).HasColumnName("EmployeeName").HasColumnType("nvarchar").HasMaxLength(150);
            builder.Property(P => P.Salary).HasColumnType("money");
            builder.Property(P => P.Address).HasColumnType("nvarchar").HasMaxLength(200);
            builder.HasOne(E => E.WorkFor).WithMany(D => D.Employees2).HasForeignKey(E => E.DeptId); 

        }
    }
}
