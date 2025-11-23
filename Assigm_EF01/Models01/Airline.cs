using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_EF01.Models_Airline
{
    internal class Airline
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public  string  Name { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public string Cont_Person { get; set; }




    }
}
