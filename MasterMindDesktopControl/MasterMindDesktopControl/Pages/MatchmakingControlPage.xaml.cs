using MasterMindDesktopControl.ApiClients;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MasterMindDesktopControl
{
    /// <summary>
    /// Interaction logic for MatchmakingControlPage.xaml
    /// </summary>
    public partial class MatchmakingControlPage : Page
    {
        private MatchmakingData _matchmakingData;

        public MatchmakingControlPage()
        {
            InitializeComponent();
            Loaded += async (sender, e) => await LoadMatchmakingData();
        }

        private async Task LoadMatchmakingData()
        {
            // Simulate API call
            _matchmakingData = await MatchmakingApiClient.GetMatchmakingData();
            DataContext = _matchmakingData;
        }

        private async void StartMatchmaking_Click(object sender, RoutedEventArgs e)
        {
            await DesktopControlAppApiClient.MatchmakingStartAsync();
            await LoadMatchmakingData();
        }

        private async void StopMatchmaking_Click(object sender, RoutedEventArgs e)
        {
            await DesktopControlAppApiClient.MatchmakingStopAsync();
            MatchmakingData data = await MatchmakingApiClient.GetMatchmakingData();
            if (data.ActiveTimeControls.Count != 0)
                await DesktopControlAppApiClient.MatchmakingStopAsync();
            await LoadMatchmakingData();
        }

        private void CategoriesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }

    public class BooleanToStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? "Active" : "Inactive";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class MatchmakingData
    {
        public MatchmakingData()
        {
            ActiveTimeControls = new List<int>();  // Ensure it's initialized
            ActiveTimeControlsCategories = new List<string>();
        }
        public bool IsActive { get; set; }
        public List<int> ActiveTimeControls { get; set; }
        public List<string> ActiveTimeControlsCategories { get; set; }
    }
    public class SecondsFormatConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is int seconds ? $"{seconds} seconds" : string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}