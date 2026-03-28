using System;
using Avalonia.Data.Converters;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia;
using Avalonia.Controls;

namespace HuflitNexus.Desktop.Presentation.Converters
{
    public static class MessageConverters
    {
        public static readonly IValueConverter AlignmentConverter =
            new FuncValueConverter<bool, HorizontalAlignment>(isSender => 
                isSender ? HorizontalAlignment.Right : HorizontalAlignment.Left);

        public static readonly IValueConverter BackgroundConverter =
            new FuncValueConverter<bool, IBrush>(isSender => 
            {
                var app = Avalonia.Application.Current;
                if (app == null) return Brushes.Transparent;
                
                var key = isSender ? "PrimaryAccent" : "NavHoverBackground";
                if (app.TryFindResource(key, out var res) && res is IBrush brush)
                    return brush;
                    
                return isSender ? Brushes.Gray : Brushes.LightGray;
            });

        public static readonly IValueConverter TextForegroundConverter =
            new FuncValueConverter<bool, IBrush>(isSender => 
            {
                var app = Avalonia.Application.Current;
                if (app == null) return Brushes.Black;
                
                if (isSender)
                {
                    // Auto-detect contrast for PrimaryAccent background
                    if (app.TryFindResource("PrimaryAccent", out var accentRes) && 
                        accentRes is ISolidColorBrush accentBrush)
                    {
                        var color = accentBrush.Color;
                        // Calculate perceived luminance (0-255)
                        double luminance = 0.299 * color.R + 0.587 * color.G + 0.114 * color.B;
                        
                        // Use black text on light accents, white on dark accents
                        return luminance > 128 ? Brushes.Black : Brushes.White;
                    }
                    return Brushes.White;
                }
                
                // Receiver uses standard text color
                if (app.TryFindResource("TextPrimary", out var textRes) && textRes is IBrush textBrush)
                    return textBrush;
                    
                return Brushes.Black;
            });
    }
}