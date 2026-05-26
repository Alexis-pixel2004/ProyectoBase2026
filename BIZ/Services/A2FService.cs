
using COMMON.Modelos;
using COMMON.Modelos.GoogleAuthenticator;
using COMMON.Validadores.GoogleAuthenticator;
using Google.Authenticator;
using System.Security.Cryptography;
using System.Text;

namespace BIZ.Services
{
    /// <summary>
    /// Proporciona servicios para la autenticación de dos factores (2FA) utilizando Google Authenticator.
    /// Incluye métodos para generar claves, cifrar/descifrar datos y validar códigos 2FA.
    /// </summary>
    public class A2FService
    {
        /// <summary>
        /// Obtiene el mensaje de error más reciente generado por la clase.
        /// </summary>
        public string Error { get; private set; }

        private string NombreAplicacion;
        private byte[] Key;
        private byte[] IV;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="A2FService"/>.
        /// </summary>
        /// <param name="nombreAplicacion">El nombre de la aplicación que se mostrará en Google Authenticator.</param>
        /// <param name="key">La clave de cifrado utilizada para proteger los datos.</param>
        /// <param name="IV">El vector de inicialización (IV) utilizado para el cifrado.</param>
        public A2FService(string nombreAplicacion, byte[] key, byte[] IV)
        {
            Error = "";
            NombreAplicacion = nombreAplicacion;
            this.Key = key;
            this.IV = IV;
        }

        /// <summary>
        /// Genera una clave criptográfica y un vector de inicialización (IV) para el cifrado.
        /// </summary>
        /// <param name="key">La clave generada.</param>
        /// <param name="iv">El vector de inicialización generado.</param>
        /// <param name="keySize">El tamaño de la clave en bits (128, 192 o 256). Por defecto es 256.</param>
        /// <exception cref="ArgumentException">Se lanza si el tamaño de la clave no es válido.</exception>
        public static void GenerarClaveYIV(out byte[] key, out byte[] iv, int keySize = 256)
        {
            // Validar que el tamaño de la clave sea válido (128, 192, 256 bits)
            if (keySize != 128 && keySize != 192 && keySize != 256)
            {
                throw new ArgumentException("El tamaño de la clave debe ser 128, 192 o 256 bits.");
            }

            // Crear el generador de números aleatorios seguro
            using (var rng = RandomNumberGenerator.Create())
            {
                // Generar la clave
                key = new byte[keySize / 8]; // Dividir entre 8 para obtener el tamaño en bytes
                rng.GetBytes(key);

                // Generar el vector de inicialización (IV)
                iv = new byte[16]; // El tamaño del IV para AES siempre es de 16 bytes (128 bits)
                rng.GetBytes(iv);
            }
        }

        /// <summary>
        /// Genera una clave única basada en las credenciales proporcionadas.
        /// </summary>
        /// <param name="credenciales">Las credenciales del usuario (usuario y contraseña).</param>
        /// <returns>Una clave única en formato Base64.</returns>
        private string GenerarClave(CredencialesGA credenciales)
        {
            string datos = $"{credenciales.Usuario}:{credenciales.Password}";
            string claveSecreta = Guid.NewGuid().ToString();
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(claveSecreta)))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(datos));
                return Convert.ToBase64String(hash);
            }
        }

        /// <summary>
        /// Valida un código de autenticación de dos factores (2FA) utilizando la clave proporcionada.
        /// </summary>
        /// <param name="codigo">El código 2FA ingresado por el usuario.</param>
        /// <param name="clavea2f">La clave cifrada en formato Base64.</param>
        /// <returns>True si el código es válido; de lo contrario, False.</returns>
        public bool AutenticarA2F(string codigo, string clavea2f)
        {
            TwoFactorAuthenticator tfA = new TwoFactorAuthenticator();
            var clave = Descifrar(Convert.FromBase64String(clavea2f));
            var resultadoValidacion2FA = tfA.ValidateTwoFactorPIN(clave, codigo, false);
            return resultadoValidacion2FA;
        }

        /// <summary>
        /// Descifra un arreglo de bytes utilizando AES.
        /// </summary>
        /// <param name="bytes">El arreglo de bytes cifrado.</param>
        /// <returns>El texto descifrado.</returns>
        private string Descifrar(byte[] bytes)
        {
            string plaintext = null;

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(bytes))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }

            return plaintext;
        }

        /// <summary>
        /// Cifra una cadena de texto utilizando AES.
        /// </summary>
        /// <param name="cadena">La cadena de texto a cifrar.</param>
        /// <returns>El arreglo de bytes cifrado.</returns>
        private byte[] Cifrar(string cadena)
        {
            byte[] encrypted;

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(cadena);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }

            return encrypted;
        }

        /// <summary>
        /// Genera una clave de autenticación de dos factores (2FA) y un código QR para configurarla en Google Authenticator.
        /// </summary>
        /// <param name="usuario">El nombre de usuario.</param>
        /// <param name="password">La contraseña del usuario.</param>
        /// <param name="claveA2F">La clave 2FA generada (cifrada en Base64).</param>
        /// <param name="codigoQR">El código QR generado como un <see cref="MemoryStream"/>.</param>
        /// <returns>True si la generación fue exitosa; de lo contrario, False.</returns>
        public bool GenerarA2F(string usuario, string password, out string claveA2F, out MemoryStream codigoQR)
        {
            claveA2F = "";
            codigoQR = new MemoryStream();
            CredencialesGA credenciales = new CredencialesGA(usuario, password);
            CredencialesGAValidator validator = new CredencialesGAValidator();
            var validationResult = validator.Validate(credenciales);
            if (validationResult.IsValid)
            {
                claveA2F = GenerarClave(credenciales);
                try
                {
                    TwoFactorAuthenticator dobleFactor = new TwoFactorAuthenticator();
                    var infoDobleFactor = dobleFactor.GenerateSetupCode("Novosys", NombreAplicacion, claveA2F, false, 5);

                    using (MemoryStream memStreamQR = new MemoryStream(Convert.FromBase64String(
                    infoDobleFactor.QrCodeSetupImageUrl.Replace("data:image/png;base64,", ""))))
                        codigoQR = memStreamQR;
                    claveA2F = Convert.ToBase64String(Cifrar(claveA2F));
                    return true;
                }
                catch (Exception ex)
                {
                    Error = ex.Message;
                    return false;
                }
            }
            else
            {
                Error = string.Join(',', validationResult.Errors.Select(e => e.ErrorMessage));
                return false;
            }
        }
    }
}