using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SilvaCinegetica.Model
{
    public class Departament
    {
        [Key]
        public int DepartamentID { get; set; }
        public string Denumire { get; set; }
        public string Descriere { get; set; }
        public DateTime DataInfiintare { get; set; }
        public string SefDepartament { get; set; }

    }
}
