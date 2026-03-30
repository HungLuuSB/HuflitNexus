using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace HuflitNexus.Desktop.Presentation.Converters
{
    /// <summary>
    /// Provides value conversion logic for the Calendar UI, handling theme-aware 
    /// brushes and layout opacities.
    /// </summary>
    public static class CalendarConverters
    {
        /// <summary>
        /// Identifies the "Today" cell and returns the PrimaryAccent brush.
        /// Performs type-safe resource lookup to avoid runtime crashes.
        /// </summary>
        public static readonly IValueConverter TodayBrush =
            new FuncValueConverter<bool, IBrush>(isToday => 
            {
                if (!isToday) 
                {
                    return Brushes.Transparent;
                }
                
                // Use the explicit Avalonia.Application to resolve the 'Current' symbol error
                var app = Avalonia.Application.Current;
                
                if (app != null && app.TryFindResource("PrimaryAccent", out var res) && res is IBrush brush)
                {
                    return brush;
                }

                // Fallback color if resource is missing
                return Brushes.MediumPurple; 
            });

        /// <summary>
        /// Adjusts the opacity of calendar cells based on whether they belong 
        /// to the currently viewed month.
        /// </summary>
        public static readonly IValueConverter MonthOpacity =
            new FuncValueConverter<bool, double>(isCurrentMonth => 
                isCurrentMonth ? 1.0 : 0.3);

        /// <summary>
        /// Converts a Unix timestamp to a boolean indicating if the event is overdue.
        /// </summary>
        public static readonly IValueConverter IsOverdueConverter =
            new FuncValueConverter<long, bool>(timesort =>
            {
                DateTimeOffset eventDateTime = DateTimeOffset.FromUnixTimeSeconds(timesort);
                return eventDateTime < DateTimeOffset.Now;
            });
    }
}