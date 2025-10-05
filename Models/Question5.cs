using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCPractice.Models
{
    public class Question5
    {
        public string Name { get; set; }
        public int Experience { get; set; }
        public string Designation { get; set; }
        public string Gender { get; set; }
        public int Salary { get; set; } = 0;
        public float Bonus { get; set; } = 0;
        public float NetSalary { get; set; }
    }
}