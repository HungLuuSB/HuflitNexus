using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    /// <summary>
    /// Represents the root JSON response from the core_course_get_enrolled_courses_by_timeline_classification API.
    /// </summary>
    public class TimelineClassificationResponse
    {
        [JsonPropertyName("courses")]
        public List<MoodleCourse> Courses { get; set; } = new List<MoodleCourse>();

        [JsonPropertyName("nextoffset")]
        public int NextOffset { get; set; }
    }
}