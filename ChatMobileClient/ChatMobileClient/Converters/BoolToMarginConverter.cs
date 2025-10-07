using Microsoft.Maui.Graphics;
using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace ChatClient.Converters
{
    public class BoolToMarginConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is bool isMine && isMine)
                ? new Thickness(50, 2, 0, 2) // marge gauche si moi
                : new Thickness(0, 2, 50, 2); // marge droite si autre
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
