using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    /// <summary>
    /// Root response object for the 'core_calendar_get_action_events_by_timesort' Moodle API.
    /// </summary>
    public class MoodleCalendarResponse
    {
        /// <summary>
        /// Gets or sets the list of raw moodle events.
        /// </summary>
        [JsonPropertyName("events")]
        public List<RawMoodleEvent> Events { get; set; } = new List<RawMoodleEvent>();

        /// <summary>
        /// Gets or sets the ID of the first event.
        /// </summary>
        [JsonPropertyName("firstid")]
        public int FirstId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the last event.
        /// </summary>
        [JsonPropertyName("lastid")]
        public int LastId { get; set; }
    }
    
    /// <summary>
    /// Root response object for the 'core_calendar_get_action_events_by_timesort' Moodle API.
    /// </summary>
    public class RawMoodleEventAction
    {
        /// <summary>
        /// Gets or sets the name of the event's action.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets URL of the event's action.
        /// </summary>
        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Item Count of the event's action.
        /// </summary>
        [JsonPropertyName("itemcount")]
        public int ItemCount { get; set; }
        
        /// <summary>
        /// Gets or sets the Actionable of the event's action.
        /// </summary>
        [JsonPropertyName("actionable")]
        public bool Actionable { get; set; }
        
        /// <summary>
        /// Gets or sets the showitemcount of the event's action.
        /// </summary>
        [JsonPropertyName("showitemcount")]
        public bool ShowItemCount { get; set; }
    }

    /// <summary>
    /// Represents the raw event structure returned by the Moodle Web Service.
    /// </summary>
    public class RawMoodleEvent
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
        /// Gets or sets the module name associated with the event (e.g., "assign", "quiz").
        /// </summary>
        [JsonPropertyName("modulename")]
        public string Modulename { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the module name associated with the event (e.g., "assign", "quiz").
        /// </summary>
        [JsonPropertyName("eventtype")]
        public string EventType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the instance ID.
        /// </summary>
        [JsonPropertyName("instance")]
        public int Instance { get; set; }

        /// <summary>
        /// Gets or sets the Unix timestamp representing the time of the event.
        /// </summary>
        [JsonPropertyName("timesort")]
        public long Timesort { get; set; }
        
        /// <summary>
        /// Gets or sets the Unix timestamp representing the start time of the event.
        /// </summary>
        [JsonPropertyName("timestart")]
        public long TimeStart { get; set; }

        /// <summary>
        /// Gets or sets the raw course information associated with the event.
        /// </summary>
        [JsonPropertyName("course")]
        public RawMoodleCalendarCourse? Course { get; set; }
        
        /// <summary>
        /// Gets or sets the URL associated with the event.
        /// </summary>
        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the Action associated with the event.
        /// </summary>
        [JsonPropertyName("action")]
        public RawMoodleEventAction Action { get; set; } = new();
        
        /// <summary>
        /// <summary>
        /// Gets or sets the overdue status of the current event.
        /// </summary>
        [JsonPropertyName("overdue")]
        public bool Overdue { get; set; }
    }

    /// <summary>
    /// Minimal course info attached to a calendar event.
    /// </summary>
    public class RawMoodleCalendarCourse
    {
        /// <summary>
        /// Gets or sets the ID of the course.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the full name of the course.
        /// </summary>
        [JsonPropertyName("fullname")]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the short name of the course.
        /// </summary>
        [JsonPropertyName("shortname")]
        public string ShortName { get; set; } = string.Empty;
    }
}