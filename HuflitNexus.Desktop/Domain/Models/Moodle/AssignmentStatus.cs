using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    public class AssignmentStatusResponse
    {
        [JsonPropertyName("lastattempt")]
        public AssignmentLastAttempt? LastAttempt { get; set; }
        
        [JsonPropertyName("feedback")]
        public AssignmentFeedback? Feedback { get; set; }
    }
    
    public class AssignmentFeedback
    {
        [JsonPropertyName("grade")]
        public AssignmentGrade? Grade { get; set; }

        [JsonPropertyName("gradefordisplay")]
        public string GradeForDisplay { get; set; } = string.Empty;

        [JsonPropertyName("plugins")]
        public List<AssignmentPlugin>? Plugins { get; set; }
    }

    public class AssignmentGrade
    {
        [JsonPropertyName("grade")]
        public string Grade { get; set; } = string.Empty;

        [JsonPropertyName("timemodified")]
        public long TimeModified { get; set; }
    }

    public class AssignmentLastAttempt
    {
        [JsonPropertyName("submission")]
        public AssignmentSubmissionDetails? Submission { get; set; }

        [JsonPropertyName("gradingstatus")]
        public string GradingStatus { get; set; } = string.Empty;
    }
    
    public class AssignmentSubmissionDetails
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("timemodified")]
        public long TimeModified { get; set; }

        // ADD THIS: Captures the files/text submitted
        [JsonPropertyName("plugins")]
        public List<AssignmentPlugin>? Plugins { get; set; }
    }

    /// <summary>
    /// Represents a submission plugin payload (e.g., file attachments or online text).
    /// </summary>
    public class AssignmentPlugin
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("fileareas")]
        public List<AssignmentFileArea>? FileAreas { get; set; }
        
        [JsonPropertyName("editorfields")]
        public List<AssignmentEditorField>? EditorFields { get; set; }
    }
    
    public class AssignmentEditorField
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents a specific storage area within a submission plugin.
    /// </summary>
    public class AssignmentFileArea
    {
        [JsonPropertyName("area")]
        public string Area { get; set; } = string.Empty;

        /// <summary>
        /// Reuses the ModuleContent model we built earlier for standard files.
        /// </summary>
        [JsonPropertyName("files")]
        public List<ModuleContent>? Files { get; set; }
    }
}