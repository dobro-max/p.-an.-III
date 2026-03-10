using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace SilvaCinegetica.Helpers
{
    internal class SecurityHelper
    {
        public static string CripteazaParola(string parola)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(parola);
                byte[] hashBytes = sha256.ComputeHash(inputBytes);

                // Convertim hash-ul într-un string hexazecimal
                StringBuilder sb = new StringBuilder();
                foreach (var b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // fiecare byte în hex
                }
                return sb.ToString();
            }
        }

        // Compara o parola introdusa cu una stocata (criptata)
        public static bool VerificaParola(string parolaIntroducere, string parolaCriptata)
        {
            string hashNou = CripteazaParola(parolaIntroducere);
            return hashNou == parolaCriptata;
        }
    }
}
