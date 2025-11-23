using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore01.Models_iti
{
    internal class Departments
    {
        public int Id { get; set; }
        public string  Name { get; set; }

        public  DateTime  Hiring_Date { get; set; }

        public  int Ins_Id { get; set; }
    }
}
