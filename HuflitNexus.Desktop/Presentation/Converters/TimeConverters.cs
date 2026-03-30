using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace HuflitNexus.Desktop.Presentation.Converters
{
    public class UnixTimestampToDateTimeConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is long unixTimestamp)
            {
                return DateTimeOffset.FromUnixTimeSeconds(unixTimestamp).LocalDateTime;
            }
            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}