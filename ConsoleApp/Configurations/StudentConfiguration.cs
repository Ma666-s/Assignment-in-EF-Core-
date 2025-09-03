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
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Student");

            builder.HasKey(s => s.StudentId);

            builder.Property(s => s.StudentId)
                   .HasColumnName("ID");

            builder.Property(s => s.FirstName)
                   .HasColumnName("FName")
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(s => s.LastName)
                   .HasColumnName("LName")
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(s => s.Address)
                   .HasColumnName("Address")
                   .HasMaxLength(200)
                   .IsRequired(false);

            builder.Property(s => s.Age)
                   .HasColumnName("Age");

            builder.Property(s => s.DepId)
                   .HasColumnName("Dep_Id");

            builder.HasOne(s => s.StudCourse)
              .WithOne(sc => sc.Student)
              .HasForeignKey<StudCourse>(sc => sc.StudId);
        }
    }
}
