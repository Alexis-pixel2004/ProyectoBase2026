using Newtonsoft.Json;
using System.Data.SqlTypes;
using System.Data;
using System.Diagnostics;
using System.Xml;
using Microsoft.Data.SqlClient;
using WebApiModels;
using WebApiModels.Interfaces;

namespace WebAPI.DAL
{
    public class DBSqlServer : IDbRelacional, IDisposable
    {
        private readonly SqlConnection conexion;
        private readonly string jwtUser, jwtPassword;
        /// <summary>
        /// JWT Generado cambio
        /// </summary>
        public string jwtKey;
        /// <summary>
        /// Error obtenido por la SGBD
        /// </summary>
        public string Error { get; private set; }
        /// <summary>
        /// Constructor para la BD
        /// </summary>
        /// <param name="conectionString">Cadena de conexión, obtenida de Secrets.json</param>
        /// <param name="jwtTabla">Nombre de la tabla para la generación de JWT, obtenida de Secrets.json</param>
        /// <param name="jwtCampoUsuario">Nombre del campo que contiene los nombres de usuarios, obtenido de Secrets.json</param>
        /// <param name="jwtCampoPassword">Nombre del campo que contiene las contraseñas, obtenido de Secrets.json</param>
        /// <param name="secretKey">Clase para la generación del JWT, obtenida de Secrets.json</param>
        public DBSqlServer(string conectionString, string jwtUser, string jwtPassword, string secretKey)
        {
            Error = "";
            conexion = new SqlConnection(conectionString);
            this.jwtUser = jwtUser;
            this.jwtPassword= jwtPassword;
            this.jwtKey = secretKey;
            Conectar();
        }
        /// <summary>
        /// Permite el inicio de sesión en la API
        /// </summary>
        /// <param name="login">Credenciales</param>
        /// <returns>Si el usuario es valido</returns>
        public bool Login(Login login)
        {
            return login.NombreDeUsuario == jwtUser && login.Password == jwtPassword;
        }

        private bool Conectar()
        {
            try
            {
                Debug.WriteLine("==>Abriendo conexión");
                conexion.Open();
                Debug.WriteLine("==>Conexión Abierta correctamente");
                Error = "";
                return true;
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                Debug.WriteLine("==>Error: " + ex.Message);
                return false;
            }
        }
        /// <summary>
        /// Comando a ejecutar dentro de la BD
        /// </summary>
        /// <param name="command">SQL del comando</param>
        /// <returns>Número de filas afectadas</returns>
        public int Comando(string command)
        {
            try
            {
                Debug.WriteLine("==>Comando: " + command);
                SqlCommand comando = new SqlCommand(command, conexion);
                int result = comando.ExecuteNonQuery();
                Error = "";
                return result;
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                Debug.WriteLine("==>Error: " + ex.Message);
                return -1;
            }

        }
        /// <summary>
        /// Ejecuta un procedimiento almacenado en el SGBD
        /// </summary>
        /// <param name="peticion">Definición de la petición</param>
        /// <param name="json">Resultado de la petición (si aplica)</param>
        /// <param name="paramterosOut">Parámetros de salida del procedimiento almacenado (si aplica)</param>
        /// <returns></returns>
        public bool EjecutarProcedimiento(Peticion peticion, out string json, out List<Parametro> paramterosOut)
        {
            paramterosOut = new List<Parametro>();
            try
            {
                SqlCommand cmd = new SqlCommand(peticion.NombreProcedimiento, conexion);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                foreach (var item in peticion.Parametros)
                {
                    switch (item.Tipo)
                    {
                        case SqlDbType.BigInt:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.BigInt);
                            break;
                        case SqlDbType.Binary:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Binary);
                            break;
                        case SqlDbType.Bit:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Bit);
                            break;
                        case SqlDbType.Char:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Char);
                            break;
                        case SqlDbType.DateTime:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.DateTime);
                            break;
                        case SqlDbType.Decimal:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Decimal);
                            break;
                        case SqlDbType.Float:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Float);
                            break;
                        case SqlDbType.Image:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Image);
                            break;
                        case SqlDbType.Int:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Int);
                            break;
                        case SqlDbType.Money:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Money);
                            break;
                        case SqlDbType.NChar:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.NChar);
                            break;
                        case SqlDbType.NText:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.NText);
                            break;
                        case SqlDbType.NVarChar:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.NVarChar);
                            break;
                        case SqlDbType.Real:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Real);
                            break;
                        case SqlDbType.UniqueIdentifier:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.UniqueIdentifier);
                            break;
                        case SqlDbType.SmallDateTime:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.SmallDateTime);
                            break;
                        case SqlDbType.SmallInt:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.SmallInt);
                            break;
                        case SqlDbType.SmallMoney:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.SmallMoney);
                            break;
                        case SqlDbType.Text:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Text);
                            break;
                        case SqlDbType.Timestamp:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Timestamp);
                            break;
                        case SqlDbType.TinyInt:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.TinyInt);
                            break;
                        case SqlDbType.VarBinary:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.VarBinary);
                            break;
                        case SqlDbType.VarChar:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.VarChar);
                            break;
                        case SqlDbType.Variant:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Variant);
                            break;
                        case SqlDbType.Xml:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Xml);
                            break;
                        case SqlDbType.Udt:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Udt);
                            break;
                        case SqlDbType.Structured:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Structured);
                            break;
                        case SqlDbType.Date:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Date);
                            break;
                        case SqlDbType.Time:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Time);
                            break;
                        case SqlDbType.DateTime2:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.DateTime2);
                            break;
                        case SqlDbType.DateTimeOffset:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.DateTimeOffset);
                            break;
                        default:
                            Error = $"Error en el tipo de datos del parámetro {item.Nombre}";
                            json = "";
                            return false;
                    }
                    if (item.Tipo == SqlDbType.Xml)
                    {
                        cmd.Parameters[item.Nombre].Value = new SqlXml(new XmlTextReader(item.Valor, XmlNodeType.Document, null));
                    }
                    else
                    {
                        cmd.Parameters[item.Nombre].Value = item.Valor;
                    }
                }
                foreach (var item in peticion.ParametrosOut)
                {
                    switch (item.Tipo)
                    {
                        case SqlDbType.BigInt:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.BigInt);
                            break;
                        case SqlDbType.Binary:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Binary);
                            break;
                        case SqlDbType.Bit:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Bit);
                            break;
                        case SqlDbType.Char:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Char);
                            break;
                        case SqlDbType.DateTime:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.DateTime);
                            break;
                        case SqlDbType.Decimal:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Decimal);
                            break;
                        case SqlDbType.Float:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Float);
                            break;
                        case SqlDbType.Image:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Image);
                            break;
                        case SqlDbType.Int:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Int);
                            break;
                        case SqlDbType.Money:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Money);
                            break;
                        case SqlDbType.NChar:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.NChar);
                            break;
                        case SqlDbType.NText:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.NText);
                            break;
                        case SqlDbType.NVarChar:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.NVarChar);
                            break;
                        case SqlDbType.Real:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Real);
                            break;
                        case SqlDbType.UniqueIdentifier:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.UniqueIdentifier);
                            break;
                        case SqlDbType.SmallDateTime:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.SmallDateTime);
                            break;
                        case SqlDbType.SmallInt:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.SmallInt);
                            break;
                        case SqlDbType.SmallMoney:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.SmallMoney);
                            break;
                        case SqlDbType.Text:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Text);
                            break;
                        case SqlDbType.Timestamp:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Timestamp);
                            break;
                        case SqlDbType.TinyInt:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.TinyInt);
                            break;
                        case SqlDbType.VarBinary:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.VarBinary);
                            break;
                        case SqlDbType.VarChar:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.VarChar);
                            break;
                        case SqlDbType.Variant:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Variant);
                            break;
                        case SqlDbType.Xml:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Xml);
                            break;
                        case SqlDbType.Udt:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Udt);
                            break;
                        case SqlDbType.Structured:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Structured);
                            break;
                        case SqlDbType.Date:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Date);
                            break;
                        case SqlDbType.Time:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.Time);
                            break;
                        case SqlDbType.DateTime2:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.DateTime2);
                            break;
                        case SqlDbType.DateTimeOffset:
                            cmd.Parameters.Add(item.Nombre, SqlDbType.DateTimeOffset);
                            break;
                        default:
                            Error = $"Error en el tipo de datos del parámetro {item.Nombre}";
                            json = "";
                            return false;
                    }
                    if (item.Tipo == SqlDbType.Xml)
                    {
                        cmd.Parameters[item.Nombre].Value = new SqlXml(new XmlTextReader(item.Valor, XmlNodeType.Document, null));
                    }
                    else
                    {
                        cmd.Parameters[item.Nombre].Value = item.Valor;
                    }
                    cmd.Parameters[item.Nombre].Direction = ParameterDirection.Output;
                }
                var result = new DataSet();
                var dataadapter = new SqlDataAdapter(cmd);
                dataadapter.Fill(result);
                json = JsonConvert.SerializeObject(result, Newtonsoft.Json.Formatting.None);
                Error = "";
                foreach (var item in peticion.ParametrosOut)
                {
                    paramterosOut.Add(new Parametro(item.Nombre, Convert.ToString(cmd.Parameters[item.Nombre].Value), item.Tipo));
                }
                return true;
            }
            catch (Exception e)
            {
                Error = e.Message;
                json = "";
                return false;
            }
        }
        /// <summary>
        /// Ejecuta una Consulta SQL
        /// </summary>
        /// <param name="consulta">Consulta SQL</param>
        /// <returns>DataReader con el resultado de la consulta</returns>
        public object Consulta(string consulta)
        {
            try
            {
                Debug.WriteLine("==>Consulta: " + consulta);
                SqlCommand comand = new SqlCommand(consulta, conexion);
                SqlDataReader dr = comand.ExecuteReader();
                Error = "";
                return dr;
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                Debug.WriteLine("==>Error: " + ex.Message);
                return null;
            }

        }

        private bool _isDisposed;
        /// <summary>
        /// Elimina el objeto DB de la memoria
        /// </summary>
        public void Dispose()
        {
            Debug.WriteLine("==>Eliminando Objeto DB");
            if (!_isDisposed)
            {
                this._isDisposed = true;
                GC.SuppressFinalize(this);
            }
        }

        ~DBSqlServer()
        {
            Debug.WriteLine("==>Cerrando conexión");
            if (conexion.State == System.Data.ConnectionState.Open)
            {
                conexion.Close();
            }

        }
    }
}

