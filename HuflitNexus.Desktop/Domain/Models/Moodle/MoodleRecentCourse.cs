using System.Text.Json.Serialization;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    public class MoodleRecentCourse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("fullname")]
        public string FullName { get; set; } = string.Empty;

        [JsonPropertyName("shortname")]
        public string ShortName { get; set; } = string.Empty;

        [JsonPropertyName("idnumber")]
        public string IdNumber { get; set; } = string.Empty;

        [JsonPropertyName("summary")]
        public string Summary { get; set; } = string.Empty;

        [JsonPropertyName("lastaccess")]
        public long LastAccessUnix { get; set; }
        
        [JsonPropertyName("courseimage")]
        public string CourseImage { get; set; } = string.Empty;
    }
}