using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore01.Models_iti
{
    internal class Course_Instructor
    {
        [Key]
        public int Course_Id { get; set; }
        public int Inst_Id { get; set; }

        public  string  Evalution { get; set; }

    }
}
