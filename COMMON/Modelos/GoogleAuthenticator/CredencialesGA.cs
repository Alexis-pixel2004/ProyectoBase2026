using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace COMMON.Modelos.GoogleAuthenticator
{
    public class CredencialesGA
    {
        public string Usuario { get; set; }
        public string Password { get; set; }
        public CredencialesGA(string usuario, string password)
        {
            Usuario = usuario;
            Password = password;
        }
    }
}