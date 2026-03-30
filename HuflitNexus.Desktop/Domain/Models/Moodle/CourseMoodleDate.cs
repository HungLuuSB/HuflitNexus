using System.Text.Json.Serialization;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    /// <summary>
    /// Represents a key-value date property associated with a Moodle course module.
    /// Moodle uses this flexible structure to represent various timeline events 
    /// (e.g., open dates, due dates, cutoff dates) without hardcoding properties.
    /// </summary>
    public class CourseModuleDate
    {
        /// <summary>
        /// Gets or sets the human-readable label for the date (e.g., "Due:").
        /// </summary>
        [JsonPropertyName("label")]
        public string Label { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Unix timestamp representing the exact time of the event.
        /// </summary>
        [JsonPropertyName("timestamp")]
        public long Timestamp { get; set; }

        /// <summary>
        /// Gets or sets the internal system identifier for the date type 
        /// (e.g., "duedate", "allowsubmissionsfromdate", "timeopen").
        /// </summary>
        [JsonPropertyName("dataid")]
        public string DataId { get; set; } = string.Empty;
    }
}