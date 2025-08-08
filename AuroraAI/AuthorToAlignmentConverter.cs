using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace AuroraAI
{
    public class AuthorToAlignmentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string author)
            {
                if (author == "User")
                {
                    return HorizontalAlignment.Right;
                }
            }
            return HorizontalAlignment.Left;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
