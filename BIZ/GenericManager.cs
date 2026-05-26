using System;
using FluentValidation;
using Newtonsoft.Json;
using System.Collections.Generic;
using WebApiModels;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIZ
{
    public abstract class GenericManager<T> where T : class
    {
        /// <summary>
        /// Obtiene el nombre del procedimiento almacenado a ejecutar
        /// </summary>
        protected string NombreDelProcedimiento { get; private set; }
        /// <summary>
        /// Obtiene el nombre del campo Id de la Tabla/Entidad
        /// </summary>
        protected string NombreDelCampoId { get; private set; }
        /// <summary>
        /// Obtiene el validador para la entidad
        /// </summary>
        protected AbstractValidator<T> Validator { get; private set; }
        /// <summary>
        /// Obtiene el error ocurrido despues de una operación
        /// </summary>
        public string Error { get; protected set; }

   
        /// <summary>
        /// Inicializa un Manager genérico
        /// </summary>
        /// <param name="nombreDelProcedimiento">Nombre del procedimiento almacenado que ejecutara </param>
        /// <param name="validator">Validador para insertar o modificar la entidad</param>
        /// <param name="nombreDeCampoId">Nombre del campo Id de la entidad</param>
        public GenericManager(string nombreDelProcedimiento, AbstractValidator<T> validator, string nombreDeCampoId)
        {
            Error = "";
            NombreDelProcedimiento = nombreDelProcedimiento;
            Validator = validator;
            NombreDelCampoId = nombreDeCampoId;
        }

        /// <summary>
        /// Ejecuta un procedimiento almacenado en la BD el cual regresa una colección de registros, útil para llamar vistas o consultas
        /// </summary>
        /// <typeparam name="M">Tipo de dato de la respuesta</typeparam>
        /// <param name="peticion">Petición que ejecutara</param>
        /// <returns>Lista de objetos resultantes de la petición</returns>
        protected IEnumerable<M> EjecutarProcedimientoObteniendoLista<M>(Peticion peticion) where M : class
        {
            try
            {
                Procedimiento procedimiento = new Procedimiento();
                if(string.IsNullOrEmpty(peticion.NombreProcedimiento) )
                {
                    peticion.NombreProcedimiento = NombreDelProcedimiento;
                }
                var respuesta = procedimiento.EjecutarProcedimiento(peticion);
                if (respuesta == null)
                {
                    Error = procedimiento.Error;
                    return null;
                }
                if (respuesta.Exito)
                {
                    Error = "";
                    return respuesta.ObtenerRespuestaComoLista<M>();
                }
                else
                {
                    Error = respuesta.Error;
                    return null;
                }
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return null;
            }
        }
        /// <summary>
        /// Ejecuta un procedimiento almacenado en la BD la cual regresa un solo registro, útil para obtener un solo registro de la BD
        /// </summary>
        /// <typeparam name="M">Tipo de dato de la respuesta</typeparam>
        /// <param name="peticion">Petición que ejecutara</param>
        /// <returns>Objeto resultante de la petición</returns>
        protected M EjecutarProcedimientoObteniendoObjeto<M>(Peticion peticion) where M : class
        {
            try
            {
                Procedimiento procedimiento = new Procedimiento();
                var respuesta = procedimiento.EjecutarProcedimiento(peticion);
                if (respuesta.Exito)
                {
                    Error = "";
                    return respuesta.ObtenerRespuestaComoObjeto<M>();
                }
                else
                {
                    Error = respuesta.Error;
                    return null;
                }
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return null;
            }
        }
        /// <summary>
        /// Ejecuta un procedimiento almacenado obteniendo la confirmación si lo este tuvo éxito, útil para ejecutar acción dentro de la BD que no son comandos o consultas. 
        /// </summary>
        /// <param name="peticion">Petición que ejecutara</param>
        /// <returns>Si el procedimiento tuvo éxito</returns>
        protected bool EjecutarProcedimientoObteniendoExito(Peticion peticion)
        {
            try
            {
                Procedimiento procedimiento = new Procedimiento();
                var respuesta = procedimiento.EjecutarProcedimiento(peticion);
                if (respuesta.Exito)
                {
                    Error = "";
                    return true;
                }
                else
                {
                    Error = respuesta.Error;
                    return false;
                }
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return false;
            }
        }
        /// <summary>
        /// Obtiene todos los registros de la tabla
        /// </summary>
        public IEnumerable<T> ObtenerTodos
        {
            get
            {
                Peticion peticion = new Peticion(NombreDelProcedimiento);
                peticion.AgregarParametro("Accion", "1", System.Data.SqlDbType.Int);
                return EjecutarProcedimientoObteniendoLista<T>(peticion);
            }
        }
        /// <summary>
        /// Busca un registro por su Id
        /// </summary>
        /// <param name="id">Id del registro a obtener</param>
        /// <returns>Objeto relacionado al Id proporcionado</returns>
        public T BuscarPorId(int id)
        {
            Peticion peticion = new Peticion(NombreDelProcedimiento);
            peticion.AgregarParametro("Accion", "2", System.Data.SqlDbType.Int);
            peticion.AgregarParametro(NombreDelCampoId, id.ToString(), System.Data.SqlDbType.Int);
            return EjecutarProcedimientoObteniendoObjeto<T>(peticion);

        }
        /// <summary>
        /// Obtiene el ultimo elemento insertado en la tabla
        /// </summary>
        public T ObtenerUltimoInsertado
        {
            get
            {
                Peticion peticion = new Peticion(NombreDelProcedimiento);
                peticion.AgregarParametro("Accion", "3", System.Data.SqlDbType.Int);
                return EjecutarProcedimientoObteniendoObjeto<T>(peticion);
            }
        }
        /// <summary>
        /// Inserta un registro en la tabla
        /// </summary>
        /// <param name="entidad">Entidad a insertar</param>
        /// <returns>Objeto insertado completo</returns>
        public virtual T Insertar(T entidad)
        {
            var resltadoValidacion = Validator.Validate(entidad);
            if (resltadoValidacion.IsValid)
            {
                Peticion peticion = new Peticion(NombreDelProcedimiento);
                peticion.AgregarParametro("Accion", "4", System.Data.SqlDbType.Int);
                peticion.AgregarParametro("Json", JsonConvert.SerializeObject(entidad), System.Data.SqlDbType.NVarChar);
                return EjecutarProcedimientoObteniendoObjeto<T>(peticion);
            }
            else
            {
                Error = "Errores de validación: ";
                foreach (var item in resltadoValidacion.Errors)
                {
                    Error += item.ErrorMessage + " ";
                }
                return null;
            }

        }
        /// <summary>
        /// Modifica un registro dentro de la tabla
        /// </summary>
        /// <param name="entidad">Entidad con los datos modificados</param>
        /// <param name="id">Id del elemento a modificar</param>
        /// <returns>Objeto modificado</returns>
        public virtual T Modificar(T entidad, int id)
        {
            var resltadoValidacion = Validator.Validate(entidad);
            if (resltadoValidacion.IsValid)
            {
                Peticion peticion = new Peticion(NombreDelProcedimiento);
                peticion.AgregarParametro("Accion", "5", System.Data.SqlDbType.Int);
                peticion.AgregarParametro(NombreDelCampoId, id.ToString() , System.Data.SqlDbType.Int);
                peticion.AgregarParametro("Json", JsonConvert.SerializeObject(entidad), System.Data.SqlDbType.NVarChar);
                return EjecutarProcedimientoObteniendoObjeto<T>(peticion);
            }
            else
            {
                Error = "Errores de validación: ";
                foreach (var item in resltadoValidacion.Errors)
                {
                    Error += item.ErrorMessage + " ";
                }
                return null;
            }
        }
        /// <summary>
        /// Elimina un registro en la tabla
        /// </summary>
        /// <param name="id">Id del registro a eliminar</param>
        /// <returns>Obtiene si tuvo éxito la eliminación</returns>
        public virtual bool Eliminar(int id)
        {
            Peticion peticion = new Peticion(NombreDelProcedimiento);
            peticion.AgregarParametro("Accion", "6", System.Data.SqlDbType.Int);
            peticion.AgregarParametro(NombreDelCampoId, id.ToString(), System.Data.SqlDbType.Int);
            return EjecutarProcedimientoObteniendoExito(peticion);
        }
    }
}
