using System.Collections.Generic;

namespace HuflitNexus.Desktop.Presentation.ViewModels
{
    /// <summary>
    /// Represents a clean, Avalonia-ready question extracted from Moodle's raw HTML.
    /// </summary>
    public class ParsedQuestion
    {
        public int Slot { get; set; }
        public int QuestionNumber { get; set; }
        public string Type { get; set; } = string.Empty;
        
        /// <summary>
        /// The HTML content of the question itself (e.g., "What is LeNet?").
        /// </summary>
        public string QuestionTextHtml { get; set; } = string.Empty;
        
        /// <summary>
        /// The list of interactive options (Radio buttons, Checkboxes).
        /// </summary>
        public List<ParsedOption> Options { get; set; } = new();

        /// <summary>
        /// Hidden security tokens Moodle requires for autosaving.
        /// </summary>
        public Dictionary<string, string> HiddenInputs { get; set; } = new();
    }

    /// <summary>
    /// Represents a single selectable choice (e.g., a RadioButton or CheckBox).
    /// </summary>
    public class ParsedOption
    {
        /// <summary>
        /// The Moodle-required unique input name (e.g., "q2870361:2_answer").
        /// </summary>
        public string InputName { get; set; } = string.Empty;

        /// <summary>
        /// The Moodle-required input value (e.g., "0", "1").
        /// </summary>
        public string Value { get; set; } = string.Empty;

        /// <summary>
        /// Indicates if this option was already selected by the user.
        /// </summary>
        public bool IsChecked { get; set; }

        /// <summary>
        /// The visual text to display to the user (e.g., "Adam", "SGD").
        /// </summary>
        public string LabelHtml { get; set; } = string.Empty;
        
        public ParsedQuestion ParentQuestion { get; set; } = null!;
    }
}