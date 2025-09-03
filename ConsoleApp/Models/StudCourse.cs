using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Models
{
    public class StudCourse
    {
        public int StudCourseId { get; set; } 

        public int StudId { get; set; }

        public int CourseId { get; set; }

        public string Grade { get; set; }
        public Student Student { get; set; }

    }
}
