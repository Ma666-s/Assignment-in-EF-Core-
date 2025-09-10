using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Models
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string? Address { get; set; }
        public decimal HourRateBonus { get; set; }

        public int DeptId { get; set; }
        public Department Department { get; set; }

        public Department DepartmentHeaded { get; set; }

        public ICollection<CourseInst> CourseInsts { get; set; } = new HashSet<CourseInst>();
    }

}
