using Microsoft.AspNetCore.Components;
using Radzen;
using Web.Helpers;
using Web.Shared;

namespace Web.ViewModels
{
    public abstract class ViewModelBase : ComponentBase
    {
        /// <summary>
        /// Proporciona acceso a la navegación entre paginas
        /// </summary>
        [Inject]
        public NavigationManager NavigationManager { get; set; }
        /// <summary>
        /// Proporciona acceso a las variables de sesión
        /// </summary>
        [Inject]
        public SessionState session { get; set; }
        /// <summary>
        /// Proporciona acceso a cuadro de dialogo de Radzen
        /// </summary>
        [Inject]
        public DialogService dialogService { get; set; }
        /// <summary>
        /// Proporciona acceso a ToolTip de los elementos
        /// </summary>
        [Inject]
        public TooltipService toolTipService { get; set; }

        /// <summary>
        /// Indica si hay error en alguna operación
        /// </summary>
        protected bool hayError { get; set; }
        /// <summary>
        /// Indica el mensaje a mostrar después de una operación
        /// </summary>
        public string mensaje { get; set; }
        /// <summary>
        /// Asigna o indica si se esta realizando alguna operación, Útil para los botones RADZEN
        /// </summary>
        protected bool bussy;
        /// <summary>
        /// Asigna o indica si el campo debe estar habilitado o no
        /// </summary>
        protected bool activado;
        /// <summary>
        /// Muestra mensajes personalizados
        /// </summary>
        protected ComponenteMensaje componenteMensaje;
        /// <summary>
        /// Permite ejecutar funciones comunes de importación y exportación de datos en csv.
        /// </summary>
        protected FuncionesComunes funcionesComunes;

        public ViewModelBase()
        {
            componenteMensaje = new ComponenteMensaje();
        }

        protected override void OnInitialized()
        {
            mensaje = "";
            hayError = false;
            bussy = false;
            base.OnInitialized();
        }
    }
}
