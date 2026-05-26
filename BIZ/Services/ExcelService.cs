using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIZ.Services
{
    /// <summary>
    /// Servicio para la manipulación y conversión de archivos Excel en aplicaciones Blazor.
    /// Permite leer archivos Excel, convertirlos a JSON o listas de objetos, y validar datos.
    /// </summary>
    public class ExcelService
    {
       

        /// <summary>
        /// Convierte un <see cref="DataTable"/> en una lista de objetos del tipo especificado.
        /// </summary>
        /// <typeparam name="M">Tipo de objeto destino.</typeparam>
        /// <param name="dt">DataTable a convertir.</param>
        /// <returns>Lista de objetos del tipo <typeparamref name="M"/>.</returns>
        List<M> ConvertirDataTableALista<M>(DataTable dt) where M : class
        {
            // Serializa el DataTable a JSON y luego deserializa a una lista del tipo M
            var json = JsonConvert.SerializeObject(dt);
            var lista = JsonConvert.DeserializeObject<List<M>>(json);
            return lista ?? new List<M>();
        }

        /// <summary>
        /// Valida y convierte un valor de texto a decimal.
        /// </summary>
        /// <param name="valor">Valor en formato string.</param>
        /// <returns>Valor decimal equivalente.</returns>
        /// <exception cref="FormatException">Si el valor no es un número válido.</exception>
        private decimal ValidarDecimal(string valor)
        {
            return decimal.Parse(valor);
        }

        /// <summary>
        /// Convierte un valor de texto en formato OADate a <see cref="DateTime"/>.
        /// </summary>
        /// <param name="valor">Valor en formato string representando un OADate.</param>
        /// <returns>Fecha equivalente.</returns>
        /// <exception cref="FormatException">Si el valor no es un número válido.</exception>
        private DateTime ValidaFecha(string valor)
        {
            return DateTime.FromOADate(double.Parse(valor));
        }

        /// <summary>
        /// Carga un archivo Excel y lo convierte en una lista de objetos del tipo especificado.
        /// </summary>
        /// <typeparam name="T">Tipo de objeto destino.</typeparam>
        /// <param name="archivo">Ruta del archivo Excel.</param>
        /// <returns>Lista de objetos del tipo <typeparamref name="T"/> o <c>null</c> si ocurre un error.</returns>
        public List<T> CargarArchivo<T>(string archivo) where T : class
        {
            try
            {
                Debug.WriteLine("Se inicia la carga del archivo " + archivo);
                List<T> datos = new List<T>();
                string texto = ObtenerJsonDeExcel(archivo);
                datos = JsonConvert.DeserializeObject<List<T>>(texto);
                Debug.WriteLine("Se termino la carga del archivo");
                return datos;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Lee un archivo Excel y lo convierte a una cadena JSON que representa su contenido.
        /// </summary>
        /// <param name="archivo">Ruta del archivo Excel.</param>
        /// <returns>Cadena JSON con los datos del archivo o una cadena vacía si ocurre un error.</returns>
        public string ObtenerJsonDeExcel(string archivo)
        {
            try
            {
                DataTable dtTable = new DataTable();
                // Abre el archivo Excel usando OpenXML SDK
                using (SpreadsheetDocument doc = SpreadsheetDocument.Open(archivo, false))
                {
                    WorkbookPart workbookPart = doc.WorkbookPart;
                    Sheets thesheetcollection = workbookPart.Workbook.GetFirstChild<Sheets>();

                    // Recorre todas las hojas del libro
                    foreach (Sheet thesheet in thesheetcollection.OfType<Sheet>())
                    {
                        Worksheet theWorksheet = ((WorksheetPart)workbookPart.GetPartById(thesheet.Id)).Worksheet;
                        SheetData thesheetdata = theWorksheet.GetFirstChild<SheetData>();

                        for (int rCnt = 0; rCnt < thesheetdata.ChildElements.Count(); rCnt++)
                        {
                            List<string> rowList = new List<string>();
                            for (int rCnt1 = 0; rCnt1 < thesheetdata.ElementAt(rCnt).ChildElements.Count(); rCnt1++)
                            {
                                Cell thecurrentcell = (Cell)thesheetdata.ElementAt(rCnt).ChildElements.ElementAt(rCnt1);
                                string currentcellvalue = string.Empty;
                                if (thecurrentcell.DataType != null)
                                {
                                    if (thecurrentcell.DataType == CellValues.SharedString)
                                    {
                                        int id;
                                        if (Int32.TryParse(thecurrentcell.InnerText, out id))
                                        {
                                            SharedStringItem item = workbookPart.SharedStringTablePart.SharedStringTable.Elements<SharedStringItem>().ElementAt(id);
                                            if (item.Text != null)
                                            {
                                                // La primera fila contiene los nombres de las columnas
                                                if (rCnt == 0)
                                                {
                                                    dtTable.Columns.Add(item.Text.Text);
                                                }
                                                else
                                                {
                                                    rowList.Add(item.Text.Text);
                                                }
                                            }
                                            else if (item.InnerText != null)
                                            {
                                                currentcellvalue = item.InnerText;
                                            }
                                            else if (item.InnerXml != null)
                                            {
                                                currentcellvalue = item.InnerXml;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (rCnt != 0) // Solo para valores de columna
                                    {
                                        rowList.Add(thecurrentcell.InnerText);
                                    }
                                }
                            }
                            if (rCnt != 0) // Solo para valores de columna
                                dtTable.Rows.Add(rowList.ToArray());
                        }
                    }
                    return JsonConvert.SerializeObject(dtTable);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return "";
            }
        }

        /// <summary>
        /// Lee un archivo Excel y devuelve su contenido como texto plano, separando celdas por '|'.
        /// </summary>
        /// <param name="archivo">Ruta del archivo Excel.</param>
        /// <returns>Cadena con el contenido del archivo.</returns>
        public string LeerArchivo(string archivo)
        {
            using (SpreadsheetDocument doc = SpreadsheetDocument.Open(archivo, false))
            {
                WorkbookPart workbookPart = doc.WorkbookPart;
                Sheets thesheetcollection = workbookPart.Workbook.GetFirstChild<Sheets>();
                StringBuilder excelResult = new StringBuilder();

                foreach (Sheet thesheet in thesheetcollection)
                {
                    Worksheet theWorksheet = ((WorksheetPart)workbookPart.GetPartById(thesheet.Id)).Worksheet;
                    SheetData thesheetdata = (SheetData)theWorksheet.GetFirstChild<SheetData>();
                    foreach (Row thecurrentrow in thesheetdata)
                    {
                        foreach (Cell thecurrentcell in thecurrentrow)
                        {
                            string currentcellvalue = string.Empty;
                            if (thecurrentcell.DataType != null)
                            {
                                if (thecurrentcell.DataType == CellValues.SharedString)
                                {
                                    int id;
                                    if (Int32.TryParse(thecurrentcell.InnerText, out id))
                                    {
                                        SharedStringItem item = workbookPart.SharedStringTablePart.SharedStringTable.Elements<SharedStringItem>().ElementAt(id);
                                        if (item.Text != null)
                                        {
                                            excelResult.Append(item.Text.Text + "|");
                                        }
                                        else if (item.InnerText != null)
                                        {
                                            currentcellvalue = item.InnerText;
                                        }
                                        else if (item.InnerXml != null)
                                        {
                                            currentcellvalue = item.InnerXml;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                excelResult.Append(Convert.ToInt16(thecurrentcell.InnerText) + "|");
                            }
                        }
                        excelResult.AppendLine();
                    }
                    excelResult.Append("");
                }
                return excelResult.ToString();
            }
        }
    }
}
