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
    internal class DepartmentConfigrations : IEntityTypeConfiguration<Entity.Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {

            builder.Property(D => D.Id).UseIdentityColumn(100, 100);
          builder.Property(P=>P.Name).HasColumnName("DepartmentName").HasColumnType("varchar").HasMaxLength(100);

        }
    }
}
