using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore01.Models_iti
{
    internal class Student
    {
        [Key]
        public  int Id { get; set; }
        public  string  fname { get; set; }

        public string lname { get; set; }

        public int age { get; set; }

        public string Address { get; set; }

        public int Dep_Id { get; set; }




    }
}
