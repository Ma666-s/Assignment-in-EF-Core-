using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.Models
{
    public class Department
    {
 
        public int DepartmentId { get; set; }


        public string Name { get; set; }


        public int InsId { get; set; }

        public DateTime HiringDate { get; set; }
        public Instructor Head { get; set; }
    }
}
