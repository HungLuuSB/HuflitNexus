using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    /// <summary>
    /// Represents the root response from the 'core_calendar_get_calendar_events' Moodle API.
    /// </summary>
    public class MoodleCalendarEventsResponse
    {
        /// <summary>
        /// Gets or sets the list of calendar events.
        /// </summary>
        [JsonPropertyName("events")]
        public List<MoodleEvent> Events { get; set; } = new List<MoodleEvent>();
    }

    /// <summary>
    /// Represents a single event object returned by the Moodle calendar API.
    /// </summary>
    public class MoodleEvent
    {
        /// <summary>
        /// Gets or sets the event ID.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the event.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description of the event.
        /// </summary>
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the course ID associated with the event.
        /// </summary>
        [JsonPropertyName("courseid")]
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the Unix timestamp for the start of the event.
        /// </summary>
        [JsonPropertyName("timestart")]
        public long TimeStart { get; set; }

        /// <summary>
        /// Gets or sets the type of the event (e.g., "user", "course").
        /// </summary>
        [JsonPropertyName("eventtype")]
        public string EventType { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the Moodle module name (e.g., "assign", "quiz").
        /// </summary>
        [JsonPropertyName("modulename")]
        public string ModuleName { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the direct URL to the event.
        /// </summary>
        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;
    }
}