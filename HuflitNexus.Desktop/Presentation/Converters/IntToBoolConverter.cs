using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace HuflitNexus.Desktop.Presentation.Converters
{
    public class IntToBoolConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // Returns true if page > 0, allowing the 'Previous' button to be clicked
            return value is int val && val > 0;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}