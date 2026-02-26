using System.Net.Mail;
using System.Windows;

namespace MasterMindDesktopControl
{
    public partial class LoginDialog : Window
    {
        public string Email { get; private set; }
        public string Password { get; private set; }
        public bool IsCanceled { get; private set; } = true; 

        public LoginDialog()
        {
            InitializeComponent();
            Loaded += LoginDialog_Loaded;
        }

        private void LoginDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DarkModeBase.ApplyTheme(this);
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            Email = EmailTextBox.Text;
            Password = PasswordBox.Password;
            IsCanceled = false;
            DialogResult = true;  // Closes the window
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            IsCanceled = true;
            DialogResult = false;
        }

        private void ToggleTheme_Click(object sender, RoutedEventArgs e)
        {
            DarkModeBase.ToggleMode(this);
        }
    }
}
