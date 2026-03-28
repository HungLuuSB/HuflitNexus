using System.Text.Json.Serialization;

namespace HuflitNexus.Desktop.Domain.Models.Moodle
{
    /// <summary>
    /// Represents a single file record returned by Moodle's upload.php endpoint.
    /// </summary>
    public class FileUploadResponse
    {
        /// <summary>
        /// Gets or sets the temporary draft item identifier required for submission linking.
        /// </summary>
        [JsonPropertyName("itemid")]
        public int ItemId { get; set; }

        /// <summary>
        /// Gets or sets the internal file context identifier.
        /// </summary>
        [JsonPropertyName("contextid")]
        public int ContextId { get; set; }
        
        /// <summary>
        /// Gets or sets the name of the uploaded file recognized by the server.
        /// </summary>
        [JsonPropertyName("filename")]
        public string FileName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents the status of an assignment submission.
    /// </summary>
    public class SubmissionStatusResponse
    {
        /// <summary>
        /// Gets or sets the current status (e.g., "submitted", "draft", "new").
        /// </summary>
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the grading status (e.g., "graded", "notgraded").
        /// </summary>
        [JsonPropertyName("gradingstatus")]
        public string GradingStatus { get; set; } = string.Empty;
    }
}