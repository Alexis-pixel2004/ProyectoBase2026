using WebApiModels;
namespace BIZ
{
    /// <summary>
    /// Configura los parámetros para el uso de la biblioteca
    /// </summary>
    internal static class Params
    {
        /// <summary>
        /// Almacena el JWT para el uso de la API, EXCLUSIVO DE USO DE LA LIBRERIA 
        /// </summary>
        internal static Token token;
        /// <summary>
        /// Almacena el usuario para el uso de la API
        /// </summary>
        internal static string JWTUser="";
        /// <summary>
        /// Almacena el password para el uso de la API
        /// </summary>
        internal static string JWTPassword= "";
        /// <summary>
        /// Almacena la URI de la API
        /// </summary>
        internal static string ApiBaseAddress= @"http://";
    }
}
