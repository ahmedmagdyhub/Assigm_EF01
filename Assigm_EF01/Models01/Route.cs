using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_EF01.Models_Airline
{
    internal class Route
    {
        [Key]
        public  int Id { get; set; }

        public  string  Distance { get; set; }

        public string Distination { get; set; }

        public string Origin { get; set; }

        public string Classification { get; set; }

    }
}
