using System;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using MasterMindWebBrowserService;
using Model;

namespace MasterMindDesktopControl
{
    public partial class UserControlPage : Page
    {
        private bool _isAfterLogin = false;
        public UserControlPage()
        {
            InitializeComponent();
            Loaded += UserControlPage_Loaded;
        }
        public UserControlPage(bool isAfterlogin)
        {
            InitializeComponent();
            Loaded += UserControlPage_Loaded;

            _isAfterLogin = isAfterlogin;
        }

        private void UserControlPage_Loaded(object sender, RoutedEventArgs e)
        {
            DarkModeBase.ApplyTheme(this);
            if (_isAfterLogin)
                this.NavigationService.RemoveBackEntry();
            DisplayUsersByRange(1, 25);
        }

        // Get user by ID
        private async void GetUserById_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(UserIdTextBox.Text, out int userId))
            {
                User user = await DesktopControlAppApiClient.GetUserAsync(userId);
                DisplayUser(user);
            }
            else
            {
                MessageBox.Show("Invalid ID format.");
            }
        }

        // Get user by name
        private async void GetUserByName_Click(object sender, RoutedEventArgs e)
        {
            string name = UserNameTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(name))
            {
                User user = await DesktopControlAppApiClient.GetUserByNameAsync(name);
                DisplayUser(user);
            }
            else
            {
                MessageBox.Show("Enter a valid username.");
            }
        }

        // Insert new user
        private async void InsertUser_Click(object sender, RoutedEventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(NewUserNameTextBox.Text))
            {
                MessageBox.Show("User name is required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(NewUserEmailTextBox.Text))
            {
                MessageBox.Show("User email is required.");
                return;
            }
            if (!Validator.IsValidEmail(NewUserEmailTextBox.Text))
            {
                MessageBox.Show("Invalid email.", "Invalid", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(NewUserPasswordBox.Password))
            {
                MessageBox.Show("User password is required.");
                return;
            }
            if (!Validator.IsValidPassword(NewUserPasswordBox.Password))
            {
                MessageBox.Show("Invalid password. Must be 8 characters or longer", "Invalid", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!int.TryParse(NewUserEloTextBox.Text, out int elo))
            {
                MessageBox.Show("Invalid Elo format.");
                return;
            }

            // Create a new User. Adjust properties as needed.
            User newUser = new User(NewUserNameTextBox.Text, NewUserEmailTextBox.Text, Hash.HashPassword(NewUserPasswordBox.Password), elo, 0);

            int result = await DesktopControlAppApiClient.InsertUserAsync(newUser);
            if (result > 0)
            {
                MessageBox.Show("User inserted successfully!");
                newUser.SetID(result);
                DisplayUser(newUser);
            }
            else
            {
                MessageBox.Show("Failed to insert user.");
            }
        }

        // Update existing user
        private async void UpdateUser_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(NewUserIdTextBox.Text, out int id) || id < 7)
            {
                MessageBox.Show("Invalid ID");
                return;
            }

            User userData = await DesktopControlAppApiClient.GetUserAsync(id);

            // Update only the fields that are checked
            if (IncludeUserNameCheckBox.IsChecked == true)
            {
                userData.Name = NewUserNameTextBox.Text;
            }

            if (IncludeUserEmailCheckBox.IsChecked == true)
            {
                userData.Email = NewUserEmailTextBox.Text;

                if (!Validator.IsValidEmail(userData.Email))
                {
                    MessageBox.Show("Invalid email.", "Invalid", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
            }

            if (IncludeUserEloCheckBox.IsChecked == true)
            {
                if (int.TryParse(NewUserEloTextBox.Text, out int newElo))
                {
                    userData.BulletElo = newElo;
                    userData.BlitzElo = newElo;
                    userData.RapidElo = newElo;
                }
                else
                {
                    MessageBox.Show("Invalid Elo value");
                    return;
                }
            }

            if (IncludeUserPasswordCheckBox.IsChecked == true)
            {
                if (!Validator.IsValidPassword(userData.Password))
                {
                    MessageBox.Show("Invalid password. Must be 8 characters or longer", "Invalid", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                userData.Password = Hash.HashPassword(NewUserPasswordBox.Password);
            }

            string response = await DesktopControlAppApiClient.UpdateUserAsync(userData);
            MessageBox.Show(response);
        }


        // Update user's Elo rating for a specific time control
        private async void UpdateUserElo_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(UpdateUserIdTextBox.Text, out int userId))
            {
                MessageBox.Show("Invalid User ID.");
                return;
            }
            if (!int.TryParse(UpdateUserEloTextBox.Text, out int newElo))
            {
                MessageBox.Show("Invalid Elo format.");
                return;
            }
            if (!(TimeControlComboBox.SelectedItem is ComboBoxItem selectedItem) || selectedItem.Tag == null)
            {
                MessageBox.Show("Select a time control.");
                return;
            }
            int timeControl = int.Parse(selectedItem.Tag.ToString());

            // Get the user first (optional, if you need to update an existing object)
            User user = await DesktopControlAppApiClient.GetUserAsync(userId);
            if (user == null)
            {
                MessageBox.Show("User not found.");
                return;
            }

            // For simplicity, update all Elo fields to the new value if desired
            // Or you might update only one based on time control
            // Here we assume the API updates a specific rating
            string response = await DesktopControlAppApiClient.UpdateUserEloAsync(user, timeControl);
            MessageBox.Show(response);
        }

        private async void GetUsersByRange_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(StartIdTextBox.Text, out int startId))
            {
                MessageBox.Show("Invalid Start ID.");
                return;
            }
            if (!int.TryParse(EndIdTextBox.Text, out int endId))
            {
                MessageBox.Show("Invalid End ID.");
                return;
            }
            if (startId > endId)
            {
                MessageBox.Show("Start ID must be less than or equal to End ID.");
                return;
            }

            await DisplayUsersByRange(startId, endId);
        }
        private async Task DisplayUsersByRange(int startId, int endId)
        {
            // Retrieve users in the given ID range.
            var userList = await DesktopControlAppApiClient.GetUsersByRangeAsync(startId, endId);
            if (userList == null || userList.Users == null || userList.Users.Count == 0)
            {
                MessageBox.Show("No users found in the given range.");
                UsersDataGrid.ItemsSource = null;
                return;
            }

            // Bind the retrieved users to the DataGrid.
            UsersDataGrid.ItemsSource = userList.Users;
        }

        // Display user details in the UI
        private void DisplayUser(User user)
        {
            if (user == null)
            {
                UserDetailsText.Text = "User not found.";
                return;
            }

            // Format the user details for better readability
            StringBuilder userDetails = new StringBuilder();
            userDetails.AppendLine($"🆔 ID: {user.ID}");
            userDetails.AppendLine($"👤 Name: {user.Name}");
            userDetails.AppendLine($"📧 Email: {user.Email ?? "N/A"}");
            userDetails.AppendLine($"📅 Account Created: {user.CreatedAt:yyyy-MM-dd HH:mm:ss}");

            // Display Elo ratings, handling potential null values
            userDetails.AppendLine($"⚡ Bullet Elo: {user.BulletElo}");
            userDetails.AppendLine($"⏳ Blitz Elo: {user.BlitzElo}");
            userDetails.AppendLine($"🐢 Rapid Elo: {user.RapidElo}");

            // Display additional information
            userDetails.AppendLine($"🎮 Is In Queue: {(user.IsInQueue ? "Yes" : "No")}");
            userDetails.AppendLine($"🕹️ Is Playing: {(user.IsPlaying ? "Yes" : "No")}");

            // Set formatted text in UI
            UserDetailsText.Text = userDetails.ToString();
        }
    }

    public static class Validator
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrEmpty(password) && password.Length >= 8;
        }
    }
}
