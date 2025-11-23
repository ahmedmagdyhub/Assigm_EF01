using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore01.Models_iti
{
    internal class Stud_Course
    {
        [Key]
        public  int St_ID { get; set; }

        public int Cours_ID { get; set; }

        public int Grade { get; set; }

    }
}
