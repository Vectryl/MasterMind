using MasterMindMobile.ApiClients;
using MasterMindMobile.Helpers;
using MasterMindMobile.ServiceClients;
using Model;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using System;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace MasterMindMobile.ViewModels
{
    public class ProfileViewModel : INotifyPropertyChanged
    {
        private string _errorMessage;

        private User _profile;
        public User Profile
        {
            get => _profile;
            set
            {
                if (SetProperty(ref _profile, value))
                {
                    // Notify dependent properties when Profile changes
                    OnPropertyChanged(nameof(JoinDate));
                    OnPropertyChanged(nameof(BulletElo));
                    OnPropertyChanged(nameof(BlitzElo));
                    OnPropertyChanged(nameof(RapidElo));
                }
            }
        }

        public string EditName { get; set; }
        public string EditEmail { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
        public string JoinDate => Profile?.CreatedAt.ToString("MMMM dd, yyyy");
        public int BulletElo => Profile?.BulletElo ?? 0;
        public int BlitzElo => Profile?.BlitzElo ?? 0;
        public int RapidElo => Profile?.RapidElo ?? 0;

        private ObservableCollection<GameResult> _recentGames = new ObservableCollection<GameResult>();
        public ObservableCollection<GameResult> RecentGames
        {
            get => _recentGames;
            set => SetProperty(ref _recentGames, value);
        }

        public ICommand SaveCommand => new Command(async () => await SaveProfile());

        public async Task LoadData()
        {
            var sessionToken = GlobalValues.SessionToken;
            Profile = await AccountServiceClient.Instance.GetUserAsync(sessionToken);

            if (Profile != null)
            {
                EditName = Profile.Name;
                EditEmail = Profile.Email;

                // Convert List to ObservableCollection
                var games = await GetRecentGames();
                RecentGames = new ObservableCollection<GameResult>(games ?? new List<GameResult>());

                // Notify property changes
                OnPropertyChanged(nameof(EditName));
                OnPropertyChanged(nameof(EditEmail));
                OnPropertyChanged(nameof(JoinDate));
                OnPropertyChanged(nameof(Profile));
            }
        }

        private async Task<List<GameResult>> GetRecentGames()
        {
            GameLogList games = await ViewModelApiClient.Instance.GetPreviousGamesAsync(Profile.ID);
            return games?.ConvertToSimpleResults(Profile.ID) ?? new List<GameResult>();
        }

        private async Task SaveProfile()
        {
            ErrorMessage = string.Empty;

            try
            {
                if (ValidateInputs() != string.Empty)
                    throw new Exception();
                var success = await MobileAppApiClient.Instance.UpdateProfile(new UpdateProfileRequest
                {
                    SessionToken = GlobalValues.SessionToken,
                    Name = EditName,
                    Email = EditEmail,
                    CurrentPassword = CurrentPassword,
                    NewPassword = string.IsNullOrEmpty(NewPassword) ? null : Hash.HashPassword(NewPassword)
                });

                if (success)
                {
                    await Application.Current.MainPage.DisplayAlert("Success", "Profile updated", "OK");
                    await LoadData(); // Refresh data
                }
            }
            catch
            {
                ErrorMessage = "Error updating profile";
                string validationError = ValidateInputs();
                ErrorMessage = validationError == string.Empty ? ErrorMessage : validationError;
            }
        }
        private string ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(EditEmail) ||
                string.IsNullOrWhiteSpace(NewPassword))
            {
                return "Please fill in all fields";
            }

            if (!IsValidEmail(EditEmail))
            {
                return "Invalid email format";
            }

            if (NewPassword.Length < 8)
            {
                return "Password's length must be 8 or greater.";
            }

            return string.Empty;
        }
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Use .NET's built-in email parser
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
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