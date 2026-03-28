using Avalonia.Controls;
using Avalonia.Controls.Templates;
using HuflitNexus.Desktop.Domain.Models.Moodle;

namespace HuflitNexus.Desktop.Presentation.Selectors
{
    /// <summary>
    /// Selects the appropriate Avalonia DataTemplate based on the Moodle CourseModule type.
    /// </summary>
    public class ModuleTemplateSelector : IDataTemplate
    {
        public IDataTemplate? ResourceTemplate { get; set; }
        public IDataTemplate? AssignmentTemplate { get; set; }
        public IDataTemplate? ForumTemplate { get; set; }
        public IDataTemplate? LabelTemplate { get; set; }
        public IDataTemplate? QuizTemplate { get; set; }
        public IDataTemplate? DefaultTemplate { get; set; }

        /// <summary>
        /// Evaluates the data object and builds the corresponding UI control.
        /// </summary>
        public Control? Build(object? param)
        {
            if (param is not CourseModule module) return null;

            IDataTemplate? template = module.ModuleName.ToLowerInvariant() switch
            {
                "resource" or "url" => ResourceTemplate,
                "assign" => AssignmentTemplate,
                "forum" => ForumTemplate,
                "label" => LabelTemplate,
                "quiz" => QuizTemplate,
                _ => DefaultTemplate
            };

            return template?.Build(param);
        }

        /// <summary>
        /// Determines if this selector can process the provided data object.
        /// </summary>
        public bool Match(object? data)
        {
            return data is CourseModule;
        }
    }
}