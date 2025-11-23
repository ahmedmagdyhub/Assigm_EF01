using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_EF01.Models_Airline
{
    internal class Airline_phones
    {
        [Required]
        [Key]
        public  int  Al_Id { get; set; }
        [Required]
        [Phone]
        public string Phones { get; set; }
    }
}
