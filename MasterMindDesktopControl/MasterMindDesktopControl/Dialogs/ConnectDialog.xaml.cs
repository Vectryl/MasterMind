using System;
using System.Windows;

namespace MasterMindDesktopControl
{
    public partial class ConnectionDialog : Window
    {
        public string ServerAddress { get; private set; }
        public bool IsCanceled { get; private set; } = true;

        public ConnectionDialog()
        {
            InitializeComponent();
            Loaded += ConnectionDialog_Loaded;
        }

        private void ConnectionDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DarkModeBase.ApplyTheme(this);
        }

        private void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            ServerAddress = AddressTextBox.Text;
            if (string.IsNullOrWhiteSpace(ServerAddress))
            {
                MessageBox.Show("Please enter a valid address.");
                return;
            }
            if (!Uri.IsWellFormedUriString(ServerAddress, UriKind.Absolute))
            {
                MessageBox.Show("Invalid URI. Please enter a valid address.\nExample: http://1.1.1.1");
                return;
            }
            IsCanceled = false;
            DialogResult = true;  // Closes the dialog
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
