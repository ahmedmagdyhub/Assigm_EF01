using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore01.Models_iti
{
    internal class Instructor
    {
        public  int Id { get; set; }
        public  string  Name { get; set; }

        public string Address { get; set; }

        public  int bouns { get; set; }
        public decimal  salary { get; set; }
        public  int Hour_Rate { get; set; }

        public int Dep_Id { get; set; }

    }
}
