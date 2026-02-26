using MasterMindMobile.Behaviors;
using MasterMindMobile.Helpers;
using MasterMindMobile.ApiClients;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MasterMindMobile.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            // Input validation
            if (!ValidateInputs())
                return;

            try
            {
                LoginButton.IsEnabled = false;
                ActivityIndicator.IsRunning = true;

                string sessionToken = await Task.Run(async () =>
                {
                    return await AccountApiClient.Instance.Login(Email.Text, Password.Text);
                });

                if (string.IsNullOrWhiteSpace(sessionToken))
                {
                    ShowError("Invalid email or password");
                    return;
                }

                // Successful login logic
                GlobalValues.SessionToken = sessionToken;
                GlobalValues.IsSignedIn = true;
                await Navigation.PushAsync(new ContainerPage());
                App.Current.MainPage = new ContainerPage();
            }
            catch (Exception ex)
            {
                ShowError($"Login failed: {ex.Message}");
            }
            finally
            {
                LoginButton.IsEnabled = true;
                ActivityIndicator.IsRunning = false;
            }
        }

        private void OnSignupTapped(object sender, EventArgs e)
        {
            ContainerPage._navService.NavigateTo(new SignupPage());
        }

        private void ShowError(string message)
        {
            ErrorLabel.Text = message;
            ErrorLabel.IsVisible = true;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(Email.Text) ||
                string.IsNullOrWhiteSpace(Password.Text))
            {
                ShowError("Please fill in all fields");
                return false;
            }

            if (!IsEmailValid())
            {
                ShowError("Invalid email format");
                return false;
            }

            if (Password.Text.Length < 8)
            {
                ShowError("Password's length must be 8 or greater.");
                return false;
            }

            return true;
        }

        private bool IsEmailValid()
        {
            var emailEntry = this.FindByName<Entry>("Email");
            var behavior = emailEntry.Behaviors.OfType<EmailValidationBehavior>().FirstOrDefault();
            return behavior?.IsValid ?? false;
        }
    }
}