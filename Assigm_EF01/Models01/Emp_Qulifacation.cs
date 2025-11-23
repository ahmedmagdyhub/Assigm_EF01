using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_EF01.Models_Airline
{
    internal class Emp_Qulifacation
    {
        [Key ]
        public  int Emp_Id { get; set; }
        [Required]
        public  string qulifacation { get; set; }
    }
}
