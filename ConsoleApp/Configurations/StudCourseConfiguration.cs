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
    public class StudCourseConfiguration : IEntityTypeConfiguration<StudCourse>
    {
        public void Configure(EntityTypeBuilder<StudCourse> builder)
        {
            builder.ToTable("Stud_Course");

            builder.HasKey(sc => new { sc.StudId, sc.CourseId });

            builder.Property(sc => sc.StudId)
                   .HasColumnName("stud_ID");

            builder.Property(sc => sc.CourseId)
                   .HasColumnName("Course_ID");

            builder.Property(sc => sc.Grade)
                   .HasColumnName("Grade")
                   .HasMaxLength(10);
        }
    }

}
