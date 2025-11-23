using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_EF01.Models_Airline
{
    internal class Aircraf_Routs
    {
        [Key]
        public  int AC_Id { get; set; }
        
        public int Route_Id { get; set; }

        public  string  Deprature { get; set; }

        public  int Num_Of_Pass { get; set; }

        public  int price { get; set; }

        public  DateTime   Arrival { get; set; }
    }
}
