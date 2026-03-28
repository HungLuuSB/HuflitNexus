using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Avalonia.Data.Converters;

namespace HuflitNexus.Desktop.Presentation.Converters
{
    public class HtmlSanitizerConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not string html || string.IsNullOrWhiteSpace(html))
                return string.Empty;

            // 1. Replace line break tags with actual C# NewLines
            string text = Regex.Replace(html, @"<br\s*/?>", "\n", RegexOptions.IgnoreCase);
            text = Regex.Replace(text, @"</p>", "\n", RegexOptions.IgnoreCase);
            
            // 2. Strip all remaining HTML tags
            text = Regex.Replace(text, @"<[^>]+>", " ");

            // 3. Decode HTML entities (e.g. &nbsp; into spaces)
            text = System.Net.WebUtility.HtmlDecode(text);

            // 4. Clean up multiple spaces, but preserve our intended newlines
            text = Regex.Replace(text, @"[ ]{2,}", " ");
            
            // 5. Trim leading/trailing whitespace and newlines
            return text.Trim();
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}