using ConsoleApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Department");

            builder.HasKey(d => d.DepartmentId);

            builder.Property(d => d.DepartmentId)
                   .HasColumnName("ID");

            builder.Property(d => d.Name)
                   .HasColumnName("Name")
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(d => d.InsId)
                   .HasColumnName("Ins_ID");

            builder.Property(d => d.HiringDate)
                   .HasColumnName("HiringDate");

            builder.HasOne(d => d.Head)
              .WithOne(i => i.Department)
              .HasForeignKey<Department>(d => d.InsId);
        }
    }

}
