using WebAPI.DAL;
using WebApiModels;
using WebApiModels.Interfaces;

namespace WebAPI
{
    public class EjecutaProcedimiento : IEjecutaProcedimiento
    {
        private DBSqlServer db;
        public string Error { get; private set; }
        public EjecutaProcedimiento(DBSqlServer db)
        {
            this.db = db;
            Error = "";
        }

        public Respuesta EjecutarProcedimiento(Peticion peticion)
        {
            Respuesta respuesta = new Respuesta();
            try
            {
                string json = "";
                List<Parametro> list = new List<Parametro>();
                if (db.EjecutarProcedimiento(peticion,out json, out list ))
                {
                    respuesta.Exito= true;
                    respuesta.Error = "";
                    respuesta.ParametrosOut = list;
                    respuesta.Resultado = json;
                }
                else
                {
                    respuesta.Error = db.Error;
                    respuesta.Exito = false;
                }
            }
            catch (Exception ex)
            {
                respuesta.Error = ex.Message;
                respuesta.Exito = false;
            }
            return respuesta;
        }
    }
}
