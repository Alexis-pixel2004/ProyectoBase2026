using Microsoft.AspNetCore.Components;
using BIZ.Managers;
using Web.Shared;
using Web.Helpers;

namespace Web.ViewModels
{

    public class IndexViewModel : ViewModelBase
    {
        protected string email;
        protected string password;



        protected override void OnInitialized()
        {
            base.OnInitialized();
        }

        protected async void Login()
        {

            bussy = true;
            await Task.Run(() =>
            {

            });


            bussy = false;
            StateHasChanged();
        }
    }
}
