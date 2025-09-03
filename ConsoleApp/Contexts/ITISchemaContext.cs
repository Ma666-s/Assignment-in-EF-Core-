using ConsoleApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Contexts
{
    internal class ITISchemaContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.;Database=ITIDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
          =>  modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
       
        public DbSet<Student> Students {  get; set; }
        public DbSet<Department> Departments {  get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors {  get; set; }
        public DbSet<Topic> Topics {  get; set; }
        public DbSet<StudCourse> StudCourses {  get; set; }
        public DbSet<CourseInst> CourseInsts {  get; set; }
    }
}
