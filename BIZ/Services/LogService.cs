using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIZ.Services
{
    /// <summary>
    /// Servicio para registrar mensajes en un archivo de log.
    /// Permite escribir entradas de texto con marca de tiempo en un archivo especificado.
    /// </summary>
    public class LogService
    {
        /// <summary>
        /// Ruta del archivo de log donde se almacenan los mensajes.
        /// </summary>
        public string Archivo { get; private set; }

        StreamWriter log;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="LogService"/> indicando el archivo de log a utilizar.
        /// </summary>
        /// <param name="archivoDeLog">Ruta completa del archivo de log.</param>
        public LogService(string archivoDeLog)
        {
            Archivo = archivoDeLog;
        }

        /// <summary>
        /// Escribe un mensaje en el archivo de log, precedido por la fecha y hora actual.
        /// </summary>
        /// <param name="texto">Mensaje a registrar en el log.</param>
        public void EscibeEnLog(string texto)
        {
            try
            {
                log = new StreamWriter(Archivo, true);
                log.WriteLine($"{DateTime.Now}: {texto}");
                log.Flush();
                log.Close();
            }
            catch (Exception ex)
            {
                // Manejo de errores silencioso. Se recomienda registrar o propagar la excepción.
            }
        }
    }
}
