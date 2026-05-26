using BIZ.Managers;
using BIZ;
using Radzen;
using Web.Shared;

namespace Web.ViewModels
{
    /// <summary>
    /// ViewModelBase para catálogos.
    /// </summary>
    /// <typeparam name="T">Tipo del catalogo</typeparam>
    public class ViewModelCatalogoBase<T> : ViewModelBase where T : class
    {
        protected T item;
        protected GenericManager<T> manager;
        protected IEnumerable<T> items;
        protected bool esNuevo;
        protected ComponenteMensaje componenteMensaje;
        protected string error;
        private int id;

        public ViewModelCatalogoBase()
        {
            item = null;
            bussy = false;
            esNuevo = false;
            manager = (GenericManager<T>)FabricManager.ObtenerManager<T>();
            componenteMensaje = new ComponenteMensaje();
        }
        protected override void OnInitialized()
        {
            ActualizarLista();
            
            base.OnInitialized();
        }

        public virtual void ActualizarLista()
        {
            items = null;
            items = manager.ObtenerTodos;
            StateHasChanged();
        }



        public virtual void Editar(int id)
        {
            item = manager.BuscarPorId(id);
            this.id = id;
            esNuevo = false;
        }

        public virtual void Agregar()
        {
            hayError = false;
            mensaje = "";
            esNuevo = true;
            item = (T)Activator.CreateInstance(typeof(T));
        }

        public virtual void Cancelar()
        {
            hayError = false;
            mensaje = "";
        }

        public void CerrarDialogo()
        {
            dialogService.Close(false);
        }

        public virtual async Task Eliminar(int id)
        {
            var r = await dialogService.Confirm($"¿Estas seguro de eliminar este elemento?", "Entradas y salidas", new ConfirmOptions() { OkButtonText = "Sí", CancelButtonText = "No" });
            bool eliminado = false;
            if (r.Value)
            {
                bussy = true;
                await Task.Run(() =>
                {
                    if (manager.Eliminar(id))
                    {
                        eliminado = true;
                        //componenteMensaje.MostrarMensaje("Elemento correctamente eliminado.");
                    }
                    else
                    {
                        eliminado = false;
                        error = manager.Error;
                    }
                });
                bussy = false;
                if (eliminado)
                {
                    ActualizarLista();
                }
            }
        }

        public virtual async Task Guardar()
        {

            bussy = true;
            await Task.Run(() =>
            {
                var r = esNuevo ? manager.Insertar(item) : manager.Modificar(item, id);
                if (r != null)
                {
                    dialogService.Close(true);
                }
                else
                {
                    error = manager.Error;
                }
            });
            bussy = false;

        }

    }
}
