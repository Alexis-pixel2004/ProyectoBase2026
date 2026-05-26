using FastReport;
using FastReport.Export.PdfSimple;
using Microsoft.JSInterop;

namespace Web.Services
{
    public class ReportsService
    {
        private readonly IJSRuntime _js;
        public string Error { get;private set; }
        public ReportsService(IJSRuntime js)
        {
            _js = js;
        }
        public async Task<bool> GeneraReporte(string nombreReporte, Dictionary<string, List<object>> datos, Dictionary<string, string> parametros = null)
        {
            byte[] pdf = null;
            var report = new Report();
            report.Load(Path.Combine(AppContext.BaseDirectory, "wwwroot", "Reports", nombreReporte));

            foreach (var item in datos)
            {
                report.RegisterData(item.Value, item.Key);
            }
            if (parametros != null)
            {
                foreach (var item in parametros)
                {
                    report.SetParameterValue(item.Key, item.Value);
                }
            }

            report.Prepare();
            using (var pdfReport = new PDFSimpleExport())
            {
                using (var stream = new MemoryStream())
                {
                    pdfReport.Export(report, stream);
                    pdf = stream.ToArray();
                }
            }
            if (pdf != null)
            {
                try
                {
                    var base64Pdf = Convert.ToBase64String(pdf);
                    Error = "";
                    // Llama a JavaScript para abrir el PDF en una nueva pestaña
                    await _js.InvokeVoidAsync("abrirReporteEnNuevaPagina", base64Pdf);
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
                Error = "Error al generar el reporte";
                return false;
            }
        }
    }
}
