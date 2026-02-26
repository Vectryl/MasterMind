using System.Windows;
using System.Windows.Controls;

namespace MasterMindDesktopControl
{
    public partial class ConnectPage : Page
    {
        public ConnectPage()
        {
            InitializeComponent();
            Loaded += ConnectPage_Loaded;
        }

        private void ConnectPage_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= ConnectPage_Loaded;

            MinimizeParentWindow(); 

            Window owner = Window.GetWindow(this);

            var connectionDialog = new ConnectionDialog
            {
                Owner = owner
            };

            bool? result = connectionDialog.ShowDialog();
            if (result != true || connectionDialog.IsCanceled)
            {
                MessageBox.Show(owner, "Connection canceled.", "Canceled", MessageBoxButton.OK, MessageBoxImage.Information);
                Application.Current.Shutdown();
                return;
            }

            string serverAddress = connectionDialog.ServerAddress;

            StaticElements.InitializeHttpClient(serverAddress);

            this.NavigationService?.Navigate(new LoginPage());
        }


        private void MinimizeParentWindow()
        {
            Window parentWindow = Window.GetWindow(this);

            if (parentWindow != null)
                parentWindow.WindowState = WindowState.Minimized;
        }
    }
}
