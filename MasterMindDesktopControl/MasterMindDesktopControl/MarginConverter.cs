using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MasterMindDesktopControl
{
    public class MarginConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double height)
            {
                return new Thickness(0, height * 0.20, 0, 10);  
            }

            return new Thickness(0, 10, 0, 10); 
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null; 
        }
    }
}
