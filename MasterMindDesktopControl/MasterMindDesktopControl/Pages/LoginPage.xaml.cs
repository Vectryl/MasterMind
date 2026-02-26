using System.Net.Http;
using System.Text;
using System.Windows;
using Newtonsoft.Json;
using System.Net;
using System.Windows.Controls;
using Model;
using System.Windows.Navigation;
using System.Net.Mail;
using System.Security.RightsManagement;

namespace MasterMindDesktopControl
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
            Loaded += LoginPage_Loaded;
        }

        private async void LoginPage_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= LoginPage_Loaded;
            Window owner = Window.GetWindow(this);

            string sessionToken = string.Empty;

            try
            {
                while (true)
                {
                    var loginDialog = new LoginDialog
                    {
                        Owner = owner
                    };

                    bool? result = loginDialog.ShowDialog();
                    if (result != true || loginDialog.IsCanceled)
                    {
                        MessageBox.Show(owner, "Login canceled.", "Canceled", MessageBoxButton.OK, MessageBoxImage.Information);
                        Application.Current.Shutdown();
                        return;
                    }

                    string email = loginDialog.Email;

                    if (!Validator.IsValidEmail(email))
                    {
                        MessageBox.Show(owner, "Invalid email.", "Invalid", MessageBoxButton.OK, MessageBoxImage.Information);
                        continue;
                    }

                    string password = loginDialog.Password;
                    if (!Validator.IsValidPassword(password))
                    {
                        MessageBox.Show(owner, "Invalid password. Must be 8 characters or longer", "Invalid", MessageBoxButton.OK, MessageBoxImage.Information);
                        continue;
                    }
                    // Perform the login asynchronously.
                    sessionToken = await AccountApiClient.Login(email, password, this);

                    if (sessionToken == string.Empty || sessionToken == null || sessionToken == "")
                    {
                        MessageBox.Show(owner, "Invalid Login Attempt", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        continue;
                    }

                    User user = await AccountApiClient.GetUserAsync(sessionToken);

                    if (user == null)
                        continue;

                    if (!user.IsAdmin)
                        MessageBox.Show(owner, "Account must have admin permissions to proceed.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    else
                    {
                        break;
                    }
                }
                StaticElements.sessionToken = sessionToken;
                MaximizeParentWindow();

                this.NavigationService.RemoveBackEntry();
                this.NavigationService?.Navigate(new UserControlPage(true));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                App.Current.Shutdown();
            }
        }

        private void MaximizeParentWindow()
        {
            Window parentWindow = Window.GetWindow(this);

            if (parentWindow != null)
                parentWindow.WindowState = WindowState.Maximized;
        }
    }
}
