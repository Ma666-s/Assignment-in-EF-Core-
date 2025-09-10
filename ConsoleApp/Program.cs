using ConsoleApp.Contexts;
using ConsoleApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ITISchemaContext context = new ITISchemaContext();
            /* -------- ( Student Table ) --------- */

            // ===== CREATE =====
            //var student = new Student
            //{
            //    FirstName = "Ahmed",
            //    LastName = "Hassan",
            //    Address = "Cairo",
            //    Age = 23,
            //    DepId = 1
            //};
            //context.Students.Add(student);
            //context.SaveChanges();
            //Console.WriteLine($"Student Added with ID = {student.StudentId}");

            // ===== READ =====
            //var s = context.Students
            //               .Include(st => st.Department) // eager loading
            //               .FirstOrDefault(st => st.StudentId == student.StudentId);
            //if (s != null)
            //    Console.WriteLine($"Student: {s.FirstName} {s.LastName}, Dept: {s.Department?.Name}");

            //// ===== UPDATE =====
            //if (s != null)
            //{
            //    s.Address = "Alexandria";
            //    context.SaveChanges();
            //    Console.WriteLine("Student updated successfully");
            //}

            //// ===== DELETE =====
            //if (s != null)
            //{
            //    context.Students.Remove(s);
            //    context.SaveChanges();
            //    Console.WriteLine("Student deleted successfully");
            //}

            /* -------- ( Department Table ) --------- */

            // CREATE
            //var dept = new Department { Name = "Computer Science" };
            //context.Departments.Add(dept);
            //context.SaveChanges();
            //Console.WriteLine($"Department Added with ID = {dept.DepartmentId}");

            //// READ
            //var d = context.Departments
            //               .Include(dep => dep.Students)
            //               .FirstOrDefault(dep => dep.DepartmentId == dept.DepartmentId);
            //Console.WriteLine($"Department: {d?.Name}, Students Count: {d?.Students.Count}");

            //// UPDATE
            //if (d != null)
            //{
            //    d.Name = "Information Systems";
            //    context.SaveChanges();
            //}

            //// DELETE
            //if (d != null)
            //{
            //    context.Departments.Remove(d);
            //    context.SaveChanges();
            //}

            /* -------- ( Topic Table ) --------- */

            //var topic = new Topic { Name = "OOP" };
            //context.Topics.Add(topic);
            //context.SaveChanges();

            //var t = context.Topics.Include(t => t.Courses).FirstOrDefault(x => x.TopicId == topic.TopicId);
            //Console.WriteLine($"Topic: {t?.Name}, Courses Count: {t?.Courses.Count}");

            //if (t != null)
            //{
            //    t.Name = "Programming Languages";
            //    context.SaveChanges();
            //}

            //if (t != null)
            //{
            //    context.Topics.Remove(t);
            //    context.SaveChanges();
            //}

            /* -------- ( Course Table ) --------- */

            //var course = new Course { Name = "Entity Framework", Duration = 40, TopId = 1 };
            //context.Courses.Add(course);
            //context.SaveChanges();

            //var c = context.Courses.Include(c => c.Topic).FirstOrDefault(c => c.CourseId == course.CourseId);
            //Console.WriteLine($"Course: {c?.Name}, Topic: {c?.Topic?.Name}");

            //if (c != null)
            //{
            //    c.Name = "Advanced EF Core";
            //    context.SaveChanges();
            //}

            //if (c != null)
            //{
            //    context.Courses.Remove(c);
            //    context.SaveChanges();
            //}

            /* -------- ( Instructor Table ) --------- */

            //var ins = new Instructor { Name = "Dr. Mona", Salary = 10000, DeptId = 1 };
            //context.Instructors.Add(ins);
            //context.SaveChanges();
            //Console.WriteLine($"Instructor Added with ID = {ins.InstructorId}");

            //var i = context.Instructors.Include(x => x.Department).FirstOrDefault(x => x.InstructorId == ins.InstructorId);
            //Console.WriteLine($"Instructor: {i?.Name}, Dept: {i?.Department?.Name}");

            //if (i != null)
            //{
            //    i.Salary = 12000;
            //    context.SaveChanges();
            //}

            //if (i != null)
            //{
            //    context.Instructors.Remove(i);
            //    context.SaveChanges();
            //}

            /* -------- ( StudCourses Table ) --------- */

            //var studCourse = new StudCourse { StudId = 1, CourseId = 1, Grade = "A" };
            //context.StudCourses.Add(studCourse);
            //context.SaveChanges();

            //var sc = context.StudCourses.Include(sc => sc.Student).Include(sc => sc.Course).FirstOrDefault();
            //Console.WriteLine($"Student: {sc?.Student?.FirstName}, Course: {sc?.Course?.Name}, Grade: {sc?.Grade}");

            //if (sc != null)
            //{
            //    sc.Grade = "B+";
            //    context.SaveChanges();
            //}

            //if (sc != null)
            //{
            //    context.StudCourses.Remove(sc);
            //    context.SaveChanges();
            //}

            /* -------- ( CourseIns Table ) --------- */

            //var courseInst = new CourseInst { InstId = 1, CourseId = 1, Evaluate = "Excellent" };
            //context.CourseInsts.Add(courseInst);
            //context.SaveChanges();

            //var ci = context.CourseInsts.Include(ci => ci.Instructor).Include(ci => ci.Course).FirstOrDefault();
            //Console.WriteLine($"Instructor: {ci?.Instructor?.Name}, Course: {ci?.Course?.Name}, Eval: {ci?.Evaluate}");

            //if (ci != null)
            //{
            //    ci.Evaluate = "Good";
            //    context.SaveChanges();
            //}

            //if (ci != null)
            //{
            //    context.CourseInsts.Remove(ci);
            //    context.SaveChanges();
            //}
        }
    }
}
