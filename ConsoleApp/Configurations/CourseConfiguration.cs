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
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Course");

            builder.HasKey(c => c.CourseId);

            builder.Property(c => c.CourseId)
                   .HasColumnName("ID");

            builder.Property(c => c.Duration)
                   .HasColumnName("Duration");

            builder.Property(c => c.Name)
                   .HasColumnName("Name")
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(c => c.Description)
                   .HasColumnName("Description")
                   .HasMaxLength(500);

            builder.Property(c => c.TopId)
                   .HasColumnName("Top_ID");

            builder.HasOne(c => c.Topic)
              .WithOne(t => t.Course)
              .HasForeignKey<Course>(c => c.TopId);
        }
    }

}
