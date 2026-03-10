using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SilvaCinegetica.Model
{
    public class Angajat
    {
        [Key]
        public int AngajatID { get; set; }
        public string Nume { get; set; }
        public string Prenume { get; set; }
        public string Functie { get; set; }
        public int DepartamentID { get; set; }
        public string PregatireProfesionala { get; set; }
        public decimal Salariu { get; set; }
        public string Telefon { get; set; }
        public string EMAIL { get; set; }
        public DateTime DataAngajarii { get; set; }
        public string NumeDepartament { get; set; }
        [NotMapped]
        public string FullName => $"{Nume} {Prenume}";

    }
}
