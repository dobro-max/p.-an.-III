using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SilvaCinegetica.Model
{
    public class Utilizator
    {
        [Key]
        public int UtilizatorID { get; set; }
        public string Username { get; set; }
        public string Parola { get; set; }
        public string Rol { get; set; }
        public DateTime DataInregistrare { get; set; }
        
    }
}
