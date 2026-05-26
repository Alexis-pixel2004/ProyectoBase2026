using PasswordGenerator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


namespace BIZ
{
    public static class Tools
    {
        //TODO: GENERAR UNA NUEVA CLAVE
        private static readonly string clave = "<GENERAR UNA NUEVA CLAVE>";
        public static DateTime CorregirFechaHora(DateTime fechaHora)
        {
            DateTime temp = new DateTime(fechaHora.Year, fechaHora.Month, fechaHora.Day, fechaHora.Hour, fechaHora.Minute, fechaHora.Second);
            return temp;
        }

        /// <summary>
        /// Encripta una cadena, útil para contraseñas, mediante un algoritmo asimétrico SHA256
        /// </summary>
        /// <param name="str">Cadena a encriptar</param>
        /// <returns>Cadena encriptada</returns>
        public static string EncriptarCadenaSHA256(string str)
        {
            SHA256 sha256 = SHA256Managed.Create();
            ASCIIEncoding encoding = new ASCIIEncoding();
            byte[] stream = null;
            StringBuilder sb = new StringBuilder();
            stream = sha256.ComputeHash(encoding.GetBytes(str));
            for (int i = 0; i < stream.Length; i++) sb.AppendFormat("{0:x2}", stream[i]);
            return sb.ToString();
        }
        public static string GeneraPasswordAleatorio()
        {
            Password pass = new Password(true, true, true, true, 15);
            return pass.Next();
        }

        public static string Encriptar(string textoPlano)
        {
            using (var rijndael = new RijndaelManaged())
            {
                rijndael.Key = Encoding.UTF8.GetBytes(clave);
                rijndael.IV = Encoding.UTF8.GetBytes(clave.Substring(0, 16));

                var encryptor = rijndael.CreateEncryptor(rijndael.Key, rijndael.IV);

                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (var sw = new StreamWriter(cs))
                        {
                            sw.Write(textoPlano);
                        }
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        public static string DesEncriptar(string textoEncriptado)
        {
            using (var rijndael = new RijndaelManaged())
            {
                rijndael.Key = Encoding.UTF8.GetBytes(clave);
                rijndael.IV = Encoding.UTF8.GetBytes(clave.Substring(0, 16));

                var decryptor = rijndael.CreateDecryptor(rijndael.Key, rijndael.IV);

                using (var ms = new MemoryStream(Convert.FromBase64String(textoEncriptado)))
                {
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (var sr = new StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }

    }
}
