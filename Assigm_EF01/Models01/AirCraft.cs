using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore01.Models_airlines
{
    internal class AirCraft
    {

        [Key]
        public int Id { get; set; }
        public int Capacity { get; set; }

        public DateTime Model { get; set; }
        public string Maj_pillot { get; set; }

        public string Assistant { get; set; }
        public string Host_1 { get; set; }
        public string Host_2 { get; set; }
        public int Al_Id { get; set; }


    }
}
