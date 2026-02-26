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
    public partial class ContainerPage : ContentPage
    {
        public static readonly NavigationService _navService = new NavigationService();

        public ContainerPage()
        {
            InitializeComponent();
            _navService.Initialize(MainContent);
            BindingContext = new MainContainerViewModel(_navService);
            _navService.NavigateTo(new MainPage()); // Initial page
        }

        public ContainerPage(ContentPage page)
        {
            InitializeComponent();
            _navService.Initialize(MainContent);
            BindingContext = new MainContainerViewModel(_navService);
            _navService.NavigateTo(page);
        }
    }
}