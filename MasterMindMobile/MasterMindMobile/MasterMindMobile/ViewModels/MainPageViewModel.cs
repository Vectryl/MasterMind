using MasterMindMobile.Helpers;
using MasterMindMobile.ServiceClients;
using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using System.Threading.Tasks;
using Xamarin.Forms;
using MasterMindMobile.Pages;

namespace MasterMindMobile.ViewModels
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        private User _currentUser;
        private string _sessionToken = GlobalValues.SessionToken;

        public string UserWelcomeText =>
            IsLoggedIn ? $"Welcome Back {_currentUser?.Name} The MasterMind!"
            : "Well... This Is Awkward... You Might Want To Log In.";

        public string BulletElo =>
            IsLoggedIn ? _currentUser.BulletElo.ToString() : "???";

        public string BlitzElo =>
            IsLoggedIn ? _currentUser.BlitzElo.ToString() : "???";

        public string RapidElo =>
            IsLoggedIn ? _currentUser.RapidElo.ToString() : "???";

        public bool ShowLoginButton => !IsLoggedIn;

        public bool IsLoggedIn => _currentUser != null;

        public ICommand PlayOnlineCommand { get; }

        public MainPageViewModel()
        {
            PlayOnlineCommand = new Command(PlayOnline);

            LoadUserData();
        }

        private async void LoadUserData()
        {
            _currentUser = await AccountServiceClient.Instance.GetUserAsync(_sessionToken);
            OnPropertyChanged(nameof(UserWelcomeText));
            OnPropertyChanged(nameof(BulletElo));
            OnPropertyChanged(nameof(BlitzElo));
            OnPropertyChanged(nameof(RapidElo));
            OnPropertyChanged(nameof(ShowLoginButton));
            OnPropertyChanged(nameof(IsLoggedIn));

            if (GlobalValues.IsSignedIn && _currentUser == null)
                GlobalValues.IsSignedIn = false;
        }

        private void PlayOnline() {
            Device.BeginInvokeOnMainThread(() =>
                            ContainerPage._navService.NavigateTo(new GameMenuPage()));
        }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        #endregion
    }
}
