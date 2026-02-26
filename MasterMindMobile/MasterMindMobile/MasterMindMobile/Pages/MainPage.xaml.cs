using MasterMindMobile.Helpers;
using MasterMindMobile.ServiceClients;
using MasterMindMobile.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MasterMindMobile.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MainPage : ContentPage
    {
        private readonly MainPageViewModel _vm;
        public MainPage()
        {
            InitializeComponent();
            BindingContext = _vm = new MainPageViewModel();

        }

        private async void NavigateToGuide(object sender, EventArgs e)
        {
            if (_vm.IsLoggedIn)
                ContainerPage._navService.NavigateTo(new GameGuidePage());
            else
                ContainerPage._navService.NavigateTo(new LoginPage());
        }
    }
}