using System;
using System.Collections.ObjectModel;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    /// <summary>
    /// Represents a specific deadline or event retrieved from Moodle.
    /// </summary>
    public class CalendarEvent
    {
        /// <summary>
        /// Gets or sets the name of the event.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description of the event.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the due date of the event.
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Gets or sets the name of the associated course.
        /// </summary>
        public string CourseName { get; set; } = string.Empty;
        
        /// <summary>
        /// Categorizes the event (e.g., "assignment", "quiz", "meeting").
        /// </summary>
        public string EventType { get; set; } = "assignment"; 
    }

    /// <summary>
    /// Data structure for a single cell in the calendar grid.
    /// </summary>
    public class CalendarDay
    {
        /// <summary>
        /// Gets or sets the date of the calendar day.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this day belongs to the currently viewed month.
        /// </summary>
        public bool IsCurrentMonth { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this day is the current system date.
        /// </summary>
        public bool IsToday { get; set; }

        /// <summary>
        /// Gets or sets the collection of events occurring on this day.
        /// </summary>
        public ObservableCollection<CalendarEvent> Events { get; set; } = new ObservableCollection<CalendarEvent>();

        /// <summary>
        /// Gets a value indicating whether this day has any scheduled events.
        /// </summary>
        public bool HasEvents => Events.Count > 0;
    }
}