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
    public class CourseInstConfiguration : IEntityTypeConfiguration<CourseInst>
    {
        public void Configure(EntityTypeBuilder<CourseInst> builder)
        {
            builder.ToTable("Course_Inst");

            builder.HasKey(ci => new { ci.InstId, ci.CourseId });

            builder.Property(ci => ci.InstId).HasColumnName("inst_ID");
            builder.Property(ci => ci.CourseId).HasColumnName("Course_ID");
            builder.Property(ci => ci.Evaluate).HasColumnName("evaluate").HasMaxLength(50);

            
            builder.HasOne(ci => ci.Instructor)
                   .WithMany(i => i.CourseInsts)
                   .HasForeignKey(ci => ci.InstId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ci => ci.Course)
                   .WithMany(c => c.CourseInsts)
                   .HasForeignKey(ci => ci.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }


}
