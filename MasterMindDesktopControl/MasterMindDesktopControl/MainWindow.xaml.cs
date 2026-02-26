using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;

namespace MasterMindDesktopControl
{
    public partial class StartWindow : NavigationWindow
    {
        public StartWindow()
        {
            InitializeComponent();
            DarkModeBase.ApplyTheme(this);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.CanGoBack)
                this.GoBack();
        }

        private void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.CanGoForward)
                this.GoForward();
        }

        private void UserControlButton_Click(object sender, RoutedEventArgs e)
        {
            this.Navigate(new Uri("Pages/UserControlPage.xaml", UriKind.Relative));
        }

        private void MatchmakingControlButton_Click(object sender, RoutedEventArgs e)
        {
            this.Navigate(new Uri("Pages/MatchmakingControlPage.xaml", UriKind.Relative));
        }

        private void ToggleTheme_Click(object sender, RoutedEventArgs e)
        {
            DarkModeBase.ToggleMode(this);
        }
    }
}
