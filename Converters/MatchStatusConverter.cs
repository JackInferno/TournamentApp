using System;
using System.Globalization;
using System.Windows.Data;

namespace TournamentApp.Converters
{
    public class MatchStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || (value is int id && id == 0))
                return "У процесі";

            return "Завершено";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
