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
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.ToTable("Instructor");

            builder.HasKey(i => i.InstructorId);

            builder.Property(i => i.InstructorId)
                   .HasColumnName("ID");

            builder.Property(i => i.Name)
                   .HasColumnName("Name")
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(i => i.Salary)
                   .HasColumnName("Salary");

            builder.Property(i => i.Address)
                   .HasColumnName("Adress") // typo in DB
                   .HasMaxLength(200);

            builder.Property(i => i.HourRateBonus)
                   .HasColumnName("HourRateBouns");

            builder.Property(i => i.DeptId)
                   .HasColumnName("Dept_ID");

            builder.HasOne(i => i.CourseInst)
              .WithOne(ci => ci.Instructor)
              .HasForeignKey<CourseInst>(ci => ci.InstId);
        }
    }

}
