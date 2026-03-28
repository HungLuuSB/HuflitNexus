using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace HuflitNexus.Desktop.Presentation.Converters
{
    public class PercentToAngleConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // Moodle progress is 0-100. We need 0-360 degrees.
            if (value is double progress)
            {
                return (progress / 100.0) * 360.0;
            }
            return 0.0;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}