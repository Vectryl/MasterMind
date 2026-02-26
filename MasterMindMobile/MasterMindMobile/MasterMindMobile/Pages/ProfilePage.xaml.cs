using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MasterMindMobile.ApiClients;
using MasterMindMobile.ViewModels;
using MasterMindMobile.Helpers;
using MasterMindMobile.ServiceClients;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MasterMindMobile.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProfilePage : ContentPage
    {
        private readonly ProfileViewModel _vm;

        public ProfilePage()
        {
            InitializeComponent();

            BindingContext = _vm = new ProfileViewModel();
            _vm.LoadData();
        }

        private void OnLogOutClicked(object sender, EventArgs e)
        {
            AccountServiceClient.Instance.LogoutAsync(GlobalValues.SessionToken);

            GlobalValues.SessionToken = string.Empty;
            GlobalValues.IsSignedIn = false;

            App.Current.MainPage = new ContainerPage();
        }
    }
}