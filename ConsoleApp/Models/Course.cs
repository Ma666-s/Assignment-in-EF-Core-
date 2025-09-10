using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string Name { get; set; }
        public int Duration { get; set; }
        public string? Description { get; set; }

        public int TopId { get; set; }
        public Topic Topic { get; set; }

        public ICollection<StudCourse> StudCourses { get; set; } = new HashSet<StudCourse>();
        public ICollection<CourseInst> CourseInsts { get; set; } = new HashSet<CourseInst>();
    }

}
