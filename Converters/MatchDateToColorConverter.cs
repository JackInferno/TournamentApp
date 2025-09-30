using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace TournamentApp.Converters
{
    public class MatchDateToColorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is DateTime matchDate)
            {
                if (matchDate.Date <= DateTime.Today)
                    return Brushes.LightGreen;
                else
                    return Brushes.LightYellow;
            }

            return Brushes.White;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
