using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SilvaCinegetica.Model
{
    public class IstoricPromovare
    {
        [Key]
        public int PromovareID { get; set; }
        public int AngajatID { get; set; }
        public string FunctieNoua { get; set; }
        public DateTime DataPromovarii { get; set; }
        public string NumeAngajat { get; set; }
    }
}
