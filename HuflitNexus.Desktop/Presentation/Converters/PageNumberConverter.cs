using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace HuflitNexus.Desktop.Presentation.Converters
{
    public class PageNumberConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // Human-friendly: Displays 1 instead of 0
            return value is int val ? val + 1 : 1;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}