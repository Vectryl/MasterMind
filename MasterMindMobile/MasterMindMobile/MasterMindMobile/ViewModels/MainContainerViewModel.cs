using MasterMindMobile.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

namespace MasterMindMobile.ViewModels
{
    public class MainContainerViewModel : INotifyPropertyChanged
    {
        private readonly NavigationService _navService;
        private string _currentPage;

        public event PropertyChangedEventHandler PropertyChanged;

        public ICommand NavigateCommand { get; }

        public string CurrentPage
        {
            get => _currentPage;
            set
            {
                if (_currentPage != value)
                {
                    _currentPage = value;
                    OnPropertyChanged();
                }
            }
        }

        public MainContainerViewModel(NavigationService navService)
        {
            _navService = navService;
            NavigateCommand = new Command<string>(ExecuteNavigateCommand);
            CurrentPage = "Home"; // Set initial page
        }

        private void ExecuteNavigateCommand(string pageKey)
        {
            CurrentPage = pageKey;
            switch (pageKey)
            {
                case "Home":
                    _navService.NavigateTo(new MainPage());
                    break;
                case "Profile":
                    _navService.NavigateTo(new ProfilePage());
                    break;
                case "Play":
                    _navService.NavigateTo(new GameMenuPage());
                    break;
                case "Game":
                    _navService.NavigateTo(new GamePage());
                    break;
                case "Login":
                    _navService.NavigateTo(new LoginPage());
                    break;
                case "Signup":
                    _navService.NavigateTo(new SignupPage());
                    break;
                case "Guide":
                    _navService.NavigateTo(new GameGuidePage());
                    break;
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
