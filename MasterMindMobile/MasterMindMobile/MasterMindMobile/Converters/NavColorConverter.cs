using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Xamarin.Forms;

namespace MasterMindMobile.Converters
{
    public class NavColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var currentPage = value as string;
            var targetPage = parameter as string;

            return currentPage == targetPage ?
                Application.Current.Resources["PrimaryGreen"] :
                Application.Current.Resources["TextWhite"];
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
