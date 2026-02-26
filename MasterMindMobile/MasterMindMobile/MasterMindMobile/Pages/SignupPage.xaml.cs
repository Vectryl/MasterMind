using MasterMindMobile.ApiClients;
using MasterMindMobile.Behaviors;
using MasterMindMobile.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MasterMindMobile.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SignupPage : ContentPage
    {
        public SignupPage()
        {
            InitializeComponent();
        }

        private async void OnSignupClicked(object sender, EventArgs e)
        {
            try
            {
                ErrorLabel.IsVisible = false;
                SignupButton.IsEnabled = false;
                ActivityIndicator.IsRunning = true;

                // Validate inputs
                if (!ValidateInputs())
                    return;

                // Call API
                object sessionToken = await AccountApiClient.Instance.SignUp(NameEntry.Text.Trim(), EmailEntry.Text.Trim(), Hash.HashPassword(PasswordEntry.Text));

                if (sessionToken == null)
                {
                    ShowError("Registration failed. Please try again.");
                    return;
                }

                GlobalValues.SessionToken = sessionToken.ToString();
                GlobalValues.IsSignedIn = true;
                App.Current.MainPage = new ContainerPage();
            }
            catch (HttpRequestException)
            {
                ShowError("Network error. Please check your connection.");
            }
            catch (Exception ex)
            {
                ShowError($"Registration failed: {ex.Message}");
            }
            finally
            {
                SignupButton.IsEnabled = true;
                ActivityIndicator.IsRunning = false;
            }
        }

        private void OnLoginTapped(object sender, EventArgs e)
        {
            ContainerPage._navService.NavigateTo(new LoginPage());
        }

        private void ShowError(string message)
        {
            ErrorLabel.Text = message;
            ErrorLabel.IsVisible = true;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text) ||
                string.IsNullOrWhiteSpace(EmailEntry.Text) ||
                string.IsNullOrWhiteSpace(PasswordEntry.Text) ||
                string.IsNullOrWhiteSpace(ConfirmPasswordEntry.Text))
            {
                ShowError("Please fill in all fields");
                return false;
            }

            if (!IsEmailValid())
            {
                ShowError("Invalid email format");
                return false;
            }

            if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
            {
                ShowError("Passwords do not match");
                return false;
            }

            if (PasswordEntry.Text.Length < 8)
            {
                ShowError("Password's length must be 8 or greater.");
                return false;
            }

            return true;
        }

        private bool IsEmailValid()
        {
            var emailEntry = this.FindByName<Entry>("EmailEntry");
            var behavior = emailEntry.Behaviors.OfType<EmailValidationBehavior>().FirstOrDefault();
            return behavior?.IsValid ?? false;
        }
    }
}