using System;

namespace HuflitNexus.Desktop.Domain.Models.External
{
    public class NoteMetadata
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Title { get; set; } = "Untitled Note";
        public string PreviewText { get; set; } = string.Empty; // For the middle pane
        public int? CourseId { get; set; } // Nullable: can be standalone
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime LastModified { get; set; } = DateTime.Now;
        public bool IsStarred { get; set; }
    }
}