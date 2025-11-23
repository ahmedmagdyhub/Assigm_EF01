using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_EF01.Models_Airline
{
    internal class Transaction
    {
        [Key]
        public  int Id { get; set; }
        [Required]
        public  string  Description { get; set; }
        [Required]
        public  int amount { get; set; }
        [Required]
        public  DateTime  Date { get; set; }
        
        public  int Al_Id { get; set; }
    }
}
