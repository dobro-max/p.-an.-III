using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SilvaCinegetica.Model
{
    public class RaportAngajat
    {
        [Key]
        public int RaportID { get; set; }
        public int AngajatID { get; set; }
        public string Titlu { get; set; }
        public string Descriere { get; set; }
        public DateTime DataRaport { get; set; }
        public string NumeAngajat { get; set; }
    }
}