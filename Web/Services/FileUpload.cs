using BlazorInputFile;

namespace Web.Services
{
    public class FileUpload : IFileUpload
    {
        private readonly IWebHostEnvironment enviroment;
        public FileUpload(IWebHostEnvironment enviroment)
        {
            this.enviroment = enviroment;
        }
        public string Nombre { get; set; }
        public string PathCompleto { get; set; }
        public async Task UploadAsync(IFileListEntry file)
        {
            var nombre = NuevoNombre(file);
            var path = Path.Combine(enviroment.ContentRootPath, "wwwroot", "Upload", nombre);
            var ms = new MemoryStream();
            await file.Data.CopyToAsync(ms);
            using (FileStream f = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                ms.WriteTo(f);
            }
            Nombre = nombre;
            PathCompleto = path;
        }

        private string NuevoNombre(IFileListEntry file)
        {
            return Guid.NewGuid().ToString() + file.Name.Substring(file.Name.LastIndexOf('.'));
        }
    }
}
