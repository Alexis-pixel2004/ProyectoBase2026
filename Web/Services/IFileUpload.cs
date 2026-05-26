using BlazorInputFile;

namespace Web.Services
{
    public interface IFileUpload
    {
        /// <summary>
        /// Almacena un archivo dentro de la carpeta Upload, cambiando el nombre por un GUID
        /// </summary>
        /// <param name="file">Archivo a almacenar</param>
        /// <returns>Nombre del archivo almacenado</returns>
        Task UploadAsync(IFileListEntry file);
        public string Nombre { get; set; }
        public string PathCompleto
        {
            get; set;
        }
    }
}
