using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    public class ModuleDate
    {
        [JsonPropertyName("label")] 
        public string Label { get; set; } = string.Empty;

        [JsonPropertyName("timestamp")] 
        public long Timestamp { get; set; }
        
        [JsonPropertyName("dataid")] 
        public string DataId { get; set; } = string.Empty;
    }
    
    /// <summary>
    /// Represents a discrete section or topic within a Moodle course.
    /// </summary>
    public class CourseSection
    {
        /// <summary>
        /// Gets or sets the unique identifier for the course section.
        /// </summary>
        [JsonPropertyName("id")] 
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the section.
        /// </summary>
        [JsonPropertyName("name")] 
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the summary description of the section.
        /// </summary>
        [JsonPropertyName("summary")] 
        public string Summary { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the collection of modules contained within this section.
        /// </summary>
        [JsonPropertyName("modules")] 
        public List<CourseModule> Modules { get; set; } = new List<CourseModule>();
    }

    /// <summary>
    /// Represents an individual learning module or resource within a course section.
    /// </summary>
    public class CourseModule
    {
        /// <summary>
        /// Gets or sets the unique identifier for the module.
        /// </summary>
        [JsonPropertyName("id")] 
        public int Id { get; set; }
        
        [JsonPropertyName("instance")] 
        public int Instance { get; set; }

        /// <summary>
        /// Gets or sets the display name of the module.
        /// </summary>
        [JsonPropertyName("name")] 
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the systemic name of the module type (e.g., "resource", "assign", "label", "url").
        /// </summary>
        [JsonPropertyName("modname")] 
        public string ModuleName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description payload, which often contains HTML from Moodle.
        /// </summary>
        [JsonPropertyName("description")] 
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the direct URL to the module, if applicable.
        /// </summary>
        [JsonPropertyName("url")] 
        public string? Url { get; set; }

        /// <summary>
        /// Gets or sets the collection of file contents associated with this module.
        /// </summary>
        [JsonPropertyName("contents")] 
        public List<ModuleContent>? Contents { get; set; }
        
        [JsonPropertyName("dates")] 
        public List<ModuleDate>? Dates { get; set; }
    }

    /// <summary>
    /// Represents the physical file payload attached to a course module.
    /// </summary>
    public class ModuleContent
    {
        /// <summary>
        /// Gets or sets the name of the downloaded file.
        /// </summary>
        [JsonPropertyName("filename")] 
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the download URL for the file.
        /// </summary>
        [JsonPropertyName("fileurl")] 
        public string FileUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the MIME type of the file.
        /// </summary>
        [JsonPropertyName("mimetype")] 
        public string MimeType { get; set; } = string.Empty;
    }
}