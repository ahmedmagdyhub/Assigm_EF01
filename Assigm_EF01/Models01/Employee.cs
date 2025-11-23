using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_EF01.Models_Airline
{
    internal class Employee
    {
        [Key]
        public int EmpId { get; set; }
        [Required]
        public  string  Name { get; set; }
        [Required]
        public  string  Adress { get; set; }
        [Required]
        public  char  Gender { get; set; }
        [Required]
        public  string  Position { get; set; }
        [Range(1990, 2005)]
        public  int BD_Year { get; set; }
        [Range(1, 12)]
        public int BD_Month { get; set; }
        [Range(1, 30)]
        public int BD_Day { get; set; }
        public  int Al_Id { get; set; }
    }
}
