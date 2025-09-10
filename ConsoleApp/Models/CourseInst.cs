using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Models
{
    public class CourseInst
    {
        public int InstId { get; set; }        
        public int CourseId { get; set; }      
        public string? Evaluate { get; set; }

        
        public Instructor? Instructor { get; set; }
        public Course? Course { get; set; }
    }

}
