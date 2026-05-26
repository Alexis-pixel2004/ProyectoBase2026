
//using COMMON.Entidades;
using Microsoft.AspNetCore.Components;
//using COMMON.Modelos;


namespace Web.Helpers
{
    public class SessionState
    {
        //public Tutor TutorConectado { get; set; }
        //public Personal PersonalConectado { get; set; }
        //public List<PermisoDeSistemaListadoModel> permiso { get; set; }

        //public bool EsTutorConectado => TutorConectado != null;
        //public bool EsPersonalConectado => PersonalConectado != null;
        public void CerrarSesion(NavigationManager navigationManager)
        {
            //permiso = new List<PermisoDeSistemaListadoModel>();
            //TutorConectado = null;
            //PersonalConectado = null;
            navigationManager.NavigateTo("/",forceLoad:true);
        }
    }
}
