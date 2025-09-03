using ConsoleApp.Contexts;
using ConsoleApp.Models;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ITISchemaContext itiContext = new ITISchemaContext();
            // ===== CREATE =====
            var student = new Student
            {
                FirstName = "Ahmed",
                LastName = "Hassan",
                Address = "Cairo"
            };
            //itiContext.Students.Add(student);
            //itiContext.SaveChanges();

            // ===== READ =====
            var s = itiContext.Students.FirstOrDefault(x => x.StudentId == 2);
            //Console.WriteLine($"Student: {s.FirstName} {s.LastName}");


            // ===== UPDATE =====
            //s.FirstName = "Mohamed";
            //itiContext.SaveChanges();

            // ===== DELETE =====
            //itiContext.Students.Remove(s);
            //itiContext.SaveChanges();

        }
    }
}
