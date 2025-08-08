using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace AuroraAI
{
    public class AuthorToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string author)
            {
                if (author == "User")
                {
                    return new SolidColorBrush(Colors.LightSkyBlue);
                }
                else if (author == "AI")
                {
                    return new SolidColorBrush(Colors.WhiteSmoke);
                }
            }
            return new SolidColorBrush(Colors.Transparent);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
